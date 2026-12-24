using UnityEngine;

public static class CombatUtils
{
    // Day rb ra xa diem "from" theo truc x, 
    // kem mot chut luc nang len.
    public static void Knockback(Rigidbody2D rb, 
    Vector2 from, float force, 
    float upForce = 2f)
    {
        if (rb == null || force <= 0f)
            return;

        float dir = rb.position.x >= from.x ? 1f : -1f;
        rb.linearVelocity = new Vector2(dir * force, upForce);
    }
}
