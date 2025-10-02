using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorMgr 
{
    private Animator animator;
    

    public AnimatorMgr(Animator _animator)
    {
        animator=_animator;
    }
//玩家奔跑
public void OnPlayerRun(bool _isRun)
{
animator.SetBool("Run",_isRun);
animator.SetBool("Walk",false);
animator.SetBool("Crouch",false);


}
//玩家射击
    public void OnPlayerFire(bool _isFire)
    {
        animator.SetTrigger("Fire"); 
    }
//玩家蹲下
    public void OnPlayerCrouch(bool _isCrouch)
    {
animator.SetBool("Crouch",_isCrouch);
animator.SetBool("Run",false);
animator.SetBool("Walk",false);

    }
    //玩家行走
    public void OnPlayerWalk(bool _isWalk)
    {
        animator.SetBool("Walk",_isWalk);
        animator.SetBool("Run",false);
        animator.SetBool("Crouch",false);
        
    }

    public void OnGunState(bool _withGun)
    {
        animator.SetBool("GunState",_withGun);
    }

    public void OnThrow()
    {
        animator.Play("handgun_throw_grenade");
    }
    public void OnSwingKnife()
    {
        if(animator.GetBool("Crouch"))
        {
        animator.Play("handgun_crouch_shoot");}
        else
        {
            animator.Play("handgun_combat_shoot");
        }
    
        
    }
    public void OnHurt()
    {
        animator.Play("handgun_take_damage");
    }
    public void OnDie()
    {
        animator.Play("Death");
        
    }
}
