using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ยิงเส้นจากกลางจอ ถ้าชี้ปุ่มลิฟต์ หรือของที่โต้ตอบได้ จะขึ้นจุดแดง 
// คลิกซ้ายสั้นๆ เพื่อกด/เปิด, กดซ้ายค้างเพื่อถือของ, กด E เพื่อกิน
public class PlayerInteractor : MonoBehaviour
{
    public Camera cam;
    public float maxDistance = 3f;
    public LayerMask mask = ~0;
    
    [Header("UI Settings")]
    public float dotSize = 10f;
    public Color dotColor = Color.red;
    
    [Header("Grab Settings")]
    public float grabDistance = 1.5f; // ระยะห่างจากหน้ากล้องตอนถือของ
    public float grabSmooth = 10f;    // ความหนืดตอนถือ

    [Header("Sound Settings")]
    public AudioClip pickupSound;     // เสียงตอนกด E เก็บของ (ลากไฟล์ swish จาก Assets/Sound_1 มาใส่)
    [Range(0f, 1f)] public float pickupVolume = 1f;

    AudioSource sfxSource;
    GameObject exactTarget;
    GameObject nearbyTarget;
    
    // สถานะถือของ
    Rigidbody grabbedRb;
    bool isGrabbing;
    // ค่าเดิมของของที่ถือ เอาไว้คืนตอนปล่อย (เดิมตั้งเป็นค่าตายตัว ทับค่าที่ตั้งไว้ใน Inspector)
    bool grabbedHadGravity;
    float grabbedDamping;
    RigidbodyConstraints grabbedConstraints;

    // สถานะกิน
    GameObject eatingObj;
    float eatTimer;

    Texture2D dot;
    // สร้างครั้งเดียว (เดิมสร้างใหม่ทุกครั้งที่วาด)
    // NonSerialized: กัน Unity Editor บันทึก/โหลดค่านี้ตอน hot reload (จะได้ GUIStyle เปล่าที่ชิดซ้ายบนกลับมา)
    [System.NonSerialized] GUIStyle promptStyle, promptShadow;
    [System.NonSerialized] GUIContent promptContent;
    static readonly RaycastHit[] hits = new RaycastHit[16];

    void Start()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        dot = MakeDot(32);

        // AudioSource แบบ 2D สำหรับเสียงเอฟเฟกต์ของผู้เล่น (เสียงจะไม่หายไปพร้อมของที่ถูกทำลาย)
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    void PlayPickupSound()
    {
        if (pickupSound != null && sfxSource != null)
            sfxSource.PlayOneShot(pickupSound, pickupVolume);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        // เฟรมที่เพิ่งเริ่มเกม/เล่นต่อ: คลิกนั้นใช้กดเริ่มเกมไปแล้ว ไม่นำมาหยิบ/เปิดของซ้ำ
        if (GameManager.instance != null && Time.frameCount <= GameManager.instance.ControlsEnabledFrame) return;
        // 1. ถ้ากำลังกินอยู่ ให้เล่นอนิเมชันเอาเข้าปากแล้วจบเลย
        if (eatingObj != null)
        {
            AnimateEating();
            return;
        }

        // 2. ถ้ากำลังกดค้างเพื่อถือของอยู่
        if (isGrabbing && grabbedRb != null)
        {
            if (ClickReleased()) Drop();
            else HandleGrabbing();
            return;
        }

        // 3. หาสิ่งของที่อยู่ตรงหน้า
        FindTargets();

        // 4. ระบบกดปุ่มและโต้ตอบ
        if (exactTarget != null)
        {
            ElevatorButton btn = exactTarget.GetComponent<ElevatorButton>();
            InteractableProp prop = exactTarget.GetComponent<InteractableProp>();
            Rigidbody rb = exactTarget.GetComponent<Rigidbody>();

            // เมื่อคลิกเมาส์ซ้าย
            if (ClickDown())
            {
                if (btn != null) btn.Press(); // กดลิฟต์
               else if (prop != null && (prop.isOpenableDoor || prop.isOpenableDrawer)) 
                {
                    if (prop.isLocked)
                    {
                        // ถ้าประตูล็อกอยู่ ให้โชว์ข้อความเตือน (ผ่านระบบแก้สระไทยแล้ว)
                        GameManager.instance.ShowCenterAlert(GameManager.instance.FixThaiText(prop.lockedMessage));
                    }
                    else
                    {
                        prop.ToggleOpen(); // เปิดได้ตามปกติ
                        GameManager.instance.OnDoorOpened(prop); // ถ้าเป็นประตูทางออกและเก็บของครบ -> ฉากจบ
                        
                        // เพิ่มตรงนี้: ถ้าประตูบานนี้มีสคริปต์ผีเดินผ่านอยู่ ให้สั่งผีทำงาน
                        if (prop.ghostWalkEvent != null)
                        {
                            prop.ghostWalkEvent.TriggerWalk();
                        }
                    }
                }
                else if (rb != null && (prop == null || prop.canGrab)) StartGrab(rb); // หยิบของ
            }

             // เมื่อกดปุ่ม E บนคีย์บอร์ด
            if (EPressed() && prop != null)
            {
                if (prop.isEdible) 
                {
                    StartEating(exactTarget);
                }
                else if (prop.isQuestItem) // ถ้าเป็นของภารกิจ
                {
                    // ส่งชื่อไปเช็คว่าใช่ชิ้นที่ต้องหาตอนนี้ไหม
                    bool isCorrect = GameManager.instance.CollectItem(prop.questItemName);
                    
                    if (isCorrect)
                    {
                        PlayPickupSound();
                        Destroy(exactTarget); // ถ้าถูกชิ้น ค่อยลบของทิ้ง
                        exactTarget = null;
                    }
                    else
                    {
                        // ถ้าหยิบผิดชิ้น ให้บอกเลยว่าตอนนี้ต้องหาชิ้นไหน
                        GameManager gm = GameManager.instance;
                        string need = gm.CurrentItemName;
                        // โทนเกมผี: บรรทัดแรกแดงเลือด, บรรทัดสองเทาหม่น, ชื่อของสีขาวกระดูก (ยังเด่นบนฉากมืด)
                        const string blood = "<color=#C41E1E>";
                        const string dim = "<color=#9E968C>";
                        const string bone = "<color=#E8DCC8>";
                        gm.ShowCenterAlert(gm.FixThaiText(need != null
                            ? blood + "ยังไม่ใช่ชิ้นนี้...</color>\n" + dim + "ตอนนี้ต้องหา: </color>" + bone + need + "</color>"
                            : blood + "ยังไม่ถึงเวลาเก็บชิ้นนี้...</color>"));
                    }
                }
            }
        }
    }

   void FindTargets()
    {
        exactTarget = null;
        nearbyTarget = null;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        float bestDistance = float.MaxValue;

        // 1. ใช้เลเซอร์เส้นตรง (Raycast) ยิงหาแบบเป๊ะๆ ก่อนเป็นอันดับแรก
        int count = Physics.RaycastNonAlloc(ray, hits, maxDistance, mask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider c = hits[i].collider;
            if (c.GetComponentInParent<CharacterController>() != null) continue; // ข้ามตัวเอง

            if (c.GetComponent<ElevatorButton>() != null || c.GetComponent<InteractableProp>() != null || c.GetComponent<Rigidbody>() != null)
            {
                if (hits[i].distance < bestDistance)
                {
                    bestDistance = hits[i].distance;
                    exactTarget = c.gameObject;
                    nearbyTarget = c.gameObject;
                }
            }
        }

        // 2. ถ้าเลเซอร์เส้นตรงยิงไม่โดนของที่โต้ตอบได้เลย ค่อยใช้รัศมีกว้างๆ (SphereCast) ช่วยกวาดหาอีกรอบ
        if (exactTarget == null)
        {
            count = Physics.SphereCastNonAlloc(ray, 0.15f, hits, maxDistance, mask, QueryTriggerInteraction.Ignore);
            bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider c = hits[i].collider;
                if (c.GetComponentInParent<CharacterController>() != null) continue;

                if (c.GetComponent<ElevatorButton>() != null || c.GetComponent<InteractableProp>() != null || c.GetComponent<Rigidbody>() != null)
                {
                    if (hits[i].distance < bestDistance)
                    {
                        bestDistance = hits[i].distance;
                        exactTarget = c.gameObject;
                        nearbyTarget = c.gameObject;
                    }
                }
            }
        }
    }

    // --- ระบบหยิบของ ---
    void StartGrab(Rigidbody rb)
    {
        grabbedRb = rb;
        grabbedHadGravity = rb.useGravity;
        grabbedDamping = rb.linearDamping;
        grabbedConstraints = rb.constraints;
        grabbedRb.useGravity = false; // ปิดแรงโน้มถ่วงชั่วคราว
        grabbedRb.linearDamping = 10f;         // ทำให้เคลื่อนไหวหนืดๆ สมูทขึ้น
        grabbedRb.freezeRotation = true; // ไม่ให้ของหมุนมั่วตอนถือ
        isGrabbing = true;
    }

    void HandleGrabbing()
    {
        // ใช้ Velocity ดึงวัตถุมาไว้ตรงหน้ากล้อง เพื่อป้องกันวัตถุทะลุกำแพง
        Vector3 targetPos = cam.transform.position + cam.transform.forward * grabDistance;
        grabbedRb.linearVelocity = (targetPos - grabbedRb.position) * grabSmooth;
    }

    void Drop()
    {
        if (grabbedRb != null)
        {
            grabbedRb.useGravity = grabbedHadGravity;
            grabbedRb.linearDamping = grabbedDamping;
            grabbedRb.constraints = grabbedConstraints;
        }
        isGrabbing = false;
        grabbedRb = null;
    }

    // --- ระบบกินของ ---
    void StartEating(GameObject food)
    {
        eatingObj = food;
        eatTimer = 0f;
        
        Rigidbody rb = food.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true; // หยุดฟิสิกส์ทั้งหมด
        
        Collider col = food.GetComponent<Collider>();
        if (col != null) col.enabled = false;  // ปิดการชน
    }

    void AnimateEating()
    {
        eatTimer += Time.deltaTime * 2.5f; // ความเร็วยกเข้าปาก
        // เลื่อนเข้าหากล้อง และย่อขนาดลงจนหายไป
        eatingObj.transform.position = Vector3.Lerp(eatingObj.transform.position, cam.transform.position - new Vector3(0, 0.2f, 0), eatTimer);
        eatingObj.transform.localScale = Vector3.Lerp(eatingObj.transform.localScale, Vector3.zero, eatTimer);

        if (eatTimer >= 1f)
        {
            Destroy(eatingObj); // กินเสร็จทำลายทิ้ง
            eatingObj = null;
        }
    }

    // --- ระบบตรวจสอบ Input ---
    bool ClickDown()
    {
        if (MobileInput.ConsumeInteractDown()) return true; // ปุ่ม "แตะ" บนมือถือ
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    bool ClickReleased()
    {
        if (MobileInput.ConsumeInteractUp()) return true; // ปล่อยปุ่ม "แตะ" บนมือถือ
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
#else
        return Input.GetMouseButtonUp(0);
#endif
    }

    bool EPressed()
    {
        if (MobileInput.ConsumeCollect()) return true; // ปุ่ม "เก็บ" บนมือถือ
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    // --- ระบบวาดหน้าจอ ---
    void OnGUI()
    {
        if (isGrabbing || eatingObj != null) return; // ปิด UI ตอนถือของ/กินข้าว

        if (nearbyTarget != null && dot != null)
        {
            // วาดจุดแดง
            GUI.color = dotColor;
            GUI.DrawTexture(new Rect((Screen.width - dotSize) / 2f, (Screen.height - dotSize) / 2f, dotSize, dotSize), dot);
            GUI.color = Color.white;

            // ถ้ายืนยันเป้าหมายและสิ่งนั้นกินได้
            if (exactTarget == nearbyTarget)
            {
               InteractableProp prop = exactTarget.GetComponent<InteractableProp>();
                if (prop != null)
                {
                    // มือถือไม่มีปุ่ม E: บอกปุ่ม "เก็บ" บนจอแทน
                    bool mobile = GameManager.instance != null && GameManager.instance.UseMobileControls;
                    string promptText = "";
                    if (prop.isEdible) promptText = mobile ? "แตะปุ่ม \"เก็บ\" เพื่อกิน" : "กิน (E)";
                    else if (prop.isQuestItem) promptText = mobile ? "แตะปุ่ม \"เก็บ\"" : "เก็บ (E)";

                    if (promptText != "")
                    {
                        // ขนาดอ้างอิงจอสูง 1080 แล้วขยาย/ย่อตามจอจริง (เดิมคงที่ 24px จึงเล็กบนจอใหญ่)
                        float k = Screen.height / 1080f;
                        int size = Mathf.Max(16, Mathf.RoundToInt(38f * k));
                        if (promptStyle == null) promptStyle = new GUIStyle();
                        if (promptShadow == null) promptShadow = new GUIStyle();
                        if (promptContent == null) promptContent = new GUIContent();

                        // ตั้งค่าทุกครั้งที่วาด ไม่พึ่งค่าที่เก็บไว้ (กันป้ายไปชิดซ้ายถ้า style ถูกสร้างใหม่)
                        promptStyle.alignment = promptShadow.alignment = TextAnchor.MiddleCenter;
                        promptStyle.fontSize = promptShadow.fontSize = size;
                        promptStyle.normal.textColor = Color.yellow;
                        promptShadow.normal.textColor = Color.black;

                        // วางขอบบนของข้อความไว้ใต้จุดแดงด้วยระยะคงที่ (ใช้ความสูงจริงของข้อความ)
                        promptContent.text = promptText;
                        float textH = promptStyle.CalcSize(promptContent).y;
                        float top = Screen.height / 2f + dotSize / 2f + 18f * k;
                        float off = Mathf.Max(1f, 2f * k);
                        GUI.Label(new Rect(off, top + off, Screen.width, textH), promptContent, promptShadow);
                        GUI.Label(new Rect(0, top, Screen.width, textH), promptContent, promptStyle);
                    }
                }
            }
        }
    }

    Texture2D MakeDot(int size)
    {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
            }
        }
        t.Apply();
        return t;
    }
}