using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UILoadingCtrl : UIBaseCtrl<UILoadingView>
{
    public override string ViewName
    {
        get { return "UILoadingView"; }
    }
    public override ViewLevel viewLevel
    {
        get { return ViewLevel.Two; }
    }

    public override void Show(Parameter parameter)
    {
        UIManager.Instance.OpenView<UILoadingView>(ViewName, viewLevel,parameter);
    }
}
