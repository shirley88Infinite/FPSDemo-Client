using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : BaseRole
{
    private Joystick joystick;
    // private CharacterController controller;
    // private Animator animator;
    private Vector3 velocity;

    [SerializeField]
    private float rotationSpeed = 10f; // 增加旋转速度默认值
    private bool isRotating = false;
    private float lastMouseX;
    private WeaponItem currentWeapon;
    private GameObject weaponLeft;
    private GameObject weaponRight;
    private AudioSource walkAudioSource;
    private bool isWalkingSoundPlaying = false;
    private bool isGunState = false;

    private GameObject miniMapIcon;
    

    //播放音效
    protected override void OnStart()
    {
        base.OnStart();
        
        joystick = GameObject.FindAnyObjectByType<Joystick>();
        
       
        
        animator.runtimeAnimatorController = ResourceManager.Instance.GetLoadAnimator(
            "HandgunAnimatorController"
        );
        //默认一进如游戏 玩家就是行走状态
        animatorMgr.OnPlayerWalk(true);
        health=200;
        //在玩家头顶上初始化小地图图标
       miniMapIcon = ResourceManager.Instance.LoadGameObject(
            ResourcePath.miniMapIconPath,
            "IconPlayer"
        );
        miniMapIcon.transform.SetParent(transform);
        
        

    }

    // Update is called once per frame
    void Update()
    {
        Move(GetMergedInput());
        HandleRotation();
    }
   void LateUpdate()
   {
    //小地图图标跟随玩家移动
    miniMapIcon.transform.localPosition = new Vector3(0, 30, 0);
        miniMapIcon.transform.localScale = new Vector3(-10, -10, 10);
   miniMapIcon.transform.rotation = Quaternion.Euler(90f, this.transform.eulerAngles.y, 150f); // 始终朝上
   }
    private void HandleRotation()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isRotating = true;
            lastMouseX = Input.mousePosition.x;
        }
        else if (Input.GetMouseButtonUp(1))
        {
            isRotating = false;
        }

        if (isRotating)
        {
            float deltaX = Input.mousePosition.x - lastMouseX;
            Quaternion targetRotation =
                transform.rotation
                * Quaternion.Euler(0, deltaX * rotationSpeed * Time.deltaTime, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 0.5f);
            lastMouseX = Input.mousePosition.x;
        }
    }

    private Vector2 GetMergedInput()
    {
        Vector2 keyboard = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
        if (joystick != null)
        {
            Vector2 jsdirection = joystick.Direction;
            return keyboard + jsdirection;
        }
        if (joystick == null)
        {
            Debug.Log("joystick not found");
        }
        return keyboard;
    }

    private void Move(Vector2 direction)
    {
        animator.SetFloat("Horizontal", direction.x * 4);
        animator.SetFloat("Vertical", direction.y * 6);

        Vector3 move = transform.TransformDirection(new Vector3(direction.x, 0, direction.y));

        // 重力逻辑
        if (characterController.isGrounded)
        {
            velocity.y = -1f; // 贴地缓冲
        }
        else
        {
            velocity.y -= 9.81f * Time.deltaTime;
        }

        // 加上水平移动和垂直速度（Y 轴）
        Vector3 finalMove = move * 5f + new Vector3(0, velocity.y, 0);
        characterController.Move(finalMove * Time.deltaTime);

        HandleWalkSound(GetMergedInput());
    }

    private void HandleWalkSound(Vector2 direction)
    {
        bool hasInput = direction.magnitude > 0.01f;
        bool isWalking = animator.GetBool("Walk");

        if (hasInput && isWalking)
        {
            if (!isWalkingSoundPlaying)
            {
                isWalkingSoundPlaying = true;

                // 使用 AudioManager 播放并获得 AudioSource 引用
                AudioManager.Instance.PlaySound(
                    "Walk",
                    true,
                    0.1f,
                    true,
                    (source) =>
                    {
                        walkAudioSource = source;
                    }
                );
            }
        }
        else
        {
            if (isWalkingSoundPlaying)
            {
                isWalkingSoundPlaying = false;

                if (walkAudioSource != null)
                {
                    AudioManager.Instance.StopSound(walkAudioSource);
                    GameObject.Destroy(walkAudioSource); // 回收组件
                    walkAudioSource = null;
                }
            }
        }
    }

    //拾取武器
    public void SetWeapon(WeaponItem weapon)
    {
        
        if (weaponLeft != null)
            weaponLeft.SetActive(false);
        if (weaponRight != null)
            weaponRight.SetActive(false);
        
        GameObject weaponPrefab = ResourceManager.Instance.LoadGameObject(
            ResourcePath.weaponPath,
            weapon.prefabName
        );
        if(weapon.id==1014 || weapon.id==1016)
        {
            weaponPrefab.transform.SetParent(weaponContainerLeft, false);
            weaponPrefab.transform.localPosition = Vector3.zero;
            weaponPrefab.transform.localRotation = Quaternion.Euler(0, 0, 0);
            weaponLeft = weaponPrefab;
        }
        else
        {
            weaponPrefab.transform.SetParent(weaponContainerRight, false);
            weaponPrefab.transform.localPosition = Vector3.zero;
            weaponPrefab.transform.localRotation = Quaternion.Euler(0, 0, 0);
            weaponRight = weaponPrefab;
        }
        
        
        //player切换武器动画
        animator.runtimeAnimatorController = ResourceManager.Instance.GetLoadAnimator(
            weapon.animeType
        );
        currentWeapon = weapon; 
        isGunState = true;
        animatorMgr.OnGunState(isGunState);
    }

    //射击
    public void OnFire()
    {
        //如果还没有拾取武器
        if(currentWeapon==null)
        {
            UIManager.Instance.OpenView<UITipsView>(
                "UITipsView",
                ViewLevel.Three,
                new Parameter("You need to pick up a weapon first")
            );
            return;
        }
        switch (currentWeapon.weaponType)
        {
            //1 为枪   2为rocketlauncher   3为knife    4为molotuv或者hand grenade
            case 1:
                Shoot();
                break;

            case 2:
                RocketLauncherFire();
                break;

            case 3:
                SwingKnife();
                break;

            case 4:
                Throw();
                break;
        }
    }

    private void Shoot()
    {
        if(currentWeapon.currentNum==0)
        {
            return;
        }
        currentWeapon.OnShootCurrNum(1);
        Debug.Log("子弹剩余数量:"+currentWeapon.currentNum);
        //开枪动画
        animatorMgr.OnPlayerFire(true);
        //生成子弹预制体
        Transform bulletPos = weaponContainerRight.FindDeepChildTransform("bullet");
        GameObject bullet = PoolMgr.Instance.Pop(currentWeapon.bulletName,ResourceType.Bullet);

        bullet.transform.position = bulletPos.position;
        bullet.transform.rotation = bulletPos.rotation;
        bullet.SetActive(true);

        Bullet thisbullet = bullet.GetComponent<Bullet>();
        if (thisbullet == null)
            thisbullet = bullet.AddComponent<Bullet>();

        thisbullet.InitLifeTime(currentWeapon.bulletName, 3f); //设置子弹的回收周期
        thisbullet.shooter = this;
        thisbullet.OnStartMove(
            currentWeapon.weaponType,
            currentWeapon.speed,
            currentWeapon.range,
            currentWeapon.audioClip,
            currentWeapon.atkValue,
            currentWeapon.effect2Name,
            currentWeapon.bulletName
        ); //暂时先不设置effetName
        thisbullet.onMainRole();
        //播放开枪特效 位置是在枪口  （一共有两种特效 一个是开枪特效 一个是击中特效 击中特效方法在Bullet.cs中）
        GameObject effectObj = PoolMgr.Instance.Pop(currentWeapon.effect1Name,ResourceType.Effect);
        BulletEffect bulletEffect = effectObj.GetComponent<BulletEffect>();
        if (bulletEffect == null)
        {
            bulletEffect = effectObj.AddComponent<BulletEffect>();
        }
        bulletEffect.effectName = currentWeapon.effect1Name;
        effectObj.transform.position = bulletPos.position;
        effectObj.transform.rotation = bulletPos.rotation;
        effectObj.SetActive(true);
        bulletEffect.OnStart();

        UIManager.Instance.GetView<UIFightingView>("UIFightingView", ViewLevel.One).SetBulletNum(currentWeapon);
    }

    private void RocketLauncherFire()
    {
        //开火箭炮动画
        if (currentWeapon.currentNum == 0)
        {
            return;
        }
        currentWeapon.OnShootCurrNum(1);
        animatorMgr.OnPlayerFire(true);
        Transform bulletPos = weaponContainerRight.FindDeepChildTransform("weapon_rpg_rocket");
        GameObject rpgrocket = PoolMgr.Instance.Pop(currentWeapon.bulletName, ResourceType.Bullet);
        rpgrocket.transform.position = bulletPos.position;
        rpgrocket.transform.rotation = bulletPos.rotation;
        rpgrocket.SetActive(true);
        Bullet bullet = rpgrocket.GetComponent<Bullet>();
        if (bullet == null)
        {
            bullet = rpgrocket.AddComponent<Bullet>();
        }
        bullet.InitLifeTime("Rocket", 3f);
        bullet.OnStartMove(
            currentWeapon.weaponType,
            currentWeapon.speed,
            currentWeapon.range,
            currentWeapon.audioClip,
            currentWeapon.atkValue,
            currentWeapon.effect2Name,
            currentWeapon.bulletName
        );
        bullet.onMainRole();
        UIManager
            .Instance.GetView<UIFightingView>("UIFightingView", ViewLevel.One)
            .SetBulletNum(currentWeapon);

        
    }

    private void Throw()
    {
        if (currentWeapon.currentNum == 0)
        {
            return;
        }
        currentWeapon.OnShootCurrNum(1);
        animatorMgr.OnThrow();
        StartCoroutine(OnWaitThrow());
        
        //可能是molotuv或者grenade
        if(currentWeapon.id==1014 || currentWeapon.id==1016)
    {
         Bullet bullet = weaponLeft.GetComponent<Bullet>();
        if(bullet == null)
        {
            bullet = weaponLeft.AddComponent<Bullet>();
        }
        bullet.InitLifeTime(currentWeapon.bulletName, 3f);
        bullet.OnStartMove(
            currentWeapon.weaponType,
            currentWeapon.speed,
            currentWeapon.range,
            currentWeapon.audioClip,
            currentWeapon.atkValue,
            currentWeapon.effect2Name,
            currentWeapon.bulletName
        );
        Debug.Log("currentweapon.audioClip:"+currentWeapon.audioClip);
        bullet.onMainRole();
            UIManager
                .Instance.GetView<UIFightingView>("UIFightingView", ViewLevel.One)
                .SetBulletNum(currentWeapon);
    }
    }
    private IEnumerator OnWaitThrow()
    {
        yield return new WaitForSeconds(0.5f);
    }
    
    private void SwingKnife()
    {
        animatorMgr.OnSwingKnife();
        UIManager
            .Instance.GetView<UIFightingView>("UIFightingView", ViewLevel.One)
            .SetBulletNum(currentWeapon);
    }


protected override void Die()
{
    EventCenter.Instance.TriggerEvent<object> (EventName.PlayerDie,null);
    lastHitShooter.roleData.AddKillNum();
}

}
