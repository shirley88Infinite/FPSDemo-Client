using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ViewLevel
{
    One, //对应的是lower层
    Two, //对应的是upper层
    Three //对应的是Tips层 （最上层）
}

public abstract class UIBaseView : MonoBehaviour
{
    public ViewLevel viewLevel;
    public Parameter parameter;
   
    //生命周期函数
    void Awake()
    {
        OnAwake();
        Find();
    }
    protected virtual void OnAwake(){}

    void Start()
    {
        OnStart();
    }
    protected virtual void OnStart(){}

    void Update()
    {
        OnUpdate();
    }
    protected virtual void OnUpdate(){}

    void LateUpdate()
    {
        OnLateUpdate();
    }
    protected virtual void OnLateUpdate(){}

    private void OnDestroy()
    {
        OnBaseDestroy();
    }
    protected virtual void OnBaseDestroy(){}

   //面板显隐
    public void Open(Parameter _parameter)
    {
        parameter=_parameter;
        gameObject.SetActive(true);
        OnOpen();
    }
    protected virtual void OnOpen(){}



    public void Close()
    {
        gameObject.SetActive(false);
        OnClose();
    }
    protected virtual void OnClose(){}


public void Back()
{
        gameObject.SetActive(false);
        OnBack();
}
protected virtual void OnBack(){}   

//获取物体
private void Find()
{
    OnFind();
}
protected virtual void OnFind(){}


}
