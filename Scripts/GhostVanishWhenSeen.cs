using UnityEngine;

// ผีหายตัวเมื่อผู้เล่นมองค้างไว้สักพัก หรือเดินเข้าใกล้เกินไป (จอมืดวูบ + จอสั่นเบาๆ ตอนหาย)
// GameManager ใส่ให้ Ghost_Turning อัตโนมัติ ไม่ต้องวางในฉาก
public class GhostVanishWhenSeen : MonoBehaviour
{
    [Range(5f, 45f)] public float lookAngle = 18f;  // มองใกล้กลางจอแค่ไหนถึงนับว่า "กำลังมอง" (เท่ากับ SheAppears)
    public float lookTime = 1f;                     // มองค้างกี่วินาทีแล้วหาย
    public float tooClose = 3f;                     // เดินเข้าใกล้เกินนี้ (เมตร) = หาย
    public float headHeight = 1.3f;                 // ความสูงหัวผีจากเท้า ใช้เช็คว่ามองเห็นไหม
    [Range(0f, 2f)] public float vanishScare = 0.4f;

    float seenTime;
    Transform player;
    static readonly RaycastHit[] hits = new RaycastHit[8];

    void OnEnable() { seenTime = 0f; }

    void Update()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p == null) return;
            player = p.transform;
        }

        Vector3 flat = player.position - transform.position;
        flat.y = 0f;
        bool sameFloor = Mathf.Abs(player.position.y - transform.position.y) < 2f;
        if (sameFloor && flat.magnitude < tooClose) { Vanish(); return; }

        Vector3 head = transform.position + Vector3.up * headHeight;
        Vector3 toHead = head - cam.transform.position;
        bool looking = Vector3.Angle(cam.transform.forward, toHead) < lookAngle && !Blocked(cam.transform.position, head);
        if (looking)
        {
            seenTime += Time.deltaTime;
            if (seenTime >= lookTime) Vanish();
        }
    }

    // มีอะไรบังระหว่างกล้องกับหัวผีไหม (ไม่นับตัวผีเองและตัวผู้เล่น)
    bool Blocked(Vector3 from, Vector3 to)
    {
        Vector3 dir = to - from;
        int n = Physics.RaycastNonAlloc(from, dir.normalized, hits, dir.magnitude, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            Transform t = hits[i].transform;
            if (t.IsChildOf(transform) || (player != null && t.IsChildOf(player))) continue;
            return true;
        }
        return false;
    }

    void Vanish()
    {
        ScareFX.ScreenFlicker(0.35f, 0.85f);
        if (vanishScare > 0f) ScareFX.Hit(vanishScare);
        gameObject.SetActive(false);
    }
}
