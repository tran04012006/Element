using UnityEngine;

// Trang thai cuoi: khong co transition ra ngoai, clip MonkDeath khong loop va khong co Recover.
public class PlayerDeath : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;
    private Rigidbody2D _rigidbody2D;

    //constructor
    public PlayerDeath(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
        _rigidbody2D = _playerController.GetComponent<Rigidbody2D>();
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 13);
        _rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocity.y);
        _playerController.DisableHitBox();
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
