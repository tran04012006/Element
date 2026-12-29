using UnityEngine;

// State dung chung cho cac don danh chay mot lan (Attack1/2/3, SuperAttack, AirAttack).
// Khoa Brain (IsBusy) cho toi khi animation event Recover o cuoi clip duoc goi.
public class EnemyOneShot : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;
    private int _status;
    private System.Func<int> _damage;
    private System.Func<KnockbackData> _knockback;
    private System.Func<float> _recovery;
    //constructor
    public EnemyOneShot(EnemyController _enemyController, int status, System.Func<int> damage, System.Func<KnockbackData> knockback,
    System.Func<float> recovery)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
        _status = status;
        _damage = damage;
        _knockback = knockback;
        _recovery = recovery;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true;
        _enemyController.CurrentAttackDamage = _damage(); // DealDamage doc gia tri nay
        _enemyController.CurrentAttackKnockback = _knockback();
        _enemyController.CurrentAttackRecovery = _recovery();
        
        _enemyController.FaceTarget();
        if (_enemyController.isGrounded)
            _enemyController.SetHorizontalVelocity(0f);
        _animator.SetInteger("Status", _status);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }

    public override string ToString() => $"EnemyOneShot({_status})";
}
