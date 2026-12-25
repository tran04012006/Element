using UnityEngine;

public static class CombatUtils
{
    // Gia tri tru tu tu, dung de giam knockbackVelocity ve 0
    public static float knockbackDamping = 25f;
    public static float testKnockbackForce = 20f;

    // Day rb ra xa diem "from" theo truc x, 
    // kem mot chut luc nang len.
    public static void Knockback(Rigidbody2D rb, Vector2 sourcePosition, float force, float upForce = 2f, float facingDirX = 1f)
    {
        if (rb == null || force <= 0f)
            return;

        //sourcePosition: vị trí của nguồn gây ra lực
        //lấy đích trừ gốc, sẽ ra vector đi từ gốc tới đích, cụ thể là vector từ enemy tới player. Như vậy, player sẽ bị đẩy ra xa enemy
        Vector2 away = rb.position - sourcePosition;
        away.y = 0f; //để chiều y = 0, để vật chỉ bị đẩy theo chiều ngang

        //nếu enemy và player đứng trùng vị trí thì away = 0, player sẽ ko bị đẩy. Khi đó đẩy theo hướng quay mặt của kẻ đánh (facingDirX: 1 = phải, -1 = trái)
        if (away.sqrMagnitude < 0.001f)
            away = new Vector2(facingDirX, 0f);

        Vector2 velocity = away.normalized * force;

        //có upForce thì hất lên, ko có thì giữ nguyên vận tốc y hiện tại
        velocity.y = upForce > 0f ? upForce : rb.linearVelocity.y;

        rb.linearVelocity = velocity;
    }

}
