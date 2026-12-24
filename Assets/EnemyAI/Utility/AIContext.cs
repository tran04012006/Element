using UnityEngine;

// Du lieu ve tinh huong hien tai, duoc build lai 
// moi lan UtilityBrain ra quyet dinh.
// Cac Consideration chi doc tu day, khong tu di 
// tim du lieu.
public class AIContext
{
    [Header("Self")]
    public EnemyController self;
    public float healthPercent;
    public bool isGrounded;
    [Header("Target")]
    public Transform target;
    public bool canSeeTarget;
    public bool targetIsAttacking;
    public float distance; //vị trí giữa target và self
    public float normalizedDistance; // 0 = sat ben, 1 = o ria tam nhin (hoac khong thay)
    public float heightDiff;         // > 0 khi target cao hon enemy
    public bool inAttackRange;


    private Transform cachedTarget;
    private PlayerController cachedPlayer;

    public void Refresh(EnemyController controller)
    {
        self = controller;
        EnemySensor sensor = controller.sensor;
        //để tránh maxDistance = 0, thì phép chia ở dưới sẽ sai
        float maxDistance = sensor != null ? Mathf.Max(0.01f, sensor.distance) : 10f;

        target = sensor != null ? sensor.Target : null;
        canSeeTarget = target != null;

        if (canSeeTarget)
        {
            Vector2 delta = target.position - controller.transform.position;
            distance = delta.magnitude;
            normalizedDistance = Mathf.Clamp01(distance / maxDistance);
            heightDiff = delta.y;
        }
        else
        {
            distance = maxDistance;
            normalizedDistance = 1f;
            heightDiff = 0f;
        }

        inAttackRange = controller.attackPlayer;
        targetIsAttacking = IsTargetAttacking();
        healthPercent = controller.health != null ? controller.health.Percent : 1f;
        isGrounded = controller.isGrounded;
    }

    private bool IsTargetAttacking()
    {
        if (target == null)
            return false;

        if (target != cachedTarget)
        {
            cachedTarget = target;
            cachedPlayer = target.GetComponentInParent<PlayerController>();
        }

        return cachedPlayer != null && cachedPlayer.currentAttackType != PlayerController.AttackType.NoAttack;
    }
}
