using UnityEngine;

// Bi danh nga roi dung day (event DealDamage cua Monk co String = "knockdown").
// Kich hoat boi EnemyController.ReceiveHit. Ket thuc bang animation event Recover.
public class EnemyTakeHitRecover : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;

    //constructor
    public EnemyTakeHitRecover(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true;
        _animator.SetInteger("Status", 15);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
