using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourcePath
{
 public const string animatorPath = "Animators";
    public const string bulletPath = "Bullets";
    public const string effPath = "Effects";
    public const string iconPath = "Icongun";
    public const string rolePath = "Role";
    public const string weaponPath = "weaponsgun";
    public const string audioPath="Audio";
    public const string uiPath="UI";
    public const string transparentIcon= "gunpng";
    public const string miniMapIconPath = "MiniMapIcon";
}



public class ResourceManager

{
    private static ResourceManager instance=new ResourceManager();
    public static ResourceManager Instance => instance;

// 通用 GameObject 加载（用于加载角色、武器、UI、特效等）
public GameObject LoadGameObject(string pathConst, string filename)
{
    string path = pathConst + "/" + filename;
    Object obj = Resources.Load(path);

    if (obj == null)
    {
        Debug.LogError($"❌ LoadGameObject Failed: {path} 路径下没有找到资源！");
        return null;
    }

    GameObject go = GameObject.Instantiate(obj) as GameObject;
    go.name = filename;
    return go;
}



 public Sprite GetLoadSprite(string pathConst,string fileName)
 {
    string path=pathConst+"/"+fileName;
    Sprite sprite=Resources.Load<Sprite>(path);
    return sprite;
 }
 //加载武器动画
 public RuntimeAnimatorController GetLoadAnimator(string animeType)
 {
    string path=ResourcePath.animatorPath+"/"+animeType;
    RuntimeAnimatorController animatorController=Resources.Load<RuntimeAnimatorController>(path);
    return animatorController;
 }
 
 //加载音效
 public AudioClip GetLoadAudio(string fileName)
 {
    string path=ResourcePath.audioPath+"/"+fileName;
    AudioClip audioClip=Resources.Load<AudioClip>(path);
    return audioClip;
 }

}
