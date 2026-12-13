using System;
using Unity.VisualScripting;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    [Header("오디오소스")]
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _effectSource;
    [Header("오디오클립")]
    [SerializeField] private AudioClip[] _bgm;
    [SerializeField] private AudioClip[] _effectbgm;

    private void Awake()
    {
        SetSingleton();
        PlayBGM(0);
    }

    private void SetSingleton()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void PlayBGM(int num)
    {
        _bgmSource.clip = _bgm[num];
        _bgmSource.loop = true;
        _bgmSource.Play();
    }
    public void StopBGM()
    {
        _bgmSource.Stop();
    }
    public void ResetBGM()
    {
        _bgmSource.clip = _bgm[0];
        _bgmSource.loop = true;
        _bgmSource.Play();
    }
}
