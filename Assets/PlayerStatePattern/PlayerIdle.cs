using UnityEngine;

public class PlayerIdle : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;
    private float idleTimer; // dung yen bao lau roi -> du thi thien (Meditate)

    //constructor
    public PlayerIdle(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
    }
    public void Enter()
    {
        _animator.SetInteger("Status", 0);
        idleTimer = 0f;
    }

    public void Update()
    {
        if (_playerController.TryGroundAction())
            return;

        if (_playerController.moveX != 0)
        {
            _playerController.ChangeState(_playerController.playerRun);
            return;
        }

        if (_playerController.isJumping == true && _playerController.isGround == true)
        {
            _playerController.ChangeState(_playerController.playerJump);
            return;
        }

        if (_playerController.currentAttackType != PlayerController.AttackType.NoAttack)
        {
            _playerController.ChangeState(_playerController.playerAttack);
            return;
        }

        idleTimer += Time.deltaTime;
        if (_playerController.isGround && idleTimer >= _playerController.meditateDelay)
        {
            _playerController.ChangeState(_playerController.playerMeditate);
        }
    /*
        if (_playerController.isTakingHit == true)
        {
            _playerController.ChangeState(_playerController.playerTakeHit);
        }
        */
    }


    public void Exit()
    {

    }
}
