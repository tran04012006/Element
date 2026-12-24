using UnityEngine;

public class EnemyIdle : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;

    //constructor
    public EnemyIdle(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 0);
        _enemyController.SetHorizontalVelocity(0f);
    }

    public void Update()
    {
        // khong tu chuyen state: UtilityBrain quyet dinh
    }

    public void Exit()
    {
    }
}
