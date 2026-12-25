using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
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
    
    //attack
    public HitBox hitBox;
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
        //player
        playerIdle = new PlayerIdle(this);
        playerRun = new PlayerRun(this);
        playerJump = new PlayerJump(this);
        playerAttack = new PlayerAttack(this);
        playerTakeHit = new PlayerTakeHit(this);
        playerRoll = new PlayerRoll(this);
        playerDefend = new PlayerDefend(this);
        playerMeditate = new PlayerMeditate(this);
        playerDeath = new PlayerDeath(this);
        ChangeState(playerIdle);
        currentAttackType = AttackType.NoAttack;
        //attack
        hitBox = GetComponentInChildren<HitBox>();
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
            Debug.Log("di sang trai");
            isRight = false;
            spriteRenderer.flipX = true;
            hitBox._boxCollider2D.offset = new Vector2(-1.142364f, -0.1456808f);
        }
        
        if (moveX == 1 && Input.GetKey(rightKey))
        {
            //di sang phai
            isRight = true;
            spriteRenderer.flipX = false;
            hitBox._boxCollider2D.offset = new Vector2(1.142364f, -0.1456808f);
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
        DisableHitBox(); // phong khi clip bi ngat truoc event DisableHitBox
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
               && currentState != playerTakeHit;
    }

    // Goi tu EnemyController.DealDamage. sourcePos la vi tri ke danh.
    public void ReceiveHit(int damage, Vector2 sourcePos, KnockbackData knockback, float facingDirX)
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

    public void EnableHitBox()
    {
        hitBox.EnableHitBox();
    }

    public void DisableHitBox()
    {
        hitBox.DisableHitBox();
    }
}
