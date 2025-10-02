using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ResourceType
{
    Bullet,
    Effect,
    Weapon,
    Role,
    UI,
}


public class PoolMgr 

{
    private static PoolMgr instance;
    public static PoolMgr Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new PoolMgr();
            }
            return instance;
        }
    }
    
    private Dictionary<string, Stack<GameObject>> poolDic=new Dictionary<string, Stack<GameObject>>();// Start is called before the first frame update
   
   //存入对象池
public void Push(string key, GameObject obj)
    {
        obj.SetActive(false);

        if (!poolDic.ContainsKey(key))
        {
            poolDic[key] = new Stack<GameObject>();
        }

        poolDic[key].Push(obj);
    }




   //从对象池中取出来 弹出
   //key统一设置为prefab的名称

 public GameObject Pop(string key,ResourceType resourceType)
    {
        GameObject obj = null;

        if (poolDic.ContainsKey(key) && poolDic[key].Count > 0)
        {
            obj = poolDic[key].Pop();
        }
        else
        {
            
        
            poolDic[key] = new Stack<GameObject>();
        

        // 加载并返回新的对象
        if(resourceType==ResourceType.Bullet)
        obj = ResourceManager.Instance.LoadGameObject(ResourcePath.bulletPath, key);
        else if(resourceType==ResourceType.Effect)
        obj = ResourceManager.Instance.LoadGameObject(ResourcePath.effPath, key);
        
        
    }
        
        
        obj.SetActive(true);
        return obj;
    }


   //清空对象池
   public void OnPoolClear()
   {
    poolDic.Clear();
   }
}
