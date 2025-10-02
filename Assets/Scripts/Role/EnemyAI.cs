using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : BaseRole
{
    public int roleID; //角色id
    public string roleName; //角色名称
    public int weaponID; //武器id
   

    public WeaponItem currentWeapon;
    private WeaponItem weaponInfo; // 缓存武器信息
    private float lastFireTime;
    private float fireInterval = 10f;

    private Vector3 patrolTargetPosition;
    private Vector3 patrolStartPosition;
    private bool isPatrollingToTarget = false;

    private Vector3 lastPosition;
    private Vector3 currentVelocity;
    private float gravity = 9.81f;

    private GameObject miniMapIcon;
    protected override void OnStart()
    {
        base.OnStart();
        characterController.radius=0.3f;
        characterController.height=2.7f;
        characterController.center=new Vector3(0,1.35f,0);
        lastPosition = transform.position;
        //初始化武器

        weaponInfo = DataManager.Instance.GetWeaponById(weaponID);
        string weaponPrefabName = weaponInfo.prefabName;
        RoleInfo roleInfo = FightingManager.Instance.roleListGain.Find(r => r.id == roleID);
        if (roleInfo != null)
        {
            health = roleInfo.health;
            Debug.Log("初始血量为:" + health);

           
        }
         SetWeapon(weaponPrefabName);
        SetAnimator();

        //在玩家头顶上初始化小地图图标
        miniMapIcon = ResourceManager.Instance.LoadGameObject(
            ResourcePath.miniMapIconPath,
            "IconEnemy"
        );
        miniMapIcon.transform.SetParent(transform);
        
    }

    void Update()
    {
        Patrol();
        UpdateMovementAnimation();
    }
    void LateUpdate()
    {
        miniMapIcon.transform.localPosition = new Vector3(0, 30, 0);
        miniMapIcon.transform.localScale = new Vector3(-10, -10, 10);
        miniMapIcon.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // 始终朝上
    }

    private void SetWeapon(string prefabName)
    {
        GameObject weaponObj = Instantiate(
            ResourceManager.Instance.LoadGameObject(ResourcePath.weaponPath, prefabName)
        );

        currentWeapon = weaponObj.AddComponent<WeaponItem>();
        currentWeapon = weaponInfo; //把包含武器信息装载进来

        if (currentWeapon.weaponType == 4) //如果武器种类为火箭炮
        {
            weaponObj.transform.SetParent(weaponContainerLeft);
        }
        else //如果是枪和火箭炮
        {
            weaponObj.transform.SetParent(weaponContainerRight);
        }

        weaponObj.transform.localPosition = Vector3.zero;
        weaponObj.transform.localRotation = Quaternion.identity;
    }

    private void SetAnimator()
    {
        animator.runtimeAnimatorController = ResourceManager.Instance.GetLoadAnimator(
            currentWeapon.animeType
        );
        animatorMgr.OnGunState(true);
        animatorMgr.OnPlayerWalk(true);
    }

    //自动巡逻
    private void Patrol()
    {

         if (characterController.isGrounded)
        {
            currentVelocity.y = -1f;
        }
        else
        {
            currentVelocity.y -= gravity * Time.deltaTime;
        }
        // 定义视角范围和距离参数
        float viewAngle = 60f; // 视角范围为前方60度
        float pursuitDis = 30f; // 追击距离
        float atkDis = 10f; // 攻击距离
        float moveSpeed = 5f; // 移动速度

        Transform targetTransform = null; // 当前目标
        GameObject targetRole = null;
        float distanceToTarget = 0f;

        // 检测周围pursuitDis米内是否有敌人或玩家
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, pursuitDis);
        foreach (var hitCollider in hitColliders)
        {
            // 计算目标是否在视角范围内
            Vector3 directionToTarget = (
                hitCollider.transform.position - transform.position
            ).normalized;
            float angleToTarget = Vector3.Angle(transform.forward, directionToTarget);

            if (angleToTarget <= viewAngle / 2) // 在视角范围内
            {
                // 检测是否是玩家
                Player player = hitCollider.GetComponent<Player>();
                if (player != null)
                {
                    // 发现玩家，设为目标
                    targetTransform = player.transform;
                    targetRole = player.gameObject;
                    distanceToTarget = Vector3.Distance(
                        transform.position,
                        targetTransform.position
                    );
                   
                    break; // 优先处理玩家
                }

                // 检测是否是其他敌人AI
                EnemyAI enemy = hitCollider.GetComponent<EnemyAI>();
                if (enemy != null && enemy != this && targetTransform == null) // 只有在没有玩家目标时才考虑敌人AI
                {
                    // 发现其他敌人AI，设为目标
                    targetTransform = enemy.transform;
                    targetRole = enemy.gameObject;
                    distanceToTarget = Vector3.Distance(
                        transform.position,
                        targetTransform.position
                    );
                   
                }
            }
        }

        // 如果有目标，进行追踪或攻击
        if (targetTransform != null)
        {
            // 更新与目标的距离
            distanceToTarget = Vector3.Distance(transform.position, targetTransform.position);

            // 始终朝向目标
            Vector3 direction = (targetTransform.position - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(
                    new Vector3(direction.x, 0, direction.z)
                );
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    lookRotation,
                    Time.deltaTime * 5f
                );
            }

            if (distanceToTarget > atkDis) // 目标在攻击距离外，追击
            {
                // 播放奔跑动画
                animatorMgr.OnPlayerRun(true);

                // 向目标移动
                Vector3 moveDirection = direction * moveSpeed * Time.deltaTime;
                characterController.Move(moveDirection);
            }
            else // 目标在攻击距离内，停下来攻击
            {
                
                
                // 停止移动，播放站立动画
                animatorMgr.OnPlayerWalk(true);

                // 发动攻击
                // 每隔十秒fire一次
                if (Time.time - lastFireTime >= fireInterval)
                {
                    Fire(targetRole);
                    lastFireTime = Time.time;
                }
            }
        }
        else
        {
            // 没有目标，继续正常巡逻
            animatorMgr.OnPlayerWalk(true);
            // 随机巡逻逻辑
            // 如果没有目标点，生成一个随机目标点
            if (patrolTargetPosition == Vector3.zero)
            {
                // 随机生成一个距离当前位置25米的点
                float randomAngle = Random.Range(0f, 360f);
                float patrolDistance = 25f;
                float x =
                    transform.position.x + patrolDistance * Mathf.Cos(randomAngle * Mathf.Deg2Rad);
                float z =
                    transform.position.z + patrolDistance * Mathf.Sin(randomAngle * Mathf.Deg2Rad);
                patrolTargetPosition = new Vector3(x, transform.position.y, z);
                patrolStartPosition = transform.position; // 记录起始位置
                isPatrollingToTarget = true; // 先朝目标点移动
            }

            // 确定当前巡逻目标点
            Vector3 currentTarget = isPatrollingToTarget
                ? patrolTargetPosition
                : patrolStartPosition;

            // 计算到目标点的方向和距离
            Vector3 directionToTarget = (currentTarget - transform.position).normalized;
            float distanceToPatrolPoint = Vector3.Distance(transform.position, currentTarget);

            // 如果到达目标点附近，切换目标
            if (distanceToPatrolPoint < 1.5f)
            {
                isPatrollingToTarget = !isPatrollingToTarget; // 切换目标点
            }

            // 朝向目标点
            Quaternion targetRotation = Quaternion.LookRotation(
                new Vector3(directionToTarget.x, 0, directionToTarget.z)
            );
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 3f
            );

            // 向目标点移动
            Vector3 moveDirection = directionToTarget * 2f * Time.deltaTime; // 使用较慢的速度巡逻
            characterController.Move(moveDirection);
            // 这里可以添加随机巡逻逻辑
        }
    }

    private void Fire(GameObject targetRole)
    {
        if (currentWeapon.currentNum == 0)
        {
            return;
        }
        //每次消耗一枚子弹
        currentWeapon.OnShootCurrNum(1);
        Debug.Log("子弹剩余数量:" + currentWeapon.currentNum);
        //开枪动画
        animatorMgr.OnPlayerFire(true);
        //生成子弹预制体
        Transform bulletPos = weaponContainerRight.FindDeepChildTransform("bullet");
        GameObject bullet = PoolMgr.Instance.Pop(currentWeapon.bulletName, ResourceType.Bullet);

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
        GameObject effectObj = PoolMgr.Instance.Pop(currentWeapon.effect1Name, ResourceType.Effect);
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
    }

    private void UpdateMovementAnimation()
    {
        // 计算当前速度
        currentVelocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        // 将世界空间速度转换到局部空间
        Vector3 localVelocity = transform.InverseTransformDirection(currentVelocity);

        // 计算前后移动值(vertical)和左右移动值(horizontal)
        float vertical = localVelocity.z;
        float horizontal = localVelocity.x;

        // 标准化值到[-1, 1]范围
        float moveSpeed = 5f; // 使用与Patrol中相同的移动速度作为参考
        vertical = Mathf.Clamp(vertical / moveSpeed, -1f, 1f);
        horizontal = Mathf.Clamp(horizontal / moveSpeed, -1f, 1f);

        // 设置动画参数
        animator.SetFloat("Vertical", vertical);
        animator.SetFloat("Horizontal", horizontal);
    }

    protected override void Die()
    {
        base.Die();
        
         EventCenter.Instance.TriggerEvent<GameObject>(EventName.EnemyDie, this.gameObject);
         lastHitShooter.roleData.AddKillNum();
    }
}
