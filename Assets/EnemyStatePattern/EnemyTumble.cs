using UnityEngine;

// Lan ne ra xa Player. Ket thuc bang animation event Recover.
public class EnemyTumble : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;
    private float _direction;

    //constructor
    public EnemyTumble(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true;
        _enemyController.FaceTarget();
        // lan nguoc huong dang nhin (ra xa Player)
        _direction = _enemyController.IsFacingRight ? -1f : 1f;
        _animator.SetInteger("Status", 11);
    }

    public void Update()
    {
        _enemyController.SetHorizontalVelocity(_direction * _enemyController.tumbleForce);
    }

    public void Exit()
    {
        _enemyController.SetHorizontalVelocity(0f);
    }
}
