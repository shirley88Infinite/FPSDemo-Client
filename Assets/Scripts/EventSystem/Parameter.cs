using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Parameter
//传递参数
{
    public object Obj;
    public string Msg;
    public int ID;
    public Action action;

    public Action<bool> ActionDefCan;  // 用于带确认和取消按钮的提示框
    public Action ActionDefine;        // 用于只有确认按钮的提示框
    public SceneType sceneType;
    public AsyncOperation async;
    public Parameter() {}


    public Parameter(object obj)
    {
        this.Obj=obj;
    }
    public Parameter(string msg)
    {
        this.Msg=msg;
    }
    public Parameter(int id)
    {
        this.ID=id;
    }
    public Parameter(Action action)
    {
        this.action=action;
    }

     public Parameter(string msg, Action define)
    {
        this.Msg = msg;
        this.ActionDefine = define;
    }

    public Parameter(string msg, Action<bool> defCan)
    {
        this.Msg = msg;
        this.ActionDefCan = defCan;
    }
public Parameter(AsyncOperation async, SceneType sceneType)
{
   this.async=async;
   this.sceneType=sceneType;
}
   
}

public enum SceneType
{
    Init,
    Login,
    Main,
    Fighting,
}
