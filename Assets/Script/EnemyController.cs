using System;
using UnityEngine;

// Thuc thi hanh dong cua enemy. Viec CHON hanh dong do UtilityBrain lam;
// controller chi xu ly cac su kien bat buoc: bi danh (ReceiveHit), 
// het mau (Death) va Recover tu animation event.
public class EnemyController : MonoBehaviour
{
    [Header("Component")]
    public Animator _animator;
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public EnemyHealth health;
    public EnemySensor sensor;
    [Tooltip("Vung danh chinh, bao cho AI biet Player trong tam. De trong = vung Attack dau tien.")]
    public Transform attackRange;

    [Header("Movement")]
    public float moveSpeed = 10f;
    public float surfSpeed = 10f;
    public float jumpForce = 8f;
    public float tumbleForce = 6f;
    [Tooltip("So giay di mot huong truoc khi quay dau khi Patrol.")]
    public float patrolSwitchTime = 2f;

    [Header("Combat")]
    public int healAmount = 20;
    public float defendDuration = 0.6f;
    public int attack1Damage = 10;
    public int attack2Damage = 15;
    public int attack3Damage = 20;
    public int superAttackDamage = 35;
    public int airAttackDamage = 15;
    [Header("Knockback (luc day lui Player cua tung don)")]
    public KnockbackData attack1Knockback = new KnockbackData(5f, 2f);
    public KnockbackData attack2Knockback = new KnockbackData(6f, 2f);
    public KnockbackData attack3Knockback = new KnockbackData(8f, 3f);
    public KnockbackData superAttackKnockback = new KnockbackData(12f, 6f);
    public KnockbackData airAttackKnockback = new KnockbackData(6f, 4f);
    public int CurrentAttackDamage { get; set; }
    public KnockbackData CurrentAttackKnockback { get; set; }

    [Header("Facing")]
    [Tooltip("Sprite goc (flipX = false) quay mat sang phai?")]
    public bool spriteFacesRight = true;

    [Header("Boolean")]
    public bool attackPlayer = false;
    public bool isGrounded = true;
    public bool IsBusy { get; set; }
    public bool IsDead { get; set; }
    public bool IsDefending { get; set; }
    public bool IsFacingRight { get; private set; }

    [Header("EnemyState")]
    private IEnemyStatePattern currentState;
    public IEnemyStatePattern CurrentState => currentState;
    public EnemyIdle enemyIdle;
    public EnemyPatrol enemyPatrol;
    public EnemyChase enemyChase;
    public EnemyChase enemySurf;
    public EnemyOneShot enemyAttack1;
    public EnemyOneShot enemyAttack2;
    public EnemyOneShot enemyAttack3;
    public EnemyOneShot enemySuperAttack;
    public EnemyOneShot enemyAirAttack;
    public EnemyJump enemyJump;
    public EnemyTumble enemyTumble;
    public EnemyDefend enemyDefend;
    public EnemyHeal enemyHeal;
    public EnemyTakeHit enemyTakeHit;
    public EnemyTakeHitRecover enemyTakeHitRecover;
    public EnemyDeath enemyDeath;

    [Header("Recovery (so giay ho sau tung don)")]
    public float attack1Recovery = 4f;
    public float attack2Recovery = 5f;
    public float attack3Recovery = 10f;
    public float superAttackRecovery = 17f;
    public float CurrentAttackRecovery { get; set; }
    public EnemyRecovery enemyRecovery;

    // Gia tri ban dau cua tung vung trong attackRanges, de lat doi xung theo huong mat.
    private bool initialFacingRight;
    private Vector3[] initialAttackPos;
    private Vector3[] initialAttackScale;
    // Cac vung danh theo thu tu trong Hierarchy: 0 = Attack (ngan), 1 = AttackLong (dai).
    private Attack[] attackRanges;
    private SpriteShake spriteShake;
    private void Awake()
    {
        spriteShake = GetComponent<SpriteShake>();
        _animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<EnemyHealth>();
        sensor = GetComponent<EnemySensor>();
        //lay tat ca component co scrip Attack
        attackRanges = GetComponentsInChildren<Attack>();
        if (attackRange == null && attackRanges.Length > 0)
            attackRange = attackRanges[0].transform;

        if (rb == null)
            Debug.LogWarning("EnemyController: can them Rigidbody2D de enemy di chuyen va nhay.", this);

        initialFacingRight = spriteRenderer != null && (spriteFacesRight != spriteRenderer.flipX);
        IsFacingRight = initialFacingRight;
        initialAttackPos = new Vector3[attackRanges.Length];
        initialAttackScale = new Vector3[attackRanges.Length];
        for (int i = 0; i < attackRanges.Length; i++)
        {
            initialAttackPos[i] = attackRanges[i].transform.localPosition;
            initialAttackScale[i] = attackRanges[i].transform.localScale;
        }
        if (sensor != null)
            sensor.facingRight = IsFacingRight;

        enemyIdle = new EnemyIdle(this);
        enemyPatrol = new EnemyPatrol(this);
        enemyChase = new EnemyChase(this, 3, () => moveSpeed);
        enemySurf = new EnemyChase(this, 4, () => surfSpeed);
        enemyAttack1 = new EnemyOneShot(this, 1, () => attack1Damage, () => attack1Knockback, () => attack1Recovery);
        enemyAttack2 = new EnemyOneShot(this, 5, () => attack2Damage, () => attack2Knockback, () => attack2Recovery);
        enemyAttack3 = new EnemyOneShot(this, 6, () => attack3Damage, () => attack3Knockback, () => attack3Recovery);
        enemySuperAttack = new EnemyOneShot(this, 7, () => superAttackDamage, () => superAttackKnockback, () => superAttackRecovery);
        enemyAirAttack = new EnemyOneShot(this, 8, () => airAttackDamage, () => airAttackKnockback, () => 0f); //air ko có recovery
        enemyJump = new EnemyJump(this);
        enemyTumble = new EnemyTumble(this);
        enemyDefend = new EnemyDefend(this);
        enemyHeal = new EnemyHeal(this);
        enemyTakeHit = new EnemyTakeHit(this);
        enemyTakeHitRecover = new EnemyTakeHitRecover(this);
        enemyDeath = new EnemyDeath(this);
        enemyRecovery = new EnemyRecovery(this);

        ChangeState(enemyIdle);
    }

    private void Update()
    {
        currentState?.Update();
    }

    public void ChangeState(IEnemyStatePattern newState)
    {
        if (newState == null || currentState == newState)
            return;


        currentState?.Exit();

        currentState = newState;
        currentState.Enter();
    }

    public IEnemyStatePattern GetState(EnemyActionType type)
    {
        switch (type)
        {
            case EnemyActionType.Idle: return enemyIdle;
            case EnemyActionType.Patrol: return enemyPatrol;
            case EnemyActionType.Chase: return enemyChase;
            case EnemyActionType.Surf: return enemySurf;
            case EnemyActionType.Attack1: return enemyAttack1;
            case EnemyActionType.Attack2: return enemyAttack2;
            case EnemyActionType.Attack3: return enemyAttack3;
            case EnemyActionType.SuperAttack: return enemySuperAttack;
            case EnemyActionType.Jump: return enemyJump;
            case EnemyActionType.AirAttack: return enemyAirAttack;
            case EnemyActionType.Tumble: return enemyTumble;
            case EnemyActionType.Defend: return enemyDefend;
            case EnemyActionType.Heal: return enemyHeal;
            default: return enemyIdle;
        }
    }

    // Goi tu PlayerAttackRange khi Player ra don. sourcePos la vi tri nguoi danh, dung de day lui.
    // knockdown = true: bi danh nga roi dung day (TakeHitRecover) thay vi TakeHit thuong.
    public void ReceiveHit(int damage, Vector2 sourcePos,
    KnockbackData knockback, float facingDirX, bool knockdown = false, HitFeedbackProfile feedback = null)
    {
        if (IsDead || IsDefending)
            return;

        if (health != null)
        {
            health.TakeDamage(damage);
            if (feedback != null && HitFeedbackPlayer.Instance != null)
                HitFeedbackPlayer.Instance.Play(feedback, transform.position);
            if (health.IsDead)
            {
                ChangeState(enemyDeath);
                return;
            }
        }

        if (spriteShake != null)
            spriteShake.Play();

        if (HitSparkPool.Instance != null)
            HitSparkPool.Instance.Play(transform.position);

        if (knockdown)
            ChangeState(enemyTakeHitRecover);
        else
            ChangeState(enemyTakeHit);
        // dat o day thay vi EnemyTakeHit.Enter: don nhieu hit khong goi lai Enter
        CombatUtils.Knockback(rb, sourcePos, knockback.force, knockback.upForce, facingDirX);
    }

    // Animation event o cuoi cac clip one-shot: tra quyen quyet dinh ve UtilityBrain.
    public void Recover()
    {
        if (IsDead)
            return;

        if (currentState == enemyAttack1 || currentState == enemyAttack2 ||
    currentState == enemyAttack3 || currentState == enemySuperAttack)
        {
            if (isGrounded == true && CurrentAttackRecovery > 0f)
            {
                ChangeState(enemyRecovery);
                return;
            }
        }
        IsBusy = false;
        ChangeState(isGrounded ? (IEnemyStatePattern)enemyIdle : enemyJump);
    }

    // Trong cua so Animation, chon event roi dien:
    //   Int   = attackRangeIndex    (0 = Attack || 1 = AttackLong || 2 = AttackLong (1))
    //   Float = knockbackMultiplier (0 = giu nguyen luc, 0.2 = con 20%)
    //   String = "knockdown"        (danh nga Player: TakeHitRecover; de trong = TakeHit thuong)
    public void DealDamage(AnimationEvent animationEvent)
    {
        if (IsDead)
            return;

        int attackRangeIndex = animationEvent.intParameter;
        float knockbackMultiplier = animationEvent.floatParameter;
        bool knockdown = string.Equals(animationEvent.stringParameter?.Trim(), "knockdown", StringComparison.OrdinalIgnoreCase);

        if (attackRangeIndex < 0 || attackRangeIndex >= attackRanges.Length)
        {
            Debug.LogWarning($"EnemyController: khong co vung danh so {attackRangeIndex}, kiem tra AttackLong va event DealDamage.", this);
            return;
        }

        PlayerController player = attackRanges[attackRangeIndex].Player;
        //Debug.Log("player: " + player);
        if (player == null)
            return;

        KnockbackData knockback = CurrentAttackKnockback;
        if (knockbackMultiplier > 0f)
        {
            knockback.force *= knockbackMultiplier;
            knockback.upForce *= knockbackMultiplier;
        }

        float facingDirX = IsFacingRight ? 1f : -1f;
        player.ReceiveHit(CurrentAttackDamage, transform.position, knockback, facingDirX, knockdown);
    }

    // Animation event giua clip Heal.
    public void ApplyHeal()
    {
        if (health != null && !IsDead)
            health.Heal(healAmount);
    }

    public Transform Target => sensor != null ? sensor.Target : null;

    public void SetHorizontalVelocity(float vx)
    {
        if (rb != null)
        {
            rb.linearVelocity =
            new Vector2(vx, rb.linearVelocity.y);
        }
    }

    public void FaceTarget()
    {
        Transform target = Target;
        if (target != null)
            FaceDirection(target.position.x - transform.position.x);
    }

    public void FaceDirection(float dirX)
    {
        if (Mathf.Approximately(dirX, 0f))
            return;

        IsFacingRight = dirX > 0f;
        if (spriteRenderer != null)
            spriteRenderer.flipX = spriteFacesRight ? !IsFacingRight : IsFacingRight;
        if (sensor != null)
            sensor.facingRight = IsFacingRight;

        // lat tat ca vung danh theo huong mat
        float sign = IsFacingRight == initialFacingRight ? 1f : -1f;
        for (int i = 0; i < attackRanges.Length; i++)
        {
            Transform range = attackRanges[i].transform;
            // vung nam trong vung khac da quay theo cha, lat nua se bi nguoc
            if (range.parent != transform)
                continue;

            Vector3 pos = initialAttackPos[i];
            Vector3 scale = initialAttackScale[i];
            range.localPosition = new Vector3(pos.x * sign, pos.y, pos.z);
            range.localScale = new Vector3(scale.x * sign, scale.y, scale.z);
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("isGround"))
            isGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("isGround"))
            isGrounded = false;
    }
}
