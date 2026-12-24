using UnityEngine;

// Tu vao khi dung yen du lau (PlayerController.meditateDelay). Bam phim bat ky thi ve Idle.
public class PlayerMeditate : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;

    //constructor
    public PlayerMeditate(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
    }

    public void Enter()
    {
        _animator.SetInteger("Status", 12);
    }

    public void Update()
    {
        if (Input.anyKeyDown || _playerController.moveX != 0)
        {
            _playerController.ChangeState(_playerController.playerIdle);
        }
    }

    public void Exit()
    {
    }
}
