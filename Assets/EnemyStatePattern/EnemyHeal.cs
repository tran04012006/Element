using UnityEngine;

// Hoi mau. Luong mau duoc cong qua animation event ApplyHeal; ket thuc bang Recover.
public class EnemyHeal : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;

    //constructor
    public EnemyHeal(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsBusy = true;
        _enemyController.SetHorizontalVelocity(0f);
        _animator.SetInteger("Status", 13);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
