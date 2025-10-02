using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseRole : MonoBehaviour
{
    protected CharacterController characterController;
    protected Collider collider;
    protected Animator animator;
    protected AudioSource audioSource;
    internal Transform weaponContainerRight;//右手的武器container
    internal Transform weaponContainerLeft;//左手的武器container
    internal AnimatorMgr animatorMgr;
    internal RoleData roleData;
    protected int health;

    public BaseRole lastHitShooter;

    // Start is called before the first frame update
    void Awake()
    {
        OnAwake();
    }
    
    protected virtual void OnAwake()
    {
        roleData = new RoleData();
        roleData.killNum = 0;
        roleData.assistNum = 0;
        roleData.damageNum = 0;
    }
    
    
    void Start()
    {
        
        OnStart();
    }

    protected virtual void OnStart()
    {
        //添加character controller组件
        characterController = this.GetComponent<CharacterController>();
        if (characterController == null)
        {
            characterController = this.gameObject.AddComponent<CharacterController>();
        }
        //添加collider组件
        collider = this.GetComponent<Collider>();
        if (collider == null)
        {
            collider = this.gameObject.AddComponent<BoxCollider>();
        }
        //添加animator组件
        animator = this.GetComponent<Animator>();
        if (animator == null)
        {
            animator = this.gameObject.AddComponent<Animator>();
        }
        //添加audio source组件
        audioSource = this.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = this.gameObject.AddComponent<AudioSource>();
        }
        animatorMgr = new AnimatorMgr(animator);
        FindWeaponContainer();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

//寻找武器容器的方法
    protected void FindWeaponContainer()
    {
        weaponContainerRight = transform.Find(
            "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/WeaponContainer"
        );
        weaponContainerLeft = transform.Find(
            "Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/WeaponContainer"
        );
        Debug.Log("weaponContainer found: " + weaponContainerRight.name);
    }

    public void Attack()
    {
        
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("当前血量为:"+health);
        animatorMgr.OnHurt();
        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        animatorMgr.OnDie();
        
    }

}   
