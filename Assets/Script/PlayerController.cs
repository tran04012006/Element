using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /*
     * ================= HƯỚNG DẪN ĐIỀU KHIỂN =================
     *
     *  DI CHUYỂN
     *    A / D               Chạy sang trái / phải
     *    W                   Nhảy
     *    LeftShift           Lăn, né được mọi đòn (chỉ khi đứng trên đất)
     *
     *  TẤN CÔNG
     *    J / K / L           Đòn đánh 1 / 2 / 3
     *    O                   Đánh trên không (bấm khi đang nhảy)
     *    U                   Chiêu đặc biệt
     *
     *  PHÒNG THỦ
     *    S (giữ)             Đỡ đòn, phải quay mặt về phía địch
     *                        (chỉ khi đứng trên đất)
     *
     *  TỰ ĐỘNG
     *    Đứng yên một lúc    Ngồi thiền, bấm phím bất kỳ để thoát
     *
     *  Đổi phím: mục "Control" trong Inspector.
     *  Đổi tốc độ, thời gian chờ thiền: mục "Movement".
     *  Giá trị trong Inspector được ưu tiên hơn giá trị trong code.
     * ========================================================
     */
    [Header("Movement")]
    public bool isRight;
    public float moveX;
    public float moveY;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float rollSpeed = 8f;
    public float meditateDelay = 5f; // dung yen bao nhieu giay thi chuyen sang thien

    [Header("Combat")]
    public PlayerHealth health;
    [Tooltip("Luc Monk bi day lui khi do don thanh cong.")]
    public float blockKnockbackForce = 2f;
    private bool isMoving;
    private Vector2 direction;
    
    [Header("PlayerState")]
    private IPlayerStatePattern currentState;
    public PlayerIdle playerIdle;
    public PlayerRun playerRun;
    public PlayerJump playerJump;
    public PlayerAttack playerAttack;
    public PlayerTakeHit playerTakeHit;
    public PlayerTakeHitRecover playerTakeHitRecover;
    public PlayerRoll playerRoll;
    public PlayerDefend playerDefend;
    public PlayerMeditate playerMeditate;
    public PlayerDeath playerDeath;

    [Header("Control")]
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    public KeyCode atk1Key = KeyCode.J;
    public KeyCode atk2Key = KeyCode.K;
    public KeyCode atk3Key = KeyCode.L;
    public KeyCode airAttackKey = KeyCode.O;
    public KeyCode specialAttackKey = KeyCode.U;
    public KeyCode rollKey = KeyCode.LeftShift;
    public KeyCode defendKey = KeyCode.S;

    [Header("Component")]
    public Animator _animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rigidbody2D;
    // Cac vung danh theo thu tu trong Hierarchy, event DealDamage chon bang Int.
    private PlayerAttackRange[] attackRanges;
    public SpriteShake spriteShake;

    //attack
    public int attack1Damage = 10;
    public int attack2Damage = 10;
    public int attack3Damage = 10;
    public int airAttackDamage = 10;
    public int specialAttackDamage = 10;
    [Header("Knockback (luc day lui enemy cua tung don)")]
    public KnockbackData attack1Knockback = new KnockbackData(4f, 2f);
    public KnockbackData attack2Knockback = new KnockbackData(4f, 2f);
    public KnockbackData attack3Knockback = new KnockbackData(4f, 2f);
    public KnockbackData airAttackKnockback = new KnockbackData(4f, 2f);
    public KnockbackData specialAttackKnockback = new KnockbackData(4f, 2f);

    [Header("HitFeedbackProfile")]
    public HitFeedbackProfile attack1Feedback;
    public HitFeedbackProfile attack2Feedback;
    public HitFeedbackProfile attack3Feedback;
    public HitFeedbackProfile airAttackFeedback;
    public HitFeedbackProfile specialAttackFeedback;
    public HitFeedbackProfile CurrentAttackFeedback { get; set; }
    // PlayerAttack.Enter gan theo don dang danh, DealDamage doc hai gia tri nay.
    public int CurrentAttackDamage { get; set; }
    public KnockbackData CurrentAttackKnockback { get; set; }
    public enum AttackType
    {
        Attack1,
        Attack2,
        Attack3,
        AirAttack,
        NoAttack,
        SpecialAttack, // de sau NoAttack de khong lam lech gia tri da luu trong scene
    }
    public AttackType currentAttackType;
    
    [Header("Boolean")]
    public bool isGround = true;
    public bool isJumping = false;
    public bool recover = false;
    public bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        spriteShake = GetComponent<SpriteShake>();

        //player
        playerIdle = new PlayerIdle(this);
        playerRun = new PlayerRun(this);
        playerJump = new PlayerJump(this);
        playerAttack = new PlayerAttack(this);
        playerTakeHit = new PlayerTakeHit(this);
        playerTakeHitRecover = new PlayerTakeHitRecover(this);
        playerRoll = new PlayerRoll(this);
        playerDefend = new PlayerDefend(this);
        playerMeditate = new PlayerMeditate(this);
        playerDeath = new PlayerDeath(this);
        ChangeState(playerIdle);
        currentAttackType = AttackType.NoAttack;
        //attack
        attackRanges = GetComponentsInChildren<PlayerAttackRange>();
        health = GetComponent<PlayerHealth>();
        if (health == null)
        {
            Debug.LogWarning("PlayerController: thieu PlayerHealth, tu them vao.", this);
            health = gameObject.AddComponent<PlayerHealth>();
        }
    }
    public void FixedUpdate()
    {
        if (currentState == playerRoll)
        {
            rigidbody2D.linearVelocity = 
            new Vector2(playerRoll.RollDirection 
            * rollSpeed, rigidbody2D.linearVelocity.y);
            return;
        }

        if (!CanControl())
            return;

        if (Input.GetKey(leftKey) 
        || Input.GetKey(rightKey))
            rigidbody2D.linearVelocity = new Vector2(moveX * moveSpeed, rigidbody2D.linearVelocity.y);
    }
    // Update is called once per frame
    void Update()
    {
        if (isDead)
            return;

        if (CanControl())
            Direction();
        Movement();
        Attack();
        if (moveX == 0)
        {
            isMoving = false;
        }
        else
        {
            isMoving = true;
        }
        currentState.Update();
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("isGround"))
        {
            //dang cham dat
            isGround = true;
            isJumping = false;
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("isGround"))
        {
            //dang roi khoi dat
            isGround = false;
        }
        
    }

    public void Movement()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");
    }

    private void Direction()
    {
        if (moveX == -1 && Input.GetKey(leftKey))
        {
            //di sang trai
            //Debug.Log("di sang trai");
            isRight = false;
            spriteRenderer.flipX = true;
            FlipAttackRanges();
        }
        
        if (moveX == 1 && Input.GetKey(rightKey))
        {
            //di sang phai
            isRight = true;
            spriteRenderer.flipX = false;
            FlipAttackRanges();
        }

        if (Input.GetKey(upKey))
        {
            //neu nguoi choi muon player nhay len khi player dang cham dat
            if (isGround == true)
            {
                isJumping = true;
                rigidbody2D.linearVelocity = new Vector2(rigidbody2D.linearVelocity.x, jumpForce);
            }
        }
    }
    
    // lat tat ca vung danh theo huong mat
    private void FlipAttackRanges()
    {
        foreach (PlayerAttackRange range in attackRanges)
            range.SetFacing(isRight);
    }

    public void ChangeState(IPlayerStatePattern newState)
    {
        if (currentState == newState)
            return;

        currentState?.Exit();

        currentState = newState;
        currentState.Enter();
    }
    

    void Attack()
    {
        recover = false;
        if (Input.GetKeyDown(atk1Key))
        {
            currentAttackType = AttackType.Attack1;
        }

        if (Input.GetKeyDown(atk2Key))
        {
            currentAttackType = AttackType.Attack2;
        }
        
        if (Input.GetKeyDown(atk3Key))
        {
            currentAttackType = AttackType.Attack3;
        }

        if (Input.GetKeyDown(airAttackKey))
        {
            currentAttackType = AttackType.AirAttack;
        }

        if (Input.GetKeyDown(specialAttackKey))
        {
            currentAttackType = AttackType.SpecialAttack;
        }

        //Debug.Log("currentAttackType: " + currentAttackType);
    }

    public void Recover()
    {
        if (isDead)
            return;

        Debug.Log("chay recover");
        currentAttackType = AttackType.NoAttack;
        //isTakingHit = false;
        ChangeState(playerIdle);
    }

    // Khong cho di chuyen / nhay / 
    // quay mat khi dang lan, do don 
    // hoac da chet.
    private bool CanControl()
    {
        return !isDead && currentState != 
        playerRoll && currentState != 
        playerDefend
               && currentState != playerTakeHit
               && currentState != playerTakeHitRecover;
    }

    // Goi tu EnemyController.DealDamage. sourcePos la vi tri ke danh.
    // knockdown = true: bi danh nga roi dung day (TakeHitRecover) thay vi TakeHit thuong.
    public void ReceiveHit(int damage, Vector2 sourcePos, KnockbackData knockback, float facingDirX, bool knockdown = false)
    {
        //nếu đã chết thì bỏ qua
        if (isDead)
            return;

        // đang lăn thì ko có sát thương
        if (currentState == playerRoll)
            return;

        // dang do va nhin ve phia ke danh: chan hoan toan
        bool facingSource = isRight == (sourcePos.x > transform.position.x);
        //đang defend và nhìn về phía enemy
        if (currentState == playerDefend && facingSource)
        {
            CombatUtils.Knockback(rigidbody2D, sourcePos, blockKnockbackForce, 0f, facingDirX);
            return;
        }

        health.TakeDamage(damage);
        if (health.IsDead)
        {
            Die();
            return;
        }

        if (spriteShake != null)
            spriteShake.Play();

        if (HitSparkPool.Instance != null)
            HitSparkPool.Instance.Play(transform.position);
        if (knockdown)
            ChangeState(playerTakeHitRecover);
        else
            ChangeState(playerTakeHit);
        CombatUtils.Knockback(rigidbody2D, sourcePos, knockback.force, knockback.upForce, facingDirX);
    }

    // Lan va do don chi dung duoc khi dang dung tren dat (goi tu PlayerIdle va PlayerRun).
    public bool TryGroundAction()
    {
        if (!isGround)
            return false;

        if (Input.GetKeyDown(rollKey))
        {
            ChangeState(playerRoll);
            return true;
        }

        if (Input.GetKey(defendKey))
        {
            ChangeState(playerDefend);
            return true;
        }

        return false;
    }

    // Goi khi mau ve 0 (chua co he thong mau cho player).
    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentAttackType = AttackType.NoAttack;
        ChangeState(playerDeath);
    }

    // Animation event o frame ra don cua cac clip tan cong. Trong cua so Animation, chon event roi dien:
    //   Int   = thu tu vung danh PlayerAttackRange trong Hierarchy (0 = HitBox)
    //   Float = knockbackMultiplier (0 = giu nguyen luc, 0.2 = con 20%)
    //   String = "knockdown"        (danh nga enemy: TakeHitRecover; de trong = TakeHit thuong)
    public void DealDamage(AnimationEvent animationEvent)
    {
        // don da bi ngat (trung don, chet) thi khong gay sat thuong
        if (isDead || currentState != playerAttack)
            return;

        int attackRangeIndex = animationEvent.intParameter;
        float knockbackMultiplier = animationEvent.floatParameter;
        bool knockdown = string.Equals(animationEvent.stringParameter?.Trim(), "knockdown", StringComparison.OrdinalIgnoreCase);

        if (attackRangeIndex < 0 || attackRangeIndex >= attackRanges.Length)
        {
            Debug.LogWarning($"PlayerController: khong co vung danh so {attackRangeIndex}, kiem tra PlayerAttackRange va event DealDamage.", this);
            return;
        }

        KnockbackData knockback = CurrentAttackKnockback;
        if (knockbackMultiplier > 0f)
        {
            knockback.force *= knockbackMultiplier;
            knockback.upForce *= knockbackMultiplier;
        }

        float facingDirX = isRight ? 1f : -1f;
        attackRanges[attackRangeIndex].DealDamage(CurrentAttackDamage, transform.position, knockback, facingDirX, knockdown, CurrentAttackFeedback);
    }
}
