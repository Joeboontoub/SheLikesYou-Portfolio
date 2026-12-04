using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem; // เพิ่มบรรทัดนี้เข้ามาเพื่อรองรับระบบปุ่มกดแบบใหม่
#endif

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("ตั้งค่า UI")]
    public TextMeshProUGUI centerText; // กล่องข้อความกลางจอ (สำหรับ Intro)
    public TextMeshProUGUI cornerMissionText; // กล่องข้อความเล็กๆ มุมจอ (สร้างเพิ่มทีหลัง)

    [Header("ตั้งค่าภารกิจ")]
    public string[] itemsToFind = new string[9];
    [Tooltip("ชั้นที่ของแต่ละชิ้นอยู่ เรียงตรงกับ itemsToFind (ชั้น 1 = ชั้นล่างสุดตามจอลิฟต์)\nถ้าจำนวนไม่ตรงกับ itemsToFind จะไม่แสดงชั้นเลย (กันบอกชั้นผิด)")]
    public int[] itemFloors = { 1, 1, 2, 2, 3, 3, 4, 4, 5 };
    
    [Header("ระบบผีหลอก (Ghost System)")]
    [Tooltip("ผีหันตาม: เก็บของได้ทุกครั้ง ผีจะไปยืนรอกลางโถงลิฟต์ของชั้นนั้น แล้วหายไปเมื่อผู้เล่นมองค้างหรือเดินเข้าใกล้")]
    public GameObject ghost;
    [Tooltip("จุดโผล่ที่วางเอง เรียงตาม itemsToFind (ช่องว่าง = ใช้กลางโถงลิฟต์ของชั้นนั้นอัตโนมัติ)")]
    public Transform[] ghostSpawnPoints;
    [Tooltip("ถ้าผีจะโผล่ในจุดที่ผู้เล่นมองเห็นอยู่ หรือมีผีตัวอื่นกำลังหลอกอยู่ ให้รอได้นานสุดกี่วินาที (เกินนี้ = ไม่โผล่รอบนี้)")]
    public float ghostWaitLimit = 20f;
    Coroutine turningGhostRoutine;

    [Header("ประตูทางออก (Exit Doors)")]
    public InteractableProp[] exitDoors;

    [Header("เกิดใหม่หลังตาย")]
    [Tooltip("ระยะยืนห่างจากประตูลิฟต์ตอนเกิดใหม่ (เมตร)")]
    public float respawnDistanceFromElevator = 1.5f;
    public string respawnMessage = "ลองอีกครั้ง...";

    private int currentIndex = 0;

    // จุดเกิดใหม่หลังตาย: จำจำนวนของที่เก็บแล้วไว้ข้ามการโหลดฉาก (static ไม่หายตอนโหลดฉาก แต่หายเมื่อปิด/รีเฟรชหน้าเว็บ)
    // -1 = ไม่มีจุดเกิดใหม่ (เริ่มเกมใหม่ทั้งหมดตามปกติ)
    static int checkpointIndex = -1;
    // โปรเจกต์ปิด Reload Domain ไว้: ค่า static ค้างข้ามรอบกด Play ใน Editor ได้ จึงล้างทุกครั้งที่เริ่ม Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { checkpointIndex = -1; }
    bool isRespawn; // ฉากรอบนี้คือการเกิดใหม่หลังตาย (ข้ามเมนูและ Intro)
    int respawnFloor;

    private bool isGameStarted = false; // ตัวเช็คว่าเกมเริ่มหรือยัง
    private bool isIntroShowing = false; // กำลังโชว์ข้อความ Intro อยู่ (รอกดปุ่มเริ่มเกม)
    private int introStartFrame;         // เฟรมที่เริ่มโชว์ Intro (กันไม่ให้การกดปุ่มเมนูข้าม Intro ไปเลย)

    [Header("เมนูก่อนเข้าเกม (Start Menu)")]
    public bool showStartMenu = true;
    public string titleThai = "เธอ ชอบ คุณ";
    public string gameSubtitle = "She likes you.";
    public Color titleColor = new Color(0.85f, 0.05f, 0.05f, 1f);
    [Tooltip("จุดวางกล้องตอนอยู่หน้าเมนู (เว้นว่าง = ใช้มุมมองเริ่มต้นของผู้เล่น)")]
    public Transform menuCameraPoint;

    [Header("มือถือ")]
    [Tooltip("ติ๊กเพื่อทดสอบปุ่มมือถือใน Unity Editor (ใช้เมาส์แทนนิ้ว) - ไม่มีผลกับเกมที่ build แล้ว")]
    public bool testMobileControlsInEditor = false;
    MobileControls mobileControls;
    public bool UseMobileControls => Application.isMobilePlatform || (Application.isEditor && testMobileControlsInEditor);

    [Header("ข้อความ Intro (ชิดซ้ายของจอ)")]
    [Range(0f, 0.5f)] public float introLeftMargin = 0.06f;  // ระยะจากขอบซ้าย (สัดส่วนของจอ)
    [Range(0.3f, 0.9f)] public float introRightEdge = 0.85f; // ขอบขวาของกล่องข้อความ (สัดส่วนของจอ)

    [Header("ขนาดตัวอักษร (อ้างอิงจอ 1920x1080 แล้วขยาย/ย่อตามจอจริง)")]
    public float introFontSize = 44f;    // ข้อความ Intro (ย่อเองถ้ายาวเกินกล่อง)
    public float alertFontSize = 56f;    // ข้อความแจ้งเตือนกลางจอ เช่น "ชิ้นต่อไป: ..."
    public float missionFontSize = 36f;  // ภารกิจมุมซ้ายบน

    // เก็บค่าเดิมของ centerText ไว้คืนหลังจบ Intro (ข้อความแจ้งเตือนกลางจอยังอยู่ตรงกลางเหมือนเดิม)
    Vector2 ctAnchorMin, ctAnchorMax, ctOffsetMin, ctOffsetMax, ctPivot;
    TextAlignmentOptions ctAlignment;
    bool ctAutoSize;
    float ctFontSize;

    GameObject missionPanel; // พื้นหลังของภารกิจมุมจอ (ข้อความภารกิจอยู่ข้างใน)

    [Header("ฉากจบ (เปิดประตูทางออกหลังเก็บของครบ)")]
    [TextArea(3, 8)]
    public string endingMessage = "คุณหนีออกมาได้แล้ว...\n\nแต่ไม่ว่าคุณจะไปที่ไหน\n'เธอ' ก็ยังชอบคุณเสมอ...";
    public string endingPrompt = "[กดปุ่มใดๆ เพื่อกลับสู่เมนูหลัก]";
    public float endingDelay = 1.5f;   // รอให้เห็นประตูเปิดก่อน แล้วค่อยมืดลง (วินาที)
    bool isEnding;

    [Header("เสียงพิมพ์ดีด (ตอนข้อความขึ้นทีละตัว)")]
    public AudioClip typeSound;                         // ลาก Keyboard_1 จาก Assets/Sound_1 มาใส่
    [Range(0f, 1f)] public float typeVolume = 0.7f;
    [Range(0f, 0.3f)] public float typePitchVariation = 0.06f; // สุ่มเสียงสูงต่ำเล็กน้อย ให้เหมือนพิมพ์ดีดจริง
    AudioSource typeSource;
    Coroutine introRoutine;
    Coroutine alertRoutine;

    bool isPaused;
    bool cursorWasLocked;

    // ให้ระบบอื่น (เช่น AmbienceManager) อ่านสถานะเกมได้
    public float Progress => itemsToFind.Length == 0 ? 0f : Mathf.Clamp01((float)currentIndex / itemsToFind.Length); // 0 = ยังไม่เก็บ, 1 = เก็บครบ
    public bool IsPlaying => isGameStarted && !isPaused && !isEnding;
    public bool IsEnding => isEnding;   // ใช้ตรวจว่าเมาส์หลุดล็อกบนเว็บ (กด ESC ในเบราว์เซอร์)
    // เฟรมที่เพิ่งให้ผู้เล่นควบคุมได้ (เริ่มเกม/เล่นต่อ) ระบบโต้ตอบจะไม่รับคลิกในเฟรมนี้
    // ไม่งั้นคลิกเดียวกับที่กดเริ่มเกม อาจไปหยิบของหรือเปิดประตูด้วย (แล้วแต่ลำดับการรันสคริปต์)
    public int ControlsEnabledFrame { get; private set; } = -1;

    GameMenuUI menu;
    Behaviour cinemachineBrain;   // ปิดชั่วคราวตอนใช้มุมกล้องเมนู
    Behaviour playerInput;        // (PlayerInput) ปิดชั่วคราวตอนอยู่ในเมนู/Intro ไม่ให้เมาส์หมุนกล้อง

    [TextArea]
    public string introMessage = "เมื่อคุณตื่นขึ้นมาในตึกร้าง...\nหาของส่วนตัว 9 ชิ้นเพื่อหนีออกไป\nแต่!!\nระวัง 'มัน' เอาไว้ให้ดี...";

    void Awake()
    {
        instance = this;

        // เกิดใหม่หลังตาย: ทำใน Awake (ก่อน Start ของทุกสคริปต์) เพื่อให้ฉากผีที่ผูกกับของ
        // เห็นตั้งแต่ Start ว่าของชิ้นนั้นถูกเก็บไปแล้ว และไม่โผล่ขึ้นมาเอง
        if (checkpointIndex >= 0)
        {
            isRespawn = true;
            currentIndex = Mathf.Clamp(checkpointIndex, 0, itemsToFind.Length);
            checkpointIndex = -1; // ใช้ครั้งเดียว: ถ้าโหลดฉากด้วยเหตุอื่นจะเริ่มใหม่ตามปกติ
            HideCollectedItems();
            respawnFloor = FloorOf(Mathf.Min(currentIndex, itemsToFind.Length - 1));
            PlacePlayerAtFloor(respawnFloor); // หันหน้าให้ถูกก่อน Start ของตัวละคร (มันอ่านทิศกล้องตอน Start)
        }
    }

    // ซ่อนของภารกิจที่เก็บไปแล้วก่อนตาย (ของที่ยังไม่ได้เก็บอยู่ที่เดิมตามฉาก)
    void HideCollectedItems()
    {
        foreach (var prop in FindObjectsByType<InteractableProp>(FindObjectsSortMode.None))
        {
            if (!prop.isQuestItem || string.IsNullOrEmpty(prop.questItemName)) continue;
            int i = System.Array.IndexOf(itemsToFind, prop.questItemName);
            if (i >= 0 && i < currentIndex) prop.gameObject.SetActive(false);
        }
    }

    // วางผู้เล่นหน้าลิฟต์ของชั้นนั้น (ชั้น 1 = ชั้นล่างสุด) หันหน้าออกจากลิฟต์
    void PlacePlayerAtFloor(int floor)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || floor <= 0) return;

        // ใช้ลิฟต์ตัวแรกตามชื่อ (เลือกตัวเดิมทุกครั้ง ไม่ขึ้นกับลำดับที่ Unity หาเจอ)
        ElevatorController elevator = null;
        foreach (var e in FindObjectsByType<ElevatorController>(FindObjectsSortMode.None))
            if (elevator == null || string.CompareOrdinal(e.name, elevator.name) < 0) elevator = e;
        if (!TryGetElevatorFront(elevator, floor, respawnDistanceFromElevator, out Vector3 spot, out Vector3 outDir)) return;
        spot = SnapToFloor(spot);

        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false; // ปิดชั่วคราว ไม่งั้นย้ายตำแหน่งตรงๆ ไม่ได้
        player.transform.SetPositionAndRotation(spot, Quaternion.LookRotation(outDir, Vector3.up));
        if (cc != null) cc.enabled = true;
    }

    // จุดหน้าประตูลิฟต์ของชั้นนั้น (ห่างออกมา distance เมตร) และทิศ "ออกจากลิฟต์"
    // spot.y = ระดับพื้นของประตู (ยังไม่ได้หาพื้นจริง ใช้ SnapToFloor ต่อ)
    static bool TryGetElevatorFront(ElevatorController elevator, int floor, float distance, out Vector3 spot, out Vector3 outDir)
    {
        spot = Vector3.zero; outDir = Vector3.zero;
        if (elevator == null || elevator.doors == null || floor <= 0 || floor > elevator.doors.Length || elevator.doors[floor - 1] == null) return false;

        // ตำแหน่งจริงของประตู = กรอบของบานประตูที่มองเห็น (จุดหมุนของ object ประตูอยู่ห่างจากตัวบานมาก ใช้ไม่ได้)
        Bounds doorBox = new Bounds();
        bool hasDoor = false;
        foreach (var rend in elevator.doors[floor - 1].GetComponentsInChildren<Renderer>())
        {
            if (!hasDoor) { doorBox = rend.bounds; hasDoor = true; }
            else doorBox.Encapsulate(rend.bounds);
        }
        Collider cabinCol = elevator.GetComponent<Collider>();
        if (!hasDoor || cabinCol == null) return false;

        // ทิศ "ออกจากลิฟต์" = จากกลางตัวลิฟต์ไปทางบานประตู ปัดให้ตรงแกนของตัวลิฟต์ (หน้า/หลัง/ซ้าย/ขวา)
        Vector3 toDoor = doorBox.center - cabinCol.bounds.center;
        toDoor.y = 0f;
        float best = float.MinValue;
        Vector3 f = elevator.transform.forward, r = elevator.transform.right;
        f.y = 0f; r.y = 0f;
        foreach (Vector3 axis in new[] { f, -f, r, -r })
        {
            if (axis.sqrMagnitude < 0.0001f) continue;
            float d = Vector3.Dot(toDoor, axis.normalized);
            if (d > best) { best = d; outDir = axis.normalized; }
        }
        if (outDir == Vector3.zero) return false;

        // ตรงกลางหน้าประตูลิฟต์ ห่างออกมา
        spot = doorBox.center + outDir * distance;
        spot.y = doorBox.min.y;
        return true;
    }

    // ผีหันตามโผล่ที่จุดของชิ้นนั้น: รอให้ไม่มีผีตัวอื่นกำลังหลอก และผู้เล่นไม่ได้มองจุดนั้นอยู่ (ไม่ให้เห็นผีวาร์ปมาต่อหน้า)
    IEnumerator ShowTurningGhost(int itemIndex)
    {
        Vector3 spot;
        Quaternion rot = Quaternion.identity;
        if (ghostSpawnPoints != null && itemIndex < ghostSpawnPoints.Length && ghostSpawnPoints[itemIndex] != null)
        {
            spot = ghostSpawnPoints[itemIndex].position;
            rot = ghostSpawnPoints[itemIndex].rotation;
        }
        else if (!TryGetLobbyCenter(FloorOf(itemIndex), out spot)) yield break;

        yield return null; // ให้ฉากผีที่ผูกกับของชิ้นนี้ (ผีห้อยตู้ ฯลฯ) เริ่มทำงานก่อน แล้วค่อยเช็คว่าเงียบอยู่ไหม
        for (float waited = 0f; ; waited += Time.deltaTime)
        {
            bool otherScare = AmbienceManager.instance != null && AmbienceManager.instance.IsQuiet;
            if (!otherScare && !CanPlayerSee(spot + Vector3.up * 1f)) break;
            if (waited > ghostWaitLimit) yield break; // รอนานเกิน ข้ามรอบนี้
            yield return null;
        }

        ghost.SetActive(false); // รีเซ็ต (เผื่อยังยืนอยู่จากชิ้นก่อน)
        ghost.transform.position = spot;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 toPlayer = player.transform.position - spot;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.0001f) rot = Quaternion.LookRotation(toPlayer);
        }
        ghost.transform.rotation = rot;
        if (ghost.GetComponent<GhostVanishWhenSeen>() == null) ghost.AddComponent<GhostVanishWhenSeen>();
        ghost.SetActive(true);
        turningGhostRoutine = null;
    }

    // กลางโถงลิฟต์ของชั้นนั้น = กึ่งกลางระหว่างหน้าประตูลิฟต์ทุกตัว (มีตัวเดียว = ห่างจากประตูออกมา 3 เมตร)
    static bool TryGetLobbyCenter(int floor, out Vector3 spot)
    {
        spot = Vector3.zero;
        int n = 0;
        var elevators = FindObjectsByType<ElevatorController>(FindObjectsSortMode.None);
        foreach (var e in elevators)
        {
            if (!TryGetElevatorFront(e, floor, elevators.Length > 1 ? 0f : 3f, out Vector3 front, out _)) continue;
            spot += front;
            n++;
        }
        if (n == 0) return false;
        spot = SnapToFloor(spot / n);
        return true;
    }

    // จุดนั้นอยู่ในจอและไม่มีอะไรบัง
    static bool CanPlayerSee(Vector3 point)
    {
        Camera cam = Camera.main;
        if (cam == null) return false;
        Vector3 v = cam.WorldToViewportPoint(point);
        if (v.z <= 0f || v.x < -0.1f || v.x > 1.1f || v.y < -0.1f || v.y > 1.1f) return false;
        Vector3 from = cam.transform.position;
        Vector3 dir = point - from;
        return !Physics.Raycast(from, dir.normalized, dir.magnitude - 0.3f, ~0, QueryTriggerInteraction.Ignore);
    }

    // หาพื้นจริงใต้จุดนั้น (ยิงลงจากด้านบน) แล้วยกขึ้นเล็กน้อย
    static Vector3 SnapToFloor(Vector3 spot)
    {
        if (Physics.Raycast(spot + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 4f, ~0, QueryTriggerInteraction.Ignore))
            spot.y = hit.point.y;
        spot.y += 0.05f;
        return spot;
    }

    // ผีจับผู้เล่นได้: จำจุดเกิดใหม่แล้วโหลดฉาก (ของที่เก็บแล้วยังอยู่ ยกเว้น returnItem = ของที่ทำให้ผีไล่ จะถูกวางคืน)
    public void RestartAfterDeath(string returnItem)
    {
        int cp = currentIndex;
        int i = string.IsNullOrEmpty(returnItem) ? -1 : System.Array.IndexOf(itemsToFind, returnItem);
        if (i >= 0 && i < cp) cp = i;
        checkpointIndex = cp;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Start()
    {
        if (ghost != null) ghost.SetActive(false);
        Time.timeScale = 0f; 
        isGameStarted = false;
        SetupHudText();          // ให้ข้อความในฉากขยายตามจอ (ต้องทำก่อน Intro เก็บค่าตำแหน่งเดิม)
        ShowMission(false);      // ซ่อนภารกิจมุมจอก่อน

#if ENABLE_INPUT_SYSTEM
        playerInput = FindFirstObjectByType<PlayerInput>();
#endif
        // มือถือ: สร้างปุ่มบนจอ (บนคอมจะไม่สร้าง)
        if (UseMobileControls)
            mobileControls = MobileControls.Create(centerText != null ? centerText.font : null, FixThaiText);

        SetPlayerControl(false); // ยังไม่ให้ผู้เล่นขยับ/หมุนกล้อง จนกว่าจะเริ่มเกม

        // สร้างเมนู + ป้ายปุ่มควบคุม (ใช้ฟอนต์เดียวกับข้อความ Intro ซึ่งรองรับภาษาไทย)
        menu = gameObject.AddComponent<GameMenuUI>();
        menu.onStart = OnStartButtonPressed;
        menu.onResume = ResumeGame;
        menu.onMainMenu = BackToMainMenu;
        menu.onTypeChar = PlayTypeSound;

        // AudioSource แบบ 2D สำหรับเสียงพิมพ์ดีด
        typeSource = gameObject.AddComponent<AudioSource>();
        typeSource.playOnAwake = false;
        typeSource.spatialBlend = 0f;
        menu.Build(centerText != null ? centerText.font : null, FixThaiText, titleThai, gameSubtitle, titleColor, showStartMenu, UseMobileControls);

        if (isRespawn)
        {
            // เกิดใหม่หลังตาย: ไม่ต้องผ่านเมนูและ Intro เข้าเกมเลย แล้วโชว์จอดำพร้อมข้อความก่อนค่อยๆ สว่าง
            menu.HideMenu();
            PlacePlayerAtFloor(respawnFloor); // วางซ้ำตอนนี้ที่ระบบฟิสิกส์พร้อมแน่นอน (หาพื้นจริงได้)
            StartGame();
            if (currentIndex >= itemsToFind.Length) UnlockExitAndShowEscapeMission(false);
            StartCoroutine(menu.PlayRespawn(FixThaiText(RespawnText())));
        }
        else if (showStartMenu)
        {
            centerText.gameObject.SetActive(false); // ซ่อนข้อความ Intro ไว้ก่อน รอผู้เล่นกด START
            UseMenuCamera(true);
        }
        else
        {
            BeginIntro();
        }
    }

    // เริ่มโชว์ข้อความ Intro (ไม่โชว์ป้ายปุ่มควบคุม: ผู้เล่นเปิดดูเองได้จากปุ่ม MOVE / ปุ่ม H / เมนูหยุดเกม)
    void BeginIntro()
    {
        menu.HideMenu();
        menu.ShowControls(false); // ปิดไว้ แม้ผู้เล่นจะเปิดป้ายค้างจากปุ่ม MOVE ก่อนกด START
        centerText.gameObject.SetActive(true);
        SetIntroLayout(true);
        isIntroShowing = true;
        introStartFrame = Time.frameCount;
        introRoutine = StartCoroutine(TypeIntroText());
    }

    // ถูกเรียกเมื่อผู้เล่นกด START บนเมนู
    void OnStartButtonPressed()
    {
        UseMenuCamera(false);
        BeginIntro();
    }

    // ย้ายกล้องไปจุดเมนู (ปิด Cinemachine ชั่วคราว) หรือคืนกล้องให้ผู้เล่น
    void UseMenuCamera(bool on)
    {
        if (menuCameraPoint == null || Camera.main == null) return;

        if (cinemachineBrain == null)
            foreach (var b in Camera.main.GetComponents<Behaviour>())
                if (b.GetType().Name == "CinemachineBrain") cinemachineBrain = b;

        if (cinemachineBrain != null) cinemachineBrain.enabled = !on;
        if (on) Camera.main.transform.SetPositionAndRotation(menuCameraPoint.position, menuCameraPoint.rotation);
    }

    // จัดข้อความ Intro ให้อยู่ชิดซ้ายของจอ (on) หรือคืนตำแหน่งเดิม (off)
    void SetIntroLayout(bool on)
    {
        RectTransform rt = centerText.rectTransform;
        if (on)
        {
            ctAnchorMin = rt.anchorMin; ctAnchorMax = rt.anchorMax;
            ctOffsetMin = rt.offsetMin; ctOffsetMax = rt.offsetMax;
            ctPivot = rt.pivot; ctAlignment = centerText.alignment;
            ctAutoSize = centerText.enableAutoSizing; ctFontSize = centerText.fontSize;

            rt.anchorMin = new Vector2(introLeftMargin, 0.08f);
            rt.anchorMax = new Vector2(introRightEdge, 0.92f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            centerText.alignment = TextAlignmentOptions.MidlineLeft;

            // ข้อความ Intro ยาว: ใช้ขนาดเต็มก่อน แล้วค่อยย่อเองถ้าล้นกล่อง (จอเตี้ย/มือถือ)
            centerText.enableAutoSizing = true;
            centerText.fontSizeMax = introFontSize;
            centerText.fontSizeMin = 24f;
        }
        else
        {
            rt.anchorMin = ctAnchorMin; rt.anchorMax = ctAnchorMax;
            rt.pivot = ctPivot;
            rt.offsetMin = ctOffsetMin; rt.offsetMax = ctOffsetMax;
            centerText.alignment = ctAlignment;
            centerText.enableAutoSizing = ctAutoSize;
            centerText.fontSize = ctFontSize;
        }
    }

    // Canvas ในฉากตั้งเป็นขนาดพิกเซลคงที่ ตัวหนังสือ 15px จึงเล็กมากบนจอใหญ่/มือถือ
    // ตั้งให้ขยายตามจอแบบเดียวกับเมนู (1920x1080) แล้วกำหนดขนาด/ตำแหน่งข้อความใหม่จากโค้ด
    void SetupHudText()
    {
        Canvas canvas = centerText.canvas != null ? centerText.canvas.rootCanvas : null;
        CanvasScaler scaler = canvas != null ? canvas.GetComponent<CanvasScaler>() : null;
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        // ข้อความแจ้งเตือนกลางจอ: กล่องกว้างพอสำหรับตัวใหญ่ และอยู่เหนือจุดเล็งเล็กน้อย
        RectTransform crt = centerText.rectTransform;
        crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0.5f);
        crt.pivot = new Vector2(0.5f, 0.5f);
        crt.sizeDelta = new Vector2(1500f, 400f);
        crt.anchoredPosition = new Vector2(0f, 120f);
        centerText.enableAutoSizing = false;
        centerText.fontSize = alertFontSize;
        centerText.textWrappingMode = TextWrappingModes.Normal;
        centerText.alignment = TextAlignmentOptions.Center;

        // ภารกิจมุมซ้ายบน: ใส่ไว้ในแผงพื้นหลังมืด ขนาดแผงปรับตามความยาวข้อความ
        missionPanel = new GameObject("MissionPanel", typeof(RectTransform), typeof(Image),
            typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        var prt = (RectTransform)missionPanel.transform;
        prt.SetParent(cornerMissionText.transform.parent, false);
        prt.SetSiblingIndex(cornerMissionText.transform.GetSiblingIndex());
        prt.anchorMin = prt.anchorMax = new Vector2(0f, 1f);
        prt.pivot = new Vector2(0f, 1f);
        prt.anchoredPosition = new Vector2(40f, -40f);

        var bg = missionPanel.GetComponent<Image>();
        bg.sprite = UIIconFactory.RoundedRect();
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0f, 0f, 0f, 0.55f);
        bg.raycastTarget = false;

        var layout = missionPanel.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(28, 28, 16, 18);
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;

        var fitter = missionPanel.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        cornerMissionText.rectTransform.SetParent(prt, false);
        cornerMissionText.enableAutoSizing = false;
        cornerMissionText.fontSize = missionFontSize;
        cornerMissionText.textWrappingMode = TextWrappingModes.NoWrap;
        cornerMissionText.alignment = TextAlignmentOptions.TopLeft;
        cornerMissionText.gameObject.SetActive(true); // การซ่อน/แสดงทำที่แผงแทน (ShowMission)
    }

    void ShowMission(bool show)
    {
        if (missionPanel != null) missionPanel.SetActive(show);
        else cornerMissionText.gameObject.SetActive(show);
    }

    // ข้อความ "วิธีเล่น" ต่อท้าย Intro (มือถือจะบอกปุ่มบนจอแทนคีย์บอร์ด)
    string HowToPlayText()
    {
        string b = Glyph('•', "-") + " "; // ฟอนต์ไม่มีจุด ใช้ขีดแทน
        string collect = UseMobileControls ? "เล็งจุดกลางจอไปที่ของ แล้วแตะปุ่ม \"เก็บ\"" : "เล็งจุดกลางจอไปที่ของ แล้วกด E เพื่อเก็บ";
        string keys = UseMobileControls ? "ปุ่ม II หยุดเกม / ดูปุ่มควบคุม" : "กด H ดูปุ่มควบคุม / ESC หยุดเกม";
        string floors = FloorSummaryText();
        return "<b>วิธีเล่น</b>\n"
            + b + "หาของทีละชิ้นตามลำดับ ดูชิ้นที่ต้องหาได้ที่มุมซ้ายบน\n"
            + (floors != null ? b + floors + "\n" : "")
            + b + collect + "\n"
            + b + "ครบ " + itemsToFind.Length + " ชิ้น ประตูทางออกจะเปิด\n"
            + b + keys;
    }

    // ใช้ตัวอักษรพิเศษถ้าฟอนต์มี ไม่งั้นใช้ตัวสำรอง (กันขึ้นเป็นกล่องสี่เหลี่ยม)
    string Glyph(char c, string fallback)
    {
        return centerText.font != null && centerText.font.HasCharacter(c, true, true) ? c.ToString() : fallback;
    }

    // ================= ชั้นของแต่ละชิ้น =================
    // ข้อมูลชั้นใช้ได้เมื่อจำนวนตรงกับรายการของ และทุกค่าเป็นเลขชั้นที่มากกว่า 0
    bool HasFloorData()
    {
        if (itemFloors == null || itemFloors.Length != itemsToFind.Length || itemFloors.Length == 0) return false;
        foreach (int f in itemFloors) if (f <= 0) return false;
        return true;
    }

    // ชั้นของชิ้นที่ index (0 = ไม่รู้ / ไม่แสดง)
    int FloorOf(int index)
    {
        if (!HasFloorData() || index < 0 || index >= itemFloors.Length) return 0;
        return itemFloors[index];
    }

    // สรุปสั้นๆ สำหรับ Intro เช่น "ของอยู่ชั้นละ 2 ชิ้น (ชั้น 1–4) ลูกกุญแจอยู่ชั้น 5 ใช้ลิฟต์ขึ้นไป"
    // ถ้ารูปแบบไม่ใช่ "ชั้นละเท่าๆ กัน + ชิ้นสุดท้ายอยู่ชั้นบนสุดชิ้นเดียว" จะใช้ประโยคทั่วไปแทน (ไม่บอกตัวเลขผิด)
    string FloorSummaryText()
    {
        if (!HasFloorData()) return null;

        int n = itemFloors.Length;
        int lastFloor = itemFloors[n - 1];
        string general = "ของอยู่หลายชั้น ดูว่าอยู่ชั้นไหนได้ที่มุมซ้ายบน ใช้ลิฟต์ขึ้นลง";
        if (n < 2) return general;

        // ชิ้นสุดท้ายต้องอยู่ชั้นบนสุดชั้นเดียว และไม่มีชิ้นอื่นอยู่ชั้นนั้น
        for (int i = 0; i < n - 1; i++)
            if (itemFloors[i] >= lastFloor) return general;

        // ชิ้นที่เหลือ: ชั้นต้องเรียงต่อกันไม่ข้าม และมีจำนวนชิ้นเท่ากันทุกชั้น
        int firstFloor = itemFloors[0];
        int perFloor = 0, count = 0, floor = firstFloor;
        for (int i = 0; i < n - 1; i++)
        {
            if (itemFloors[i] == floor) { count++; continue; }
            if (itemFloors[i] != floor + 1) return general;      // ข้ามชั้น หรือเรียงย้อน
            if (perFloor == 0) perFloor = count;
            else if (count != perFloor) return general;          // ชั้นละไม่เท่ากัน
            floor = itemFloors[i]; count = 1;
        }
        if (perFloor == 0) perFloor = count;
        else if (count != perFloor) return general;
        int topFloorOfOthers = floor;

        string range = firstFloor == topFloorOfOthers
            ? "ชั้น " + firstFloor
            : "ชั้น " + firstFloor + Glyph('–', "-") + topFloorOfOthers;
        return "ของอยู่ชั้นละ " + perFloor + " ชิ้น (" + range + ") "
            + itemsToFind[n - 1] + "อยู่ชั้น " + lastFloor + " ใช้ลิฟต์ขึ้นไป";
    }

    void SetPlayerControl(bool on)
    {
        if (mobileControls != null)
        {
            // มือถือ: ปิด PlayerInput ตลอด (ไม่ให้การแตะจอไปหมุนกล้องเอง) แล้วใช้ปุ่มบนจอแทน
            if (playerInput != null) playerInput.enabled = false;
            mobileControls.SetActive(on);
            return;
        }
        if (playerInput != null) playerInput.enabled = on;
    }

    void Update()
    {
        // รอให้ผู้เล่นกดปุ่ม เพื่อเริ่มเกมหลังจากจบ Intro
        // (ต้องเป็นเฟรมหลังจากที่ Intro เริ่มแล้ว เพื่อไม่ให้การกดปุ่มเมนูไปข้าม Intro ทันที)
        if (!isGameStarted && isIntroShowing && Time.frameCount > introStartFrame)
        {
            bool isPressed = false;

#if ENABLE_INPUT_SYSTEM
            // สำหรับระบบ Input แบบใหม่
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) isPressed = true;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) isPressed = true;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) isPressed = true; // แตะจอ (มือถือ)
#else
            // สำหรับระบบ Input แบบเก่า
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0)) isPressed = true;
#endif

            if (isPressed)
            {
                // กดครั้งแรกระหว่างที่ข้อความยังพิมพ์ไม่จบ = แสดงข้อความทั้งหมดทันที (ให้อ่านวิธีเล่นก่อน)
                // กดอีกครั้งหลังข้อความครบแล้ว จึงเริ่มเกม
                if (introRoutine != null) RevealIntroText();
                else StartGame();
            }
        }

        else if (isGameStarted && !isEnding && menu != null)
        {
            // กด ESC เพื่อหยุดเกม / เล่นต่อ
            if (EscPressed())
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                // บนเว็บ ESC ใช้หยุดเกมอย่างเดียว (เล่นต่อด้วยปุ่ม "เล่นต่อ") กันเกมหยุดแล้วเล่นต่อเองทันที
                if (!isPaused) PauseGame();
#else
                if (isPaused) ResumeGame();
                else PauseGame();
#endif
            }
            // ระหว่างเล่น กด H เพื่อเปิด/ปิดป้ายปุ่มควบคุม
            else if (!isPaused && HPressed())
            {
                menu.ToggleControls();
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            // บนเว็บ เบราว์เซอร์จะใช้ปุ่ม ESC ปลดล็อกเมาส์เอง (เกมอาจไม่ได้รับปุ่ม ESC)
            // จึงหยุดเกมอัตโนมัติเมื่อเมาส์หลุดล็อก
            if (!isPaused)
            {
                if (Cursor.lockState == CursorLockMode.Locked) cursorWasLocked = true;
                else if (cursorWasLocked) PauseGame();
            }
#endif
        }
    }

    // ================= เสียงพิมพ์ดีด =================
    public void PlayTypeSound(char c)
    {
        if (typeSound == null || typeSource == null) return;
        if (char.IsWhiteSpace(c) || IsThaiCombiningMark(c)) return; // ไม่มีเสียงตอนเว้นวรรค/ขึ้นบรรทัด และสระบน-ล่าง/วรรณยุกต์ (กันเสียงซ้อนกับพยัญชนะ)
        typeSource.pitch = 1f + Random.Range(-typePitchVariation, typePitchVariation);
        typeSource.PlayOneShot(typeSound, typeVolume);
    }

    static bool IsThaiCombiningMark(char c)
    {
        return c == 'ั' || (c >= 'ิ' && c <= 'ฺ') || (c >= '็' && c <= '๎');
    }

    // ================= ฉากจบ =================
    // PlayerInteractor เรียกทุกครั้งที่ผู้เล่นเปิด/ปิดประตู
    public void OnDoorOpened(InteractableProp door)
    {
        if (!isGameStarted || isEnding) return;
        if (currentIndex < itemsToFind.Length) return;                  // ยังเก็บของไม่ครบ
        if (exitDoors == null || System.Array.IndexOf(exitDoors, door) < 0) return; // ไม่ใช่ประตูทางออก
        StartCoroutine(EndingRoutine());
    }

    IEnumerator EndingRoutine()
    {
        isEnding = true;
        SetPlayerControl(false);
        if (menu != null) { menu.ShowHint(false); menu.ShowControls(false); }

        // หนีพ้นแล้ว: ผีที่ไล่/คลานตามหยุดและหายไปทันที (กันโดนจับระหว่างฉากจบ)
        foreach (var chase in FindObjectsByType<ChaseStartTrigger>(FindObjectsSortMode.None)) chase.EndForEnding();
        foreach (var crawl in FindObjectsByType<GhostCeilingChase>(FindObjectsSortMode.None)) crawl.EndForEnding();

        // ค่อยๆ ลดเสียงทุกเสียงในเกม (เสียงไล่ล่า เสียงคลาน ฯลฯ) จนเงียบ ไปพร้อมกับจอที่มืดลง
        StartCoroutine(FadeOutWorldAudio(endingDelay + 2f));

        yield return new WaitForSeconds(endingDelay); // ให้เห็นประตูเปิดออกก่อน

        if (ghost != null) ghost.SetActive(false);
        ShowMission(false);
        centerText.gameObject.SetActive(false);
        Time.timeScale = 0f;

        yield return menu.PlayEnding(FixThaiText(endingMessage), FixThaiText(endingPrompt));

        // รอให้ผู้เล่นกดปุ่มใดๆ แล้วกลับไปหน้า START
        yield return null;
        while (!AnyInputPressed()) yield return null;
        BackToMainMenu();
    }

    // ลดเสียงทุก AudioSource ที่กำลังเล่นอยู่ (ยกเว้นเสียงพิมพ์ดีด) จนเงียบแล้วหยุด
    IEnumerator FadeOutWorldAudio(float duration)
    {
        var sources = new System.Collections.Generic.List<AudioSource>();
        var startVol = new System.Collections.Generic.List<float>();
        foreach (var s in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (s == typeSource || !s.isPlaying) continue;
            sources.Add(s);
            startVol.Add(s.volume);
        }

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = 1f - t / duration;
            for (int i = 0; i < sources.Count; i++)
                if (sources[i] != null) sources[i].volume = startVol[i] * k;
            yield return null;
        }

        foreach (var s in sources) if (s != null) s.Stop();
    }

    bool AnyInputPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) return true;
        return false;
#else
        return Input.anyKeyDown || Input.GetMouseButtonDown(0);
#endif
    }

    // ================= ระบบหยุดเกม =================
    void PauseGame()
    {
        isPaused = true;
        cursorWasLocked = false;
        Time.timeScale = 0f;
        AudioListener.pause = true;     // หยุดเสียงทั้งหมดในเกม
        SetPlayerControl(false);
        menu.ShowHint(false);
        menu.ShowControls(false);
        menu.ShowPause(true);
    }

    void ResumeGame()
    {
        isPaused = false;
        ControlsEnabledFrame = Time.frameCount; // คลิกปุ่ม "เล่นต่อ" ไม่ให้ไปโต้ตอบกับของในเกมด้วย
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SetPlayerControl(true);
        menu.ShowPause(false);
        menu.ShowControls(false);
        menu.ShowHint(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void BackToMainMenu()
    {
        checkpointIndex = -1; // กลับเมนูหลัก/จบเกม = เริ่มเกมใหม่ทั้งหมด
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // โหลดฉากใหม่ = กลับไปหน้าเมนู
    }

    bool EscPressed()
    {
        if (MobileInput.ConsumePause()) return true; // ปุ่ม "II" บนมือถือ
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    bool HPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.H);
#endif
    }

    IEnumerator TypeIntroText()
    {
        // 1. จัดเตรียมข้อความและซ่อมสระไทยให้เสร็จสมบูรณ์
        string fullMessage = FixThaiText(introMessage + "\n\n" + HowToPlayText() + "\n\n(ชิ้นแรกที่ต้องหา: " + itemsToFind[0] + ")\n\n" + (UseMobileControls ? "[แตะหน้าจอเพื่อเริ่มเกม]" : "[กดปุ่มใดๆ เพื่อเริ่มเกม]"));
        
        // 2. โยนข้อความทั้งหมดใส่ TextMeshPro ในครั้งเดียว (เพื่อให้มันอ่าน Tag voffset ได้สมบูรณ์)
        centerText.text = fullMessage;
        
        // 3. บังคับให้อัปเดตข้อความ เพื่อให้โปรแกรมเตรียมนับจำนวนตัวอักษร (ไม่นับพวก Tag คำสั่ง)
        centerText.ForceMeshUpdate();
        
        int totalCharacters = centerText.textInfo.characterCount;
        
        // 4. สั่งให้มองไม่เห็นตัวอักษรเลยในตอนแรก (ค่าเป็น 0)
        centerText.maxVisibleCharacters = 0;

        // 5. ค่อยๆ เพิ่มจำนวนตัวอักษรที่มองเห็นทีละ 1 ตัว
        for (int i = 0; i <= totalCharacters; i++)
        {
            centerText.maxVisibleCharacters = i;
            if (i > 0) PlayTypeSound(centerText.textInfo.characterInfo[i - 1].character); // เสียงพิมพ์ดีดของตัวที่เพิ่งขึ้น
            yield return new WaitForSecondsRealtime(0.05f); // ความเร็วในการพิมพ์
        }
        introRoutine = null; // พิมพ์จบแล้ว: กดปุ่มครั้งถัดไปจะเริ่มเกม
    }

    // ข้ามการพิมพ์ทีละตัว แล้วโชว์ข้อความ Intro ทั้งหมด (รวม "[กดปุ่มใดๆ เพื่อเริ่มเกม]")
    void RevealIntroText()
    {
        if (introRoutine != null) { StopCoroutine(introRoutine); introRoutine = null; }
        centerText.maxVisibleCharacters = 99999;
    }

    void StartGame()
    {
        isGameStarted = true;
        isIntroShowing = false;
        if (introRoutine != null) { StopCoroutine(introRoutine); introRoutine = null; } // หยุดพิมพ์ (และเสียงพิมพ์ดีด) ถ้ากดข้าม Intro
        Time.timeScale = 1f; // ให้เวลาเดินปกติ
        centerText.gameObject.SetActive(false); // ปิดข้อความกลางจอ
        SetIntroLayout(false);                  // คืนตำแหน่งกลางจอให้ข้อความแจ้งเตือน
        centerText.maxVisibleCharacters = 99999; // ถ้ากดข้าม Intro กลางคัน ให้ข้อความต่อๆ ไปแสดงครบ
        ScareFX.Warmup();                        // เตรียมระบบเอฟเฟกต์ไว้ก่อน กันภาพกระตุกตอนผีโผล่ครั้งแรก
        if (menu != null) menu.ShowHint(true);  // โชว์ "ESC หยุดเกม / H ปุ่มควบคุม" มุมขวาล่าง
        if (menu != null) menu.ShowControls(false); // ซ่อนป้ายปุ่มควบคุม (กด H ดูซ้ำได้)

        // ให้ผู้เล่นควบคุมตัวละครได้ และล็อกเมาส์ไว้กลางจอ
        ControlsEnabledFrame = Time.frameCount;
        SetPlayerControl(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // เปิดข้อความภารกิจมุมจอ
        ShowMission(true);
        UpdateCornerMissionUI();
    }

    // ชื่อของชิ้นที่ต้องหาตอนนี้ (null = เก็บครบแล้ว) ให้ PlayerInteractor ใช้บอกผู้เล่นตอนหยิบผิดชิ้น
    public string CurrentItemName => currentIndex < itemsToFind.Length ? itemsToFind[currentIndex] : null;

    // เปลี่ยนจาก void เป็น bool เพื่อให้มันตอบกลับได้ว่า "เก็บถูกชิ้นไหม"
    public bool CollectItem(string collectedName)
    {
        if (!isGameStarted) return false; // เปลี่ยนเป็น return false;
        if (currentIndex >= itemsToFind.Length) return false; // เก็บครบแล้ว (กัน index เกินขนาดรายการ)

        if (collectedName == itemsToFind[currentIndex])
        {
            // ผีหันตาม (Ghost_Turning) ไปรอที่โถงลิฟต์ทุกครั้งที่เก็บของได้ (ยกเว้นชิ้นสุดท้าย ซึ่งมีผีไล่อยู่แล้ว)
            if (ghost != null && currentIndex < itemsToFind.Length - 1)
            {
                if (turningGhostRoutine != null) StopCoroutine(turningGhostRoutine);
                turningGhostRoutine = StartCoroutine(ShowTurningGhost(currentIndex));
            }

            currentIndex++; 
            
            if (currentIndex < itemsToFind.Length)
            {
                UpdateCornerMissionUI();

                // ชิ้นต่อไปอยู่คนละชั้น: บอกให้ใช้ลิฟต์ไปชั้นนั้น
                int prevFloor = FloorOf(currentIndex - 1);
                int nextFloor = FloorOf(currentIndex);
                if (prevFloor > 0 && nextFloor > 0 && nextFloor != prevFloor)
                {
                    string dir = nextFloor > prevFloor ? "ขึ้น" : "ลง";
                    ShowCenterAlert(FixThaiText("ชั้นนี้ครบแล้ว...\n" + dir + "ลิฟต์ไปชั้น " + nextFloor + ": " + itemsToFind[currentIndex]));
                }
                else
                {
                    ShowCenterAlert(FixThaiText("ชิ้นต่อไป: " + itemsToFind[currentIndex]));
                }
            }
            else
            {
                UnlockExitAndShowEscapeMission(true);
            }
            
            return true; // <--- เก็บถูกชิ้น ส่งค่าบอกว่าสำเร็จ
        }
        
        return false; // <--- ชื่อไม่ตรง หรือผิดลำดับ ส่งค่าบอกว่าไม่สำเร็จ
    }

    // ของครบแล้ว: ปลดล็อกประตูทางออกทุกบาน (ทั้งซ้ายและขวา) และเปลี่ยนภารกิจเป็น "หาทางออก"
    void UnlockExitAndShowEscapeMission(bool alert)
    {
        cornerMissionText.text = FixThaiText("ภารกิจ: <color=#FFD24D>หาทางออก!</color>\n"
            + "<size=70%><color=#C8C8C8>ของครบแล้ว รีบไปเปิดประตูทางออก</color></size>");
        if (alert) ShowCenterAlert(FixThaiText("ได้กุญแจแล้ว! รีบหนี!!"));

        if (exitDoors == null) return;
        foreach (InteractableProp door in exitDoors)
            if (door != null) door.isLocked = false;
    }

    // ข้อความบนจอดำตอนเกิดใหม่ เช่น "ลองอีกครั้ง...\nชั้น 5: ลูกกุญแจ"
    string RespawnText()
    {
        if (currentIndex >= itemsToFind.Length) return respawnMessage + "\nหาทางออก!";
        int floor = FloorOf(currentIndex);
        return respawnMessage + "\n" + (floor > 0 ? "ชั้น " + floor + ": " : "") + itemsToFind[currentIndex];
    }

    void UpdateCornerMissionUI()
    {
        if (currentIndex >= itemsToFind.Length) return; // เก็บครบแล้ว ภารกิจ "หาทางออก" ตั้งไว้แล้ว
        string hint = UseMobileControls ? "เล็งแล้วแตะปุ่ม \"เก็บ\"" : "เล็งแล้วกด E เพื่อเก็บ";
        int floor = FloorOf(currentIndex);
        if (floor > 0) hint = "อยู่ชั้น " + floor + " " + Glyph('·', "-") + " " + hint;
        cornerMissionText.text = FixThaiText("ภารกิจ " + (currentIndex + 1) + "/" + itemsToFind.Length
            + ": <color=#FFD24D>" + itemsToFind[currentIndex] + "</color>\n"
            + "<size=70%><color=#C8C8C8>" + hint + "</color></size>");
    }

    // ฟังก์ชันสำหรับโชว์ข้อความเตือนชั่วคราวกลางจอตอนเก็บของได้
    public void ShowCenterAlert(string message)
    {
        // หยุดข้อความเก่าก่อน ไม่ให้มันมาซ่อนข้อความใหม่ก่อนเวลา
        if (alertRoutine != null) StopCoroutine(alertRoutine);
        alertRoutine = StartCoroutine(AlertRoutine(message));
    }

    IEnumerator AlertRoutine(string message)
    {
        centerText.gameObject.SetActive(true);
        centerText.maxVisibleCharacters = 99999; // แสดงครบทุกตัว (กันค่าค้างจากตอนพิมพ์ Intro)
        centerText.text = message;
        yield return new WaitForSeconds(3f); // โชว์ค้างไว้ 3 วินาที
        centerText.gameObject.SetActive(false);
    }
    // ฟังก์ชันสำหรับแก้ปัญหาวรรณยุกต์ซ้อนสระบน (ใช้ระบบดันข้อความของ TextMeshPro)
    public string FixThaiText(string text)
    {
        char[] upperVowels = { 'ิ', 'ี', 'ึ', 'ื', 'ั', 'ํ' };
        char[] tones = { '่', '้', '๊', '๋', '์' };

        for (int i = 0; i < upperVowels.Length; i++)
        {
            for (int j = 0; j < tones.Length; j++)
            {
                // จับคู่สระบนและวรรณยุกต์
                string original = upperVowels[i].ToString() + tones[j].ToString();
                
                // ใช้ Tag <voffset> ของ TextMeshPro เพื่อดันเฉพาะวรรณยุกต์ให้ลอยสูงขึ้น
                string shifted = upperVowels[i].ToString() + "<voffset=0.25em>" + tones[j].ToString() + "</voffset>";
                
                text = text.Replace(original, shifted);
            }
        }
        return text;
    }
}