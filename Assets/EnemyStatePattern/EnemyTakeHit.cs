using UnityEngine;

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
        _animator.SetInteger("Status", 2);
    }

    public void Update()
    {
        if (_enemyController.attackPlayer == true)
        { 
            Debug.Log("chuyen sang attack");
            _enemyController.ChangeState(_enemyController.enemyAttack);
        }
    }


    public void Exit()
    {
        
    }
}