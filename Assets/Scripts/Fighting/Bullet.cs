using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private string bulletKey;
    private float speed;
    private float range;
    private int weaponType;
    //private AudioClip audioClip;
    private int attakValue;
    private string eff2Name;
    private string clipName;
    private Vector3 startPos;
    private bool isMove = false;

    public BaseRole shooter;
    

    //设置子弹的回收周期
    /// <param name="key">子弹的名称</param>
    /// <param name="lifeTime">子弹过几秒被回收</param>

    public void InitLifeTime(string key, float lifeTime)
    {
        bulletKey = key;
      
    }

    void Update()
    {
        if (isMove)
        {
            OnMove();
        }

        
    }

    //子弹飞行方法
    private void OnMove()
    {
        //如果是枪的子弹 从screen中心射出
       
        
           transform.Translate(ray.direction * Time.deltaTime * speed, Space.World); 
        transform.rotation = Quaternion.LookRotation(ray.direction);
        
        float dis = Vector3.Distance(startPos, transform.position);
        if (dis > range)
        {
            isMove = false;
        }
        
        //进行射线检测
        RaycastHit hit;
        //忽略层级
        //unity的设置中 玩家和enemyai都是player layer
        int ignorePlayerLayer = 1 << LayerMask.NameToLayer("Player");
        int mask = ~ignorePlayerLayer; // 取反，表示"除了玩家以外的所有层"
        if (Physics.Raycast(ray, out hit, range, mask)) // range 是子弹最大射程
        {
            // 1. 命中了什么物体
            GameObject hitObject = hit.collider.gameObject;
           
            Debug.Log("命中物体: " + hitObject.name);

            // 2. 命中的世界坐标位置
            Vector3 hitPoint = hit.point;

            // 3. 播放命中特效
           
            GameObject hitEffect = PoolMgr.Instance.Pop(eff2Name,ResourceType.Effect);
            hitEffect.transform.position = hitPoint;
            hitEffect.transform.rotation = Quaternion.LookRotation(hit.normal); // 让特效朝向命中表面
            hitEffect.SetActive(true);
            isMove = false;
            
//延迟一秒回收特效
            StartCoroutine(DelayRecycleEffect(hitEffect, eff2Name, 2.0f));
            // ✅ 回收子弹本体 在达到hitpoint的时候
            PoolMgr.Instance.Push(bulletKey, this.gameObject);
            
            // 检测击中的GameObject是否挂载了Player或EnemyAI脚本

            BaseRole hitPerson = hitObject.GetComponent<BaseRole>();
            if (hitPerson != null)
            {
                Debug.Log($"Hit: {hitPerson.name} with damage: {attakValue}");
                hitPerson.TakeDamage(attakValue);
                shooter.roleData.AddDamageValue(attakValue);
                hitPerson.lastHitShooter = shooter;
            }
         
        }
    }

    private IEnumerator DelayRecycleEffect(GameObject effectObj, string key, float delay)
    {
        yield return new WaitForSeconds(delay);
        PoolMgr.Instance.Push(key, effectObj);
    }

    public void OnStartMove(int _weaponType, float _speed, float _range, string _clipName, 
        int _attakValue, string _eff2Name, string _BulletName)
    {
        weaponType = _weaponType;
        speed = _speed;
        range = _range;
        attakValue = _attakValue;
        eff2Name = _eff2Name;
        clipName = _clipName;
        startPos = transform.position;
        //播放音效
        Debug.Log("_clipName:" + _clipName);
        if(weaponType==4)
        {
            //如果是molotuv 延迟一秒播放音效
           AudioManager.Instance.PlaySound(_clipName, false, 0.1f, true, null);
        }
        else 
        {
            //如果是其他武器 立即播放
            AudioManager.Instance.PlaySound(_clipName, false, 0.1f, true, null);
        }
    }

    

    private Vector2 center;
    private float accuracy = 10;
    private Ray ray;

    /// <summary>
    /// 主角子弹的移动方式（起点跟AI不一样）
    /// </summary>
    public void onMainRole()
    {
        // 构造一个带偏移的屏幕坐标点，代表准星的偏移位置
        float offset = Random.Range(-1f, 1f) * accuracy; //随机偏移
        center = new Vector2(Screen.width / 2 + offset, Screen.height / 2 + offset);
        //把上面的屏幕坐标转换为世界空间中的一条射线 Ray
        ray = Camera.main.ScreenPointToRay(center);
        
       
            //射线的原点
            transform.position = ray.origin; //初始位置是在武器上初始点
            transform.rotation = Quaternion.LookRotation(ray.direction);
            isMove = true;
        }
    

    /// <summary>
    /// AI敌人子弹的移动方式
    /// </summary>
    public void onEnemy() { }
}
