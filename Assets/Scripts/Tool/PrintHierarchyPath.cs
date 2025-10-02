using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrintHierarchyPath : MonoBehaviour
{
    [ContextMenu("打印完整路径")]
    void PrintPath()
    {
        Debug.Log(GetFullPath(transform));
    }

    string GetFullPath(Transform target)
    {
        string path = target.name;
        while (target.parent != null)
        {
            target = target.parent;
            path = target.name + "/" + path;
        }
        return path;
    }
}
