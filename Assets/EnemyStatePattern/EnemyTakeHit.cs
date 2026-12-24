using UnityEngine;

// Kich hoat boi EnemyController.ReceiveHit. Ket thuc bang animation event Recover.
public class EnemyTakeHit : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;

    //constructor
    public EnemyTakeHit(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true;
        // bi day lui ra xa nguoi danh
        CombatUtils.Knockback(_enemyController.rb, _enemyController.LastHitSource, _enemyController.receiveKnockbackForce);
        _animator.SetInteger("Status", 2);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
