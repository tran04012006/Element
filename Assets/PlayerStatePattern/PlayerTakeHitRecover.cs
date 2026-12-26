using UnityEngine;

// Bi danh nga roi dung day (Attack3 cua Water). Ket thuc bang animation event Recover.
public class PlayerTakeHitRecover : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;

    //constructor
    public PlayerTakeHitRecover(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
    }

    public void Enter()
    {
        // bi danh trung thi ngat don dang danh
        _playerController.currentAttackType = PlayerController.AttackType.NoAttack;
        _animator.SetInteger("Status", 14);
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
