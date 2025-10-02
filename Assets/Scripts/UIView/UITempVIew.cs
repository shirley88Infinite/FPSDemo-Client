using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UITempView : UIBaseView
{
    public Button go;// Start is called before the first frame update
    protected override void OnFind()
    {
        go = transform.Find("btnGame").GetComponent<Button>();
        if (go == null)
        {
            Debug.LogError("Failed to find btnGame button in UITempView");
        }
        go.onClick.AddListener(OnClick);
    }

    // Update is called once per frame
 
    void OnClick()
    {
        SceneManager.LoadScene("Fighting");
        UIManager.Instance.CloseView("UITempView");
        UIManager.Instance.OpenView<UIFightingView>("UIFightingView",ViewLevel.One);
        UIManager.Instance.OpenView<UIWeaponView>("UIWeaponView",ViewLevel.Two);
    }
}
