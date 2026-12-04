using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using StarterAssets;

public class GhostKillPlayer : MonoBehaviour
{
    [Header("ตั้งค่าการตาย (Jumpscare)")]
    public Transform playerCamera;
    public float stareTime = 2f;
    [Tooltip("ความแรงจอสั่นระหว่างผีจ้องหน้า (หน่วยเดียวกับ ScareFX: 0.11 ≈ ตอนเริ่มโดนจับ)")]
    public float shakeIntensity = 0.11f;
    public bool isCeilingGhost = false;
    public GameObject jumpscareBackground; // แผ่นฉากหลังที่จะโผล่มา
    public AudioSource jumpscareSound; // ลำโพงเสียงตอนโดนจับ
    public AudioSource crawlSoundToStop; // เพิ่มบรรทัดนี้: ลำโพงเสียงคลานที่จะสั่งให้หยุด

    [Header("ตั้งค่าอนิเมชันจ้องหน้า")]
    public Animator ghostAnimator;       // ลากผีตัวนี้มาใส่ เพื่อเข้าถึง Animator
    public string standAnimStateName = "Stand"; // ชื่อท่าใน Animator ที่ต้องการให้เล่นตอนจ้องหน้า

    private bool isDead = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDead)
        {
            StartCoroutine(JumpscareRoutine(other.gameObject));
        }
    }

    IEnumerator JumpscareRoutine(GameObject player)
    {
        isDead = true;

        // สิ่งที่เพิ่มเข้ามา: หยุดเสียงคลานทันทีที่โดนจับ
        if (crawlSoundToStop != null)
        {
            crawlSoundToStop.Stop();
        }

        // เล่นเสียงตุ้งแช่ทันทีที่โดนจับ
        if (jumpscareSound != null)
        {
            jumpscareSound.Play();
        }
        ScareFX.Hit(1.6f); // ขอบจอแดงมืดเต็มที่ + จอสั่นแรง

        // หยุดผู้เล่น: ปิดตัวควบคุมตัวละครด้วย ไม่งั้นมันยังสั่ง Move ใส่ CharacterController ที่ปิดแล้ว
        // (warning ขึ้นทุกเฟรม) และผู้เล่นยังหมุนกล้องได้ระหว่างโดนจับ
        var tpc = player.GetComponent<ThirdPersonController>();
        if (tpc != null) tpc.enabled = false;
        var controller = player.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;

        // **จุดที่เพิ่มเข้ามา:** สั่งให้อนิเมชันตัดจบท่าคลาน แล้วเล่น "ท่ายืน" ทันที
        if (ghostAnimator != null)
        {
            ghostAnimator.Play(standAnimStateName);
        }
        // เปิดแผ่นฉากหลังสีๆ ทันทีที่โดนจับ
        if (jumpscareBackground != null)
        {
            jumpscareBackground.SetActive(true);
        }

        float timer = 0;

        while (timer < stareTime)
        {
            // ดึงผีมาหน้ากล้อง (ผมปรับให้ต่ำลงนิดนึง หน้าผีจะได้ตรงกับกล้องพอดีตอนยืน)
            transform.position = playerCamera.position + (playerCamera.forward * 0.8f) - (playerCamera.up * 0.4f);
            
            transform.LookAt(playerCamera);
            
            if (isCeilingGhost) 
            {
                transform.rotation *= Quaternion.Euler(0, 0, 180); 
            }

            // กล้องสั่นตลอดเวลาที่ผีจ้องหน้า: ทำผ่าน ScareFX ที่ขยับกล้องเฉพาะตอนเรนเดอร์
            // (ถ้าขยับ playerCamera เอง CinemachineBrain จะเขียนทับทุกเฟรม กล้องจึงไม่สั่น)
            ScareFX.Shake(shakeIntensity);

            timer += Time.deltaTime;
            yield return null;
        }

        // เกิดใหม่ที่ชั้นที่กำลังหาของ (ไม่เริ่มเกมใหม่ทั้งหมด) และวางของที่ทำให้ผีตัวนี้ไล่คืนที่เดิม
        if (GameManager.instance != null) GameManager.instance.RestartAfterDeath(FindChaseItemName());
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ของภารกิจที่ปลุกผีตัวนี้ให้ไล่ (ถ้ามี)
    string FindChaseItemName()
    {
        foreach (var chase in FindObjectsByType<ChaseStartTrigger>(FindObjectsSortMode.None))
            if (chase.ghost != null && (chase.ghost == gameObject || transform.IsChildOf(chase.ghost.transform)))
                return chase.KeyQuestName;
        return null;
    }
}