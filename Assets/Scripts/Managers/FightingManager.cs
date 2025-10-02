using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FightingManager : MonoBehaviour
{
    private static FightingManager instance;
    public static FightingManager Instance => instance;

    private Transform weaponSpawn;
    private List<WeaponItem> spawnedWeapons = new List<WeaponItem>();

    internal Player player;

    // 当前区域武器
    private List<WeaponItem> areaWeapons = new List<WeaponItem>();

    //传递给Ui展示当前区域武器
    public Action<List<WeaponItem>> OnNewChange;
    public event Action OnPickUpWeaponEvent;
//装载场景上的enemy ai
    private List<EnemyAI> enemySpawned = new List<EnemyAI>();
    public List<RoleInfo> roleListGain = new List<RoleInfo>();

    //场景上的敌人数量 
    public int enemyTotalNum;
    public int enemyRemainNum;
    
    
    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // First find the player
        player = GameObject.FindAnyObjectByType<Player>();
        if (player == null) {
            Debug.LogError("❌ Player not found in scene!");
            return;
        }
        roleListGain = DataManager.Instance.roleList;
        // Then initialize weapons and roles
        InitWeaponPoints();
        InitRole();
        enemyTotalNum=enemySpawned.Count;
        enemyRemainNum=enemyTotalNum;
       
        EventCenter.Instance.AddListener<object>("EnemyDie", OnEnemyDieEvent);
    }

    public List<WeaponItem> GetAreaWeapons()
    {
        return areaWeapons; // 防止外部修改原始列表
    }

    private void InitWeaponPoints()
    {
        GameObject wpObj = GameObject.Find("WeaponSpawn");
        if (wpObj == null)
        {
            Debug.LogError("❌ 找不到 WeaponSpawn 物体，请检查命名是否一致！");
            return;
        }
        weaponSpawn = wpObj.transform;

        List<WeaponItem> weaponListGain = DataManager.Instance.weaponList;
        
        for (int i = 0; i < weaponSpawn.childCount; i++)
        {
            // 随机选择一个武器
            int randomIndex = UnityEngine.Random.Range(0, weaponListGain.Count);
            
            GameObject weaponPrefab = ResourceManager.Instance.LoadGameObject(
                ResourcePath.weaponPath,
                weaponListGain[randomIndex].prefabName
            );
            weaponPrefab.transform.position = weaponSpawn.GetChild(i).position;
            //添加刚体组件
            Rigidbody rb = weaponPrefab.AddComponent<Rigidbody>();
            rb.useGravity = true;
            rb.mass = 1f;

            // 添加WeaponItem脚本并设置属性
            WeaponItem weaponItem = weaponPrefab.AddComponent<WeaponItem>();
            WeaponItem sourceItem = weaponListGain[randomIndex];

            // 复制武器属性
            weaponItem.id = sourceItem.id;
            weaponItem.weaponName = sourceItem.weaponName;
            weaponItem.prefabName = sourceItem.prefabName;
            weaponItem.iconName = sourceItem.iconName;
            weaponItem.speed = sourceItem.speed;
            weaponItem.weaponType = sourceItem.weaponType;
            weaponItem.range = sourceItem.range;
            weaponItem.bulletName = sourceItem.bulletName;
            weaponItem.bulletNum = sourceItem.bulletNum;
            weaponItem.atkValue = sourceItem.atkValue;
            weaponItem.animeType = sourceItem.animeType;
            weaponItem.currentNum = sourceItem.bulletNum;
            weaponItem.audioClip = sourceItem.audioClip; // 设置当前子弹数为最大子弹数
            weaponItem.effect1Name = sourceItem.effect1Name;
            weaponItem.effect2Name = sourceItem.effect2Name;

            // 添加到已生成武器列表
            spawnedWeapons.Add(weaponItem);
        }
    }

    //生成角色
    public void InitRole()
    {
        
        
        //以玩家位置为中心随机生成10个enemyAI
        Vector3 center=player.transform.position;
        float radius=70f;
        for(int i=0;i<10;i++)
        {  
            int randomroleID=UnityEngine.Random.Range(0,roleListGain.Count);
            float angle=UnityEngine.Random.Range(0,360);
            float x=center.x+radius*Mathf.Cos(angle);
            float z=center.z+radius*Mathf.Sin(angle);
            Vector3 spawnPosition=new Vector3(x,0,z);
            GameObject rolePrefab = ResourceManager.Instance.LoadGameObject(
                ResourcePath.rolePath,
                roleListGain[randomroleID].prefabName
            );
            rolePrefab.transform.position=spawnPosition;
            rolePrefab.transform.rotation=Quaternion.identity;
            rolePrefab.transform.localScale=Vector3.one;
            EnemyAI enemyAI=rolePrefab.GetComponent<EnemyAI>();
            if(enemyAI==null)
            {
               enemyAI=rolePrefab.AddComponent<EnemyAI>();
            }
           
            //把参数传入到enemyai中
            enemyAI.roleID=roleListGain[randomroleID].id;
            enemyAI.roleName=roleListGain[randomroleID].roleName;
            enemyAI.weaponID=roleListGain[randomroleID].weaponID;
            enemySpawned.Add(enemyAI);
        }
    }

    // Update is called once per frame
    void Update()
    {
        OnEnterWeaponArea();
    }

    private void OnEnterWeaponArea()
    {
        // 获取玩家位置（忽略Y轴高度）
        Vector3 playerPos = new Vector3(
            player.transform.position.x,
            0,
            player.transform.position.z
        );
        bool isChange = false;
        for (int i = 0; i < spawnedWeapons.Count; i++)
        {
            if (spawnedWeapons[i] != null)
            {
                // 获取武器位置（忽略Y轴高度）
                Vector3 weaponPos = new Vector3(
                    spawnedWeapons[i].transform.position.x,
                    0,
                    spawnedWeapons[i].transform.position.z
                );

                // 计算武器和玩家之间的距离
                float distance = Vector3.Distance(playerPos, weaponPos);

                // 如果距离小于2，则将武器添加到区域武器列表中
                if (distance < 2f)
                {
                    if (areaWeapons.Contains(spawnedWeapons[i]) == false)
                    {
                        areaWeapons.Add(spawnedWeapons[i]);
                        isChange = true;
                    }
                }
            }
        }
        //上一步添加完了新武器之后，检查和删除掉超出范围的武器
        for (int i = areaWeapons.Count - 1; i >= 0; i--)
        {
            // 获取武器位置（忽略Y轴高度）
            Transform weaponTransform = areaWeapons[i].transform;

            // 计算武器和玩家之间的距离
            float distance = Vector3.Distance(playerPos, weaponTransform.position);

            if (distance > 2f)
            {
                areaWeapons.RemoveAt(i);
                isChange = true;
            }
        }

        if (isChange)
        {
            var view = UIManager.Instance.GetView<UIWeaponView>("UIWeaponView", ViewLevel.Two);
            if (view == null)
            {
                UIManager.Instance.OpenView<UIWeaponView>("UIWeaponView", ViewLevel.Two);
                Debug.Log("✅ 已打开 UIWeaponView");
            }
            view.OnNewChange(areaWeapons);
        }
    }

    public void OnPickUpWeapon(WeaponItem weapon)
    {
        // 从已生成武器列表中移除
        spawnedWeapons.Remove(weapon);
        weapon.gameObject.SetActive(false);
        // 添加到玩家手里
        player.SetWeapon(weapon);
        // Define and invoke the event for weapon pickup
        UIFightingView view = UIManager.Instance.GetView<UIFightingView>("UIFightingView", ViewLevel.One);
        if (view == null)
        {
            Debug.LogError("Failed to cast UIBaseView to UIFightingView");
            return;
        }
        view.bottom.gameObject.SetActive(true);
        view.SetBulletNum(weapon);
        view.SetWeaponIcon(weapon);
    }

    private void OnRemoveEnemy(EnemyAI enemy)
    {
        if(enemySpawned.Contains(enemy))
        //从列表中移除
        enemySpawned.Remove(enemy);
        enemyRemainNum--;
        UIFightingView view = UIManager.Instance.GetView<UIFightingView>(
            "UIFightingView",
            ViewLevel.One
        );
        view.UpdateEnemyNums(enemyRemainNum,enemyTotalNum);
       //胜利条件
        // if(enemyRemainNum==0)
        // {
        //     EventCenter.Instance.TriggerEvent<object>(EventName.PlayerWin,null);
        // }
    }

    private void OnEnemyDieEvent(object param)
    {
        OnRemoveEnemy(param as EnemyAI);
    }
}
