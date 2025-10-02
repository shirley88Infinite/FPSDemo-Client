using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class UIBaseCtrl <T> where T:new()
{
    private static T instance;
    public static T Instance
  
    {
        get 
        {
            if(instance==null)
            {
                instance=new T();
            }
            return instance;
        }
    }
    //UI界面预制物的名字
    public abstract string ViewName
    {
        get;
    }
    
    public abstract ViewLevel viewLevel
    {
        get;
    }

    public abstract void Show(Parameter parameter=null);
    // Start is called before the first frame update
    
}
