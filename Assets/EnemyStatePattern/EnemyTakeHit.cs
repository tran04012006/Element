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
        _enemyController.SetHorizontalVelocity(0f);
        _animator.SetInteger("Status", 2);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
