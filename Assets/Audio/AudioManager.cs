using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AudioManager : MonoBehaviour
{
    //Inittials
    [Header("Audio Source")]
    public AudioSource music;
    public AudioSource dialogue;
    public AudioSource sfx;

    [Header("BGM")]
    public AudioClip bgm_tinikling;

    public AudioClip bgm_day;
    public AudioClip bgm_cooking;
    public AudioClip bgm_day_alter;
    public AudioClip bgm_anxiety;

    [Header("BGM Wrapped")]
    public AudioClip bgm_day_wrapped;
    public AudioClip bgm_cooking_wrapped;
    public AudioClip bgm_day_alter_wrapped;
    public AudioClip bgm_anxiety_wrapped;

    [Header("Sound Effects")]
    public AudioClip sfx_dialogue;
    public AudioClip sfx_click;
    public AudioClip sfx_click_low;
    public AudioClip sfx_paper;
    public AudioClip sfx_cloth_scrapping;
    public AudioClip sfx_slap;
}
