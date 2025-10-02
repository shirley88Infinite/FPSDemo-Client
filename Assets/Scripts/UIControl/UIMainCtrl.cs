using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIMainCtrl : UIBaseCtrl<UIMainCtrl>
{
    public override string ViewName
    {
        get
        {
            return "UIMainView";
        }
    }
    public override ViewLevel viewLevel 
    {
        get
        {
            return ViewLevel.One;
        }
    }
    
    // 实现抽象方法，但什么都不做，因为UIMainView已经在场景切换时被打开
    public override void Show(Parameter parameter = null)
    {
        // 空实现，因为UIMainView已经在场景切换时被打开
        Debug.Log("UIMainCtrl.Show: UIMainView is already opened during scene transition");
    }
}
