using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UILoadingView : UIBaseView
{
    private Image imgSlider;
    private AsyncOperation asyncLoading;
    private Text txtSlider;
    private float Progress;
    private SceneType sceneType;

    private static int counter = 0;
    private int instanceID;

    protected override void OnFind()
    {
        base.OnFind();
        imgSlider = transform.Find("imgSlider").GetComponent<Image>();
        txtSlider = transform.Find("txtSlider").GetComponent<Text>();
    }

    protected override void OnOpen()
    {
        base.OnOpen();
        instanceID = ++counter;

        asyncLoading = parameter?.async;
        sceneType = parameter?.sceneType ?? SceneType.Init;

        Debug.Log(
            $"[UILoadingView #{instanceID}] OnOpen, asyncLoading null? {asyncLoading == null}, sceneType={sceneType}"
        );

        if (asyncLoading == null)
        {
            Debug.LogError(
                $"[UILoadingView #{instanceID}] asyncLoading is null in OnOpen(), will auto-close this view."
            );
            StartCoroutine(AutoCloseInvalidView());
            return;
        }

        txtSlider.text = "0%";
        imgSlider.fillAmount = 0;
        Progress = 0;
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();

        if (asyncLoading == null)
        {
            // 再保险判断（理论上走不到这里）
            Debug.Log(
                $"[UILoadingView #{instanceID}] asyncLoading is null in OnUpdate(), view still alive, will close."
            );
            return;
        }

        float loadProgress = Mathf.Round(asyncLoading.progress * 100);

        if (Progress < loadProgress)
        {
            Progress++;
            if (Progress >= 90)
                Progress = 100;

            imgSlider.fillAmount = Progress / 100f;
            txtSlider.text = $"{Progress}%";

            if (Progress == 100 && !asyncLoading.allowSceneActivation)
            {
                asyncLoading.allowSceneActivation = true;
                OnSwitchScene();
            }
        }
    }

    private IEnumerator AutoCloseInvalidView()
    {
        yield return null; // 等一帧，避免 Destroy 报错
        UIManager.Instance.CloseView("UILoadingView");
    }

    private void OnSwitchScene()
    {
        UIManager.Instance.CloseView("UILoadingView");

        switch (sceneType)
        {
            case SceneType.Main:
                UIManager.Instance.OpenView<UIMainView>("UIMainView", ViewLevel.Two);
                break;
            case SceneType.Fighting:
                UIManager.Instance.OpenView<UIFightingView>("UIFightingView", ViewLevel.Two);
                break;
        }
    }

    protected override void OnClose()
    {
        base.OnClose();
        Destroy(gameObject); // 下一帧销毁
    }
}
