using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TransformExtension
{
    // 递归查找子物体
    public static Transform FindDeepChildTransform(this Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;

            Transform result = child.FindDeepChildTransform(name); // 递归调用
            if (result != null) return result;
        }

        return null;
    }

     public static GameObject FindDeepChildObj(this Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child.gameObject;

             GameObject result = child.FindDeepChildObj(name); // 递归调用
            if (result != null) return result;
        }

        return null;
    }
}

