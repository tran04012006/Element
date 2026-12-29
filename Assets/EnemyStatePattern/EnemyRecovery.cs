using UnityEngine;

// Kich hoat boi EnemyController.ReceiveHit. Ket thuc bang animation event Recover.
public class EnemyRecovery : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;
    private float _timer;

    //constructor
    public EnemyRecovery(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true; // khóa AI
        _enemyController.SetHorizontalVelocity(0f);
        _timer = _enemyController.CurrentAttackRecovery;
        _enemyController._animator.SetInteger("Status", 0); // idle
    }


    public void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
            _enemyController.Recover();
    }

    public void Exit()
    {
    }
}

