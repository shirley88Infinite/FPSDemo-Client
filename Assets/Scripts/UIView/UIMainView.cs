using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIMainView : UIBaseView
{
    private Button btnStart;

    private Button btnProfile;
    private Button btnFriend;
    private Button btnInventory; 
    private Button btnWeapon;
    private Button btnStore;
    private Button btnOutfit;




    protected override void OnFind()
    {
        base.OnFind();
        btnStart=transform.Find("btnStart").GetComponent<Button>();
        Debug.Log($"btnStart is {(btnStart == null ? "NULL ❌" : "FOUND ✅")}");

        btnProfile=transform.Find("btnProfile").GetComponent<Button>();
        btnFriend=transform.Find("btnFriend").GetComponent<Button>();
        btnInventory=transform.Find("btnInventory").GetComponent<Button>();
        btnWeapon=transform.Find("btnWeapon").GetComponent<Button>();
        btnStore=transform.Find("btnStore").GetComponent<Button>();
        btnOutfit=transform.Find("btnOutfit").GetComponent<Button>();

       
    }

protected override void OnOpen()
{
    
    base.OnOpen();
     btnStart.onClick.AddListener(OnClickStart);
     Debug.Log("✅ 成功绑定 btnStart.onClick 事件！");
        btnProfile.onClick.AddListener(OnClickProfile);
        btnFriend.onClick.AddListener(OnClickFriend);
        btnInventory.onClick.AddListener(OnClickInventory);
        btnWeapon.onClick.AddListener(OnClickWeapon);
        btnStore.onClick.AddListener(OnClickStore);
        btnOutfit.onClick.AddListener(OnClickOutfit);
}
    private void OnClickStart() 
    {
        Debug.Log("✅ OnClickStart 被触发了");

        AsyncOperation async=SceneManager.LoadSceneAsync("Fighting");
        if(async==null)
        {
            Debug.LogError("async is null at fighting");
            return;
        }
        async.allowSceneActivation = false;
        Parameter parameter=new Parameter(async,SceneType.Fighting);
        UIManager.Instance.CloseView("UIMainView");
        UIManager.Instance.OpenView<UILoadingView>("UILoadingView",ViewLevel.Two,parameter);

    }
    private void OnClickProfile()
    {
    
    }
    private void OnClickFriend()
    {

    }
    private void OnClickInventory()
    {

    }
    private void OnClickWeapon()
    {

    }
    private void OnClickStore()
    {

    }
    private void OnClickOutfit()
    {

    }
}
