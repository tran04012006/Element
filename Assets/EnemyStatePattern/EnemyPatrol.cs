using UnityEngine;

// Di qua lai, quay dau sau moi patrolSwitchTime giay.
public class EnemyPatrol : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;
    private float _direction = -1f;
    private float _timer;

    //constructor
    public EnemyPatrol(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 3);
        _direction = _enemyController.IsFacingRight ? 1f : -1f;
        _timer = _enemyController.patrolSwitchTime;
        _enemyController.FaceDirection(_direction);
    }

    public void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            _direction = -_direction;
            _timer = _enemyController.patrolSwitchTime;
            _enemyController.FaceDirection(_direction);
        }

        _enemyController.SetHorizontalVelocity(_direction * _enemyController.moveSpeed);
    }

    public void Exit()
    {
        _enemyController.SetHorizontalVelocity(0f);
    }
}
