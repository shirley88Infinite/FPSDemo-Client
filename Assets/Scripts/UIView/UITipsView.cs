using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UITipsView : UIBaseView
{
    private Transform Tip01;
    private GameObject Item;
    private Queue<Parameter> queueParams = new Queue<Parameter>();
    private float _Time;
    private bool IsQueueParams;
    private List<GameObject> lstItems = new List<GameObject>();

    private Transform Tip02;
    private Button BtnDefine;
    private Button BtnCancel;
    private Text txtContent;

    protected override void OnFind()
    {
        base.OnFind();
        Tip01 = transform.Find("Tip01");
        Item = Tip01.Find("Item").gameObject;

        Tip02 = transform.Find("Tip02");
        BtnDefine = Tip02.Find("Item/btnConfirm").GetComponent<Button>();
        BtnCancel = Tip02.Find("Item/btnCancel").GetComponent<Button>();
        txtContent = Tip02.Find("txtContent").GetComponent<Text>();
        BtnDefine.onClick.AddListener(OnBtnDefine);
        BtnCancel.onClick.AddListener(OnBtnCancel);
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
        if (IsQueueParams)
        {
            OnShowContent();
        }
    }

    protected override void OnOpen()
    {
        base.OnOpen();
        OnSwithTips();
        //Debug.Log("Tips Sorting Order: " + GetComponent<Canvas>().sortingOrder);
    }

    public Action<bool> ActionDefCan;
    public Action ActionDefine;

    private void OnSwithTips()
    {
        // 情况1：带确认和取消按钮的弹窗
        if (parameter.ActionDefCan != null)
        {
            ActionDefCan = parameter.ActionDefCan;
            ActionDefine = null;
            Tip02.gameObject.SetActive(true);
            BtnCancel.gameObject.SetActive(true);
            txtContent.text = parameter.Msg;
        }
          // 情况2：只有确认按钮的弹窗
        else if (parameter.ActionDefine != null)
        {
            ActionDefine = parameter.ActionDefine;
            ActionDefCan = null;
            Tip02.gameObject.SetActive(true);
            BtnCancel.gameObject.SetActive(false);
            txtContent.text = parameter.Msg;
        }
        // 情况3：简单的提示消息（飘字效果）
        else
        {
            IsQueueParams = true;
            queueParams.Enqueue(parameter);
            OnShowContent();
        }
    }

    private void OnShowContent()
    {
        if (Time.time - _Time > 0.1f)
        {
            if (queueParams.Count > 0)
            {
                Parameter parameter = queueParams.Dequeue();
                GameObject item = GetItem();
                item.SetActive(true);
                Text txtContent = item.transform.Find("txtContent").GetComponent<Text>();
                txtContent.text = parameter.Msg;
                
                
                item.transform.DOLocalMoveY(1080, 4)
                .OnUpdate(() =>
                {
                    Vector3 pos = item.transform.localPosition;
                    pos.z = 0; // 强制锁住 Z=0
                    item.transform.localPosition = pos;
                })
                .OnComplete(() =>
                {
                    lstItems.Add(item);
                    item.SetActive(false);
                });
            }
            else
            {
                IsQueueParams = false;
            }
            _Time = Time.time;
        }
    }

    private GameObject GetItem()
    {
        if (lstItems.Count > 0)
        {
            GameObject item = lstItems[0];
            lstItems.RemoveAt(0);
            item.transform.localPosition = Vector3.zero;
            return item;
        }
        else
        {
            GameObject item = GameObject.Instantiate(Item);
            item.transform.parent = Tip01;
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
            item.transform.localScale = Vector3.one;
            return item;
        }
    }

    //ȡ��
    private void OnBtnCancel()
    {
        Tip02.gameObject.SetActive(false);
        if (ActionDefCan != null)
        {
            ActionDefCan(false);
        }
    }

    //ȷ��
    private void OnBtnDefine()
    {
        Tip02.gameObject.SetActive(false);
        
        if (ActionDefCan != null)
        //双按钮提示框 带确认和取消
        {
            ActionDefCan(true);
        }
        //单按钮提示框 只有确认
        if (ActionDefine != null)
        {
            ActionDefine();
        }
    }

    //调用方式
//     场景1：显示一句话提示
//     UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("任务完成"));
//  场景2：显示确认弹窗（仅确认）
// UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("是否退出？", () => {
//     Debug.Log("点击了确认");
// }));

//      场景3：显示确认 + 取消弹窗
//     UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("删除角色？", (isConfirm) => {
//     if (isConfirm) Debug.Log("确认删除");
//     else Debug.Log("取消删除");


}
