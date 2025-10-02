using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 用于控制子弹特效的消失
/// </summary>
public class BulletEffect : MonoBehaviour
{
    public string effectName;
    private ParticleSystem particle;

    public void OnStart()
    {
        particle = gameObject.GetComponent<ParticleSystem>();
        Invoke("OnRemoveEffect", 1);
    }

    private void OnRemoveEffect()
    {
        PoolMgr.Instance.Push(effectName, gameObject);
    }
}
