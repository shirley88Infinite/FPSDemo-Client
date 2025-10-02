using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class WeaponItem:MonoBehaviour

{
    public int id;                     // 武器ID
    public string weaponName;         // 武器名称
    public string prefabName;         // 预制体名称
    public string iconName;           // UI图标名称
    public int speed;               // 子弹/武器飞行速度
    public int weaponType;            // 武器类型（1枪类，2火箭，3近战，4投掷）
    public int range;               // 攻击距离/飞行距离
    public string bulletName;         // 子弹Prefab名称
    public int bulletNum;             // 弹夹子弹数
    public int atkValue;              // 攻击力
    public string animeType;          // 动画控制器名称
    public int currentNum;            // 当前子弹数
    public string audioClip;          // 音效名称
    public string effect1Name;         // 开枪名称
    public string effect2Name;         // 击中特效
    
    public void SetCurrNum(int num)
    {
        currentNum=num;
    }
//弹夹
    public void OnShootCurrNum(int num)
    {
        currentNum-=num;
        if(currentNum<=0)
        {
            currentNum=0;
            UIManager.Instance.OpenView<UITipsView>(
                "UITipsView",
                ViewLevel.Three,
                new Parameter("You run out of bullets. Please change weapon.")
            );
        }
    }
    //加弹
    public void OnLoadCurrNum(int num)
    {
        currentNum+=num;
        if(currentNum>bulletNum)
        {
            currentNum=bulletNum;
        }
    }
}
