using UnityEngine;

// Giu phim defend de do don, tha phim thi ve Idle.
public class PlayerDefend : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;
    private Rigidbody2D _rigidbody2D;

    //constructor
    public PlayerDefend(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
        _rigidbody2D = _playerController.GetComponent<Rigidbody2D>();
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 11);
        _rigidbody2D.linearVelocity = new Vector2(0f, _rigidbody2D.linearVelocity.y); // dung lai khi do
    }

    public void Update()
    {
        // bo qua phim tan cong khi dang do, tranh danh tre sau khi tha phim
        _playerController.currentAttackType = PlayerController.AttackType.NoAttack;

        if (!Input.GetKey(_playerController.defendKey))
        {
            _playerController.ChangeState(_playerController.playerIdle);
        }
    }

    public void Exit()
    {
    }
}
