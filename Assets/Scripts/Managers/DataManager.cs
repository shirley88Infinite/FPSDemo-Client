using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DataManager 
{
   

    private static DataManager instance=new DataManager();
    public static DataManager Instance => instance;

    private DataManager() { }
 
    public List<WeaponItem> weaponList = new List<WeaponItem>();
    public List<RoleInfo> roleList = new List<RoleInfo>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitOnStart()
    {
        
        instance.Init();
        Debug.Log($"✅ 武器数据加载完成，共 {instance.weaponList.Count} 个");
    }


    public void Init()
    {
        weaponList = JsonMgr.Instance.LoadData<List<WeaponItem>>("WeaponData");
        roleList = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleData");
    }

    public WeaponItem GetWeaponById(int id)
    {
        return weaponList.Find(w => w.id == id);
    }

    public string GetWeaponPrefabNameById(int id)
    {
        WeaponItem weapon = GetWeaponById(id);
        return weapon != null ? weapon.prefabName : null;
}

    
}
