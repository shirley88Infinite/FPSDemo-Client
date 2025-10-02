using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AudioManager 
{
    private static AudioManager instance;
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new AudioManager();
            }
            return instance;
        }
    }

    private AudioManager()
    {
        // Private constructor to prevent external instantiation
    }
private List<AudioSource> audioSourceList=new List<AudioSource>();
private GameObject soundObject=null;
private float soundVolume=0.1f; //音效音量大小初始值

/// <param name="_audioName">音效名称</param>
/// <param name="isLoop">是否循环</param>
/// <param name="volume">音量</param>
/// <param name="isSync">是否同步</param>
/// <param name="callBack">回调</param>
    public void PlaySound(string _audioName,bool isLoop,float volume, bool isSync=true,UnityAction <AudioSource> callBack=null)

    {
        if(soundObject==null)
        {
            soundObject=new GameObject("SoundObject");
            
        }
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.clip=ResourceManager.Instance.GetLoadAudio(_audioName);
        source.volume = soundVolume;
        source.loop = isLoop;
        
        if(isSync)
        {
            source.Play();
        }
        else  //播放有延迟
        {
            source.PlayDelayed(0.5f);
        }
        
       
      
        audioSourceList.Add(source);
        callBack?.Invoke(source);
        

    
    }
    //停止播放指定音效
    public void StopSound(AudioSource source)
    {
        source.Stop();
    }
    //改变全部音效的大小
    public void ChangeSoundVolume(float volume)
    {

    }

//播放音乐
    public void PlayMusic()
    {

    }

}
