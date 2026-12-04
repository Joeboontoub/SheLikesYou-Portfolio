using UnityEngine;

public class GhostCeilingLook : MonoBehaviour
{
    public Transform player;   // ว่างไว้ได้: จะหาวัตถุที่มี Tag "Player" ให้เอง
    public float turnSpeed = 2f;

    void Start()
    {
        // ถ้าช่องนี้ชี้มาที่ตัวผีเอง (หรือลูกของมัน) ทิศที่คำนวณได้จะเป็นศูนย์และผีจะไม่หันเลย จึงถือว่าว่าง
        if (player != null && (player == transform || player.IsChildOf(transform)))
            player = null;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player != null)
        {
            // หันเฉพาะแนวนอน: ตัวผียังห้อยตรงจากเพดาน แค่หมุนหน้าไปหาผู้เล่น
            // (จุดหมุนของผีอยู่ที่เท้าบนเพดาน ถ้าหันแบบ 3 มิติทั้งตัวจะเอียงออกจากแนวดิ่ง)
            Vector3 direction = player.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.0001f)
            {
                // จุดสำคัญ: สั่งให้ LookRotation รู้ว่า "ทิศด้านบน" ของผีตัวนี้ คือการชี้ลงพื้น (Vector3.down)
                Quaternion targetRot = Quaternion.LookRotation(direction, Vector3.down);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSpeed);
            }
        }
    }
}
