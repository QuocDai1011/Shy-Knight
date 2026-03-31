using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource backGroundAudio;
    [SerializeField] private AudioSource effectAudio;

    [SerializeField] private AudioClip backGroundClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip jumpClip;

    // Start is called before the first frame update
    void Start()
    {
        PlayBackGroundAudio();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayBackGroundAudio()
    {
        backGroundAudio.clip = backGroundClip;
        backGroundAudio.Play();
    }

    public void PlayCoinClip()
    {
        effectAudio.PlayOneShot(coinClip);
    }

    public void PlayJumpClip() {
        effectAudio.PlayOneShot(jumpClip);
    }
}
