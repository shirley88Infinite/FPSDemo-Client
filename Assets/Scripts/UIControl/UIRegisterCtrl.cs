using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIRegisterCtrl : UIBaseCtrl<UIRegisterView>
{
   public override ViewLevel viewLevel
   {
    get
    {
        return ViewLevel.One;
    }
   }
   public override string ViewName
   {
    get
    {
        return "UIRegisterView";
    }
   }
   public override void Show(Parameter parameter=null)
   {
    UIManager.Instance.OpenView<UIRegisterView>("UIRegisterView", ViewLevel.One);
   }
}
