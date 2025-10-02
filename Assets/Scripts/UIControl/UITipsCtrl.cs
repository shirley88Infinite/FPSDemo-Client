using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITipsCtrl : UIBaseCtrl<UITipsCtrl>
{
    public override string ViewName 
    {
        get
        {
            return "UITipsView";
        }
    }
    public override ViewLevel viewLevel 
    {
        get
        {
            return ViewLevel.Three;
        }
    }
    public override void Show(Parameter parameter = null)
    {
        UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three);
    }
}
