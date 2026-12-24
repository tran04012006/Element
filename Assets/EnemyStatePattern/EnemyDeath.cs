using UnityEngine;

// Trang thai cuoi cung: khoa Brain vinh vien, tat va cham.
public class EnemyDeath : IEnemyStatePattern
{
    private EnemyController _enemyController;
    private Animator _animator;

    //constructor
    public EnemyDeath(EnemyController _enemyController)
    {
        this._enemyController = _enemyController;
        _animator = _enemyController._animator;
    }

    public void Enter()
    {
        _enemyController.IsDead = true;
        _enemyController.IsBusy = true;
        _animator.SetInteger("Status", 14);

        // dung yen tai cho truoc khi tat collider, de khong roi xuyen dat
        Rigidbody2D rb = _enemyController.rb;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        foreach (Collider2D col in _enemyController.GetComponentsInChildren<Collider2D>())
            col.enabled = false;
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
