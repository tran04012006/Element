using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : IPlayerStatePattern
{
    private PlayerController _playerController;
    private Animator _animator;
    
    //constructor
    public PlayerAttack(PlayerController _playerController)
    {
        this._playerController = _playerController;
        _animator = _playerController._animator;
    }
    public void Enter()
    {
        if (_playerController.currentAttackType == PlayerController.AttackType.Attack1)
        {
            _animator.SetInteger("Status", 3);
            _playerController.CurrentAttackDamage = _playerController.attack1Damage;
            _playerController.CurrentAttackKnockback = _playerController.attack1Knockback;
        }
        if (_playerController.currentAttackType == PlayerController.AttackType.Attack2)
        {
            _animator.SetInteger("Status", 4);
            _playerController.CurrentAttackDamage = _playerController.attack2Damage;
            _playerController.CurrentAttackKnockback = _playerController.attack2Knockback;
        }
        if (_playerController.currentAttackType == PlayerController.AttackType.Attack3)
        {
            _animator.SetInteger("Status", 5);
            _playerController.CurrentAttackDamage = _playerController.attack3Damage;
            _playerController.CurrentAttackKnockback = _playerController.attack3Knockback;
        }

        if (_playerController.currentAttackType == PlayerController.AttackType.AirAttack)
        {
            _animator.SetInteger("Status", 6);
            _playerController.CurrentAttackDamage = _playerController.airAttackDamage;
            _playerController.CurrentAttackKnockback = _playerController.airAttackKnockback;
        }

        if (_playerController.currentAttackType == PlayerController.AttackType.SpecialAttack)
        {
            _animator.SetInteger("Status", 10);
            _playerController.CurrentAttackDamage = _playerController.specialAttackDamage;
            _playerController.CurrentAttackKnockback = _playerController.specialAttackKnockback;
        }
    }

    public void Update()
    {
        
    }


    public void Exit()
    {
        
    }
}