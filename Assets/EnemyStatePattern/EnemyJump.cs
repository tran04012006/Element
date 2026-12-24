using UnityEngine;

// Nhay ve phia Player: JumpUp (Status 9) khi dang len, JumpDown (Status 10) khi roi.
// Trong luc o tren khong, Brain chi duoc chon cac action usableInAir (AirAttack).
// Neu vao state nay khi dang o tren khong (vi du sau AirAttack), chi roi xuong, khong nhay them.
public class EnemyJump : IEnemyStatePattern
{
    private const float MinAirTime = 0.1f;

    private EnemyController _enemyController;
    private Animator _animator;
    private float _airTime;
    private bool _falling;

    //constructor
    public EnemyJump(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _airTime = 0f;
        Rigidbody2D rb = _enemyController.rb;

        if (_enemyController.isGrounded && rb != null)
        {
            _enemyController.FaceTarget();
            float vx = (_enemyController.IsFacingRight ? 1f : -1f) * _enemyController.moveSpeed;
            rb.linearVelocity = new Vector2(vx, _enemyController.jumpForce);
            _falling = false;
            _animator.SetInteger("Status", 9);
        }
        else
        {
            _falling = true;
            _animator.SetInteger("Status", 10);
        }
    }

    public void Update()
    {
        Rigidbody2D rb = _enemyController.rb;
        _airTime += Time.deltaTime;

        if (!_falling && rb != null && rb.linearVelocity.y < 0f)
        {
            _falling = true;
            _animator.SetInteger("Status", 10);
        }

        // Cham dat: ket thuc hanh dong, tra quyen ve Brain.
        if (_airTime > MinAirTime && _enemyController.isGrounded)
            _enemyController.Recover();
    }

    public void Exit()
    {
    }
}
