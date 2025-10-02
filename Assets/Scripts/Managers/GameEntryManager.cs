using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class GameEntryManager : MonoBehaviour
{
    public static GameEntryManager Instance { get; private set; }

    [Header("Scene Settings")]
    [SerializeField] private string firstSceneName = "Init";
    
    [Header("UI Settings")]
    [SerializeField] private string firstUIPanelName = "UITempView";
    [SerializeField] private ViewLevel firstUIPanelLevel = ViewLevel.One;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            StartCoroutine(InitializeGame());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator InitializeGame()
    {
        // 等待一帧，确保 UIManager 的 RuntimeInitializeOnLoadMethod 已经执行
        yield return null;

        // 确保UIManager存在
        int checkCount = 0;
        int maxChecks = 5;
        
        while (UIManager.Instance == null && checkCount < maxChecks)
        {
            checkCount++;
            Debug.Log($"Checking for UIManager... Attempt {checkCount}/{maxChecks}");
            yield return new WaitForSeconds(0.5f);
        }
        
        if (UIManager.Instance == null)
        {
            Debug.LogError("UIManager not found after multiple attempts! Please ensure UIManager is in the scene.");
            yield break;
        }

        // 加载第一个场景
        SceneManager.LoadScene(firstSceneName);
        
        // 场景加载完成后初始化UI
        SceneManager.sceneLoaded += OnFirstSceneLoaded;
    }

    private void OnFirstSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == firstSceneName)
        {
            // 显示第一个UI面板
            UIManager.Instance.OpenView<UIRegisterView>("UIRegisterView", ViewLevel.Two);
            
            // 移除事件监听，因为我们只需要在第一个场景加载时执行一次
            SceneManager.sceneLoaded -= OnFirstSceneLoaded;
        }
    }
} 