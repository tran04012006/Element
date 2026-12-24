using UnityEngine;

// Do don trong defendDuration giay. Trong luc nay ReceiveHit bi chan.
public class EnemyDefend : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;
    private float _timer;

    //constructor
    public EnemyDefend(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true;
        _enemyController.IsDefending = true;
        _enemyController.FaceTarget();
        _enemyController.SetHorizontalVelocity(0f);
        _timer = _enemyController.defendDuration;
        _animator.SetInteger("Status", 12);
    }

    public void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
            _enemyController.Recover();
    }

    public void Exit()
    {
        _enemyController.IsDefending = false;
    }
}
