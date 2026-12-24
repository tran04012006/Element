using System;
using UnityEngine;

// Di ve phia Player. Dung cho ca Chase (Walk, Status 3) va Surf (Status 4), chi khac toc do.
public class EnemyChase : IEnemyStatePattern
{
    private const float StopDistanceX = 0.1f;

    private EnemyController _enemyController;
    private Animator _animator;
    private int _status;
    private Func<float> _speed;

    //constructor
    public EnemyChase(EnemyController _enemyController, int status, Func<float> speed)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
        _status = status;
        _speed = speed;
    }

    public void Enter()
    {
        _animator.SetInteger("Status", _status);
    }

    public void Update()
    {
        Transform target = _enemyController.Target;
        if (target == null)
        {
            _enemyController.SetHorizontalVelocity(0f);
            return;
        }

        float dx = target.position.x - _enemyController.transform.position.x;
        if (Mathf.Abs(dx) < StopDistanceX)
        {
            _enemyController.SetHorizontalVelocity(0f);
            return;
        }

        _enemyController.FaceDirection(dx);
        //Mathf.Sign(dx) lay dau cua dx, neu + thi sang phai
        /// neu - thi sang trai
        _enemyController.SetHorizontalVelocity(Mathf.Sign(dx) * _speed());
    }

    public void Exit()
    {
        _enemyController.SetHorizontalVelocity(0f);
    }

    public override string ToString() => $"EnemyChase({_status})";
}
