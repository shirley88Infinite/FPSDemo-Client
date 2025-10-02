using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UILoginCtrl : UIBaseCtrl<UILoginCtrl>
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
        return "UILoginView";
    }
   }
   public override void Show(Parameter parameter=null)
   {
    UIManager.Instance.OpenView<UILoginView>("UILoginView", ViewLevel.One);
   }

   

}
