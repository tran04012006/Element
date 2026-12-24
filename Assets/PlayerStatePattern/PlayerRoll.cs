using UnityEngine;

// Lan nguoi ve huong dang nhin. Van toc do PlayerController.FixedUpdate dat,
// ket thuc bang event Recover o cuoi clip Monk_Roll.
public class PlayerRoll : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;

    public float RollDirection { get; private set; }

    //constructor
    public PlayerRoll(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
    }

    public void Enter()
    {
        RollDirection = _playerController.isRight ? 1f : -1f;
        _animator.SetInteger("Status", 9);
    }

    public void Update()
    {
    }

    public void Exit()
    {
        // dung lai sau khi lan, khong bi truot tiep
        Rigidbody2D rb = _playerController.rigidbody2D;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
}
