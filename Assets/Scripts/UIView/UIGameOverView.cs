using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIGameOverView : UIBaseView
{
    private Button btnRegame;
    private ScrollRect scrollView;
    private Transform content;
    
    protected override void OnFind()
    {   base.OnFind();
        btnRegame = transform.Find("btnRegame").GetComponent<Button>();
        
        scrollView = transform.Find("scRank").GetComponent<ScrollRect>();
        content=scrollView.transform.Find("Viewport/Content");
        
    }
   
   private void OnStart()
   {
    base.OnStart();
    btnRegame.onClick.AddListener(OnBtnRegameClick);
    
   }
    private void OnBtnRegameClick()
    {
        SceneManager.LoadScene("Fighting");
        UIManager.Instance.CloseView("UIGameOverView");
        UIManager.Instance.OpenView<UIFightingView>("UIFightingView", ViewLevel.One);
        UIManager.Instance.OpenView<UIWeaponView>("UIWeaponView", ViewLevel.Two);
    }


    
    }

