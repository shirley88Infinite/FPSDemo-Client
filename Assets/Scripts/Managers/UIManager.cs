using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;  // 添加 Unity UI 命名空间

public class UIManager: MonoBehaviour
{
    
    public static UIManager Instance;
    private RectTransform canvas;
    private Transform UILowerLayer; 
    private Transform UIUpperLayer;
    private Transform UITipsLayer;
    private Dictionary<string, UIBaseView> viewDic = new Dictionary<string, UIBaseView>();
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void Init()
    {
        // 如果已经存在实例，则不再创建
        if (Instance != null)
        {
            return;
        }

        // 查找或创建 UICanvasView
        GameObject uiCanvasView = GameObject.Find("UICanvasView");
        if (uiCanvasView == null)
        {
            Debug.LogWarning("UICanvasView not found, creating one...");
            uiCanvasView = new GameObject("UICanvasView");
            
            // 添加必要的组件
            Canvas canvas = uiCanvasView.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            CanvasScaler scaler = uiCanvasView.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            uiCanvasView.AddComponent<GraphicRaycaster>();
            
            // 创建层级
            GameObject lowerLayer = new GameObject("UILowerLayer");
            lowerLayer.transform.SetParent(uiCanvasView.transform, false);
            
            GameObject upperLayer = new GameObject("UIUpperLayer");
            upperLayer.transform.SetParent(uiCanvasView.transform, false);
            
            GameObject tipsLayer = new GameObject("UITipsLayer");
            tipsLayer.transform.SetParent(uiCanvasView.transform, false);
            
            DontDestroyOnLoad(uiCanvasView);
        }
        
        Instance = uiCanvasView.AddComponent<UIManager>();
    }
   
    // Start is called before the first frame update
    void Start()
    {
        canvas = this.transform.GetComponent<RectTransform>();
        UILowerLayer = canvas.Find("UILowerLayer");
        UIUpperLayer = canvas.Find("UIUpperLayer"); 
        UITipsLayer = canvas.Find("UITipsLayer");
        DontDestroyOnLoad(gameObject);
    }

    public UIBaseView OpenView<T>(string UIViewName, ViewLevel viewLevel,Parameter parameter=null) where T : UIBaseView
    {
        UIBaseView view=GetView<T>(UIViewName,viewLevel);
        view.parameter = parameter;
        view.Open(parameter);
        return view;
    }


    public T GetView<T>(string UIViewName, ViewLevel viewLevel) where T : UIBaseView
    {
        if (viewDic.ContainsKey(UIViewName))
        {
            return viewDic[UIViewName] as T;
        }
        else
        {
            GameObject viewObj = ResourceManager.Instance.LoadGameObject(ResourcePath.uiPath,UIViewName);
            viewObj.AddComponent<T>();

            if (viewLevel == ViewLevel.One)
            {
                viewObj.transform.SetParent(UILowerLayer,false);
            }
            else if (viewLevel == ViewLevel.Two)
            {
                viewObj.transform.SetParent(UIUpperLayer,false);
            }
            else if (viewLevel == ViewLevel.Three)
            {
                viewObj.transform.SetParent(UITipsLayer,false);
            }
            
            viewObj.transform.localPosition = Vector3.zero;
            viewObj.transform.localScale = Vector3.one;
            viewObj.transform.localRotation = Quaternion.identity;
            T view = viewObj.GetComponent<T>();
            viewDic.Add(UIViewName, view);
            RectTransform rectTransform = viewObj.GetComponent<RectTransform>();
            
            return view;
        }
    }

    public void CloseView(string UIViewName)
    {
        if(viewDic.ContainsKey(UIViewName))
        {
            viewDic[UIViewName].Close();
        }
        viewDic.Remove(UIViewName);
        Debug.Log(viewDic.Count);
    }
//如果一级页面跳转的话 就需要把所有的三级页面全部关闭 重新开启新的一级页面
    public void CloseAllView()
    {
        foreach(var view in viewDic)
        {
            view.Value.Close();
        }
        viewDic.Clear();
    }
}
