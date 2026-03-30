using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

using DG.Tweening;
public class VNSceneManager : MonoBehaviour
{
    [Header("Initial")]
    public VNManager vn;
    public Transition trans;
    public AudioManager aud;
    [SerializeField] private int scenec;
    [SerializeField] private int scenemax = 1;
    [SerializeField] private float posx, posy;

    [Header("Convo Processor")]
    public string[] Cutscene_Intro;
    public string[] Scene_1;
    public string[] Scene_2;
    public string[] Choice_Help;
    public string[] Choice_Trust;
    public string[] Choice_Fear;
    public string[] Conclusion;

    [SerializeField] bool b_scene1 = false;
    [SerializeField] bool b_scene2 = false;
    [SerializeField] bool b_help = false;
    [SerializeField] bool b_trust = false;
    [SerializeField] bool b_fear = false;
    [SerializeField] bool b_conclusion = false;

    [Header("Cutscene")]
    public GameObject[] prologue_intro;

    [Header("Character Expression")]
    public GameObject[] laya;
    public GameObject[] mercado;
    public GameObject text;

    void Start()
    {

        vn.DialBox_Hide(true);

        //Debug Switches
        if (true)  ////Type false to stop any scene
        {
            if (true)  //Type false to skip to Scene 2
            {
                if (true)  //Type false to skip intro cutscene
                {
                    vn.LoadScenario(Cutscene_Intro, false);
                    StartCoroutine(Intro());
                }
                else
                {
                    trans.black.transform.position = new Vector2(20, trans.black.transform.position.y);
                    trans.white.SetActive(false);
                    trans.logo.SetActive(false);
                    trans.text_obj.SetActive(false);
                    vn.LoadScenario(Scene_1, true);
                    vn.DialogueStart();
                    vn.ConvoControls = true;
                    b_scene1 = true;
                    StartCoroutine(BGM_Day());
                }
            }
            else
            {
                trans.black.transform.position = new Vector2(20, trans.black.transform.position.y);
                trans.white.SetActive(false);
                trans.logo.SetActive(false);
                trans.text_obj.SetActive(false);
                vn.LoadScenario(Scene_2, true);
                vn.DialogueStart();
                vn.ConvoControls = true;
                b_scene2 = true;
                StartCoroutine(BGM_Day_alter());
            }
        }


        Faded = new bool[prologue_intro.Length];
    }

    public bool[] Faded;
    public void FadeImage(int num)
    {
        StopCoroutine(Fade(num));
        StartCoroutine(Fade(num));
    }

    public IEnumerator Fade(int num)
    {
        if (Faded[num] == false)
        {
            prologue_intro[num].SetActive(true);
            prologue_intro[num].LeanAlpha(1, 0.5f);
            yield return null;
            Faded[num] = true;
        }
        else
        {
            prologue_intro[num].LeanAlpha(0, 0.5f);
            yield return new WaitForSeconds(1);
            prologue_intro[num].SetActive(false);
            Faded[num] = false;
        }
    }





    //Audio
    IEnumerator BGM_Day()
    {
        aud.music.Stop();
        aud.music.DOFade(1f, 0f);
        aud.music.clip = aud.bgm_day;
        aud.music.Play();
        while (aud.music.isPlaying)
        {
            yield return null;
        }
        aud.music.clip = aud.bgm_day_wrapped;
        aud.music.loop = true;
        aud.music.Play();
    }

    IEnumerator BGM_Cooking()
    {
        aud.music.Stop();
        aud.music.DOFade(1f, 0f);
        aud.music.clip = aud.bgm_cooking;
        aud.music.Play();
        while (aud.music.isPlaying)
        {
            yield return null;
        }
        aud.music.clip = aud.bgm_cooking_wrapped;
        aud.music.loop = true;
        aud.music.Play();
    }

    IEnumerator BGM_Day_alter()
    {
        aud.music.Stop();
        aud.music.DOFade(1f, 0f);
        aud.music.clip = aud.bgm_day_alter;
        aud.music.Play();
        while (aud.music.isPlaying)
        {
            yield return null;
        }
        aud.music.clip = aud.bgm_day_alter_wrapped;
        aud.music.loop = true;
        aud.music.Play();
    }





    //CONVERSATION DETECTOR
    void Update()
    {
        scenec = vn.convoc;
        if (scenemax != scenec)
        {

            //Scene 1
            if (b_scene1 == true)
            {
                aud.music.volume = 1;
                StopCoroutine(Scene_One());
                StartCoroutine(Scene_One());
            }

            //Scene 2
            if (b_scene2 == true)
            {
                aud.music.volume = 1;
                StopCoroutine(Scene_Two());
                StartCoroutine(Scene_Two());
            }

            //Choice Help
            if (b_help == true)
            {
                aud.music.volume = 1;
                StopCoroutine(Scene_Choice_Help());
                StartCoroutine(Scene_Choice_Help());
            }

            //Choice Trust
            if (b_trust == true)
            {
                aud.music.volume = 1;
                StopCoroutine(Scene_Choice_Trust());
                StartCoroutine(Scene_Choice_Trust());
            }

            //Choice Fear
            if (b_fear == true)
            {
                aud.music.volume = 1;
                StopCoroutine(Scene_Choice_Fear());
                StartCoroutine(Scene_Choice_Fear());
            }

            //Conclusion

            scenemax = scenec;
        }
    }

    IEnumerator Scene_One()
    {

        //Other Animations
        if (scenec == 1)
        {
            vn.Talk_out(1);
            vn.Talk_out(2);
        }

        if (scenec == 28)
        {
            vn.Fade_in(1);
            vn.Fade_out(0);
        }

        if (scenec == 29)
        {
            LeanTween.moveX(vn.cast[1], vn.Left_Outside, 1).setEaseInOutQuart();
            vn.Right_Visible[1] = false;
            vn.Left_Visible[1] = false;
            vn.Fade_in(0);
            vn.Fade_out(1);
            vn.bg[2].SetActive(false);
        }

        if (scenec == 30)
        {
            text.SetActive(false);
            vn.Flip_Right(2);
            vn.Left_Appear(2);
            vn.Talk_out(2);
            vn.ConvoControls = false;
            vn.cast[1].transform.transform.position = new Vector2(vn.Right_Outside, vn.Height[1]);
            yield return null;
            vn.cast[1].transform.LeanMoveLocal(new Vector2(vn.Right_Inside, vn.Height[1]), 1).setEaseInOutQuart().setOnComplete(Approach);
        }

        if (scenec == 33)
        {
            vn.GoTo(1, vn.Right_Inside, 0.5f);
        }

        if (scenec == 34)
        {
            vn.GoTo(1, vn.Right_Outside, 1);
        }

        if (scenec == 0 || scenec == 34)
        {
            vn.Fade_out(0);
        }

        if (scenec == 33)
        {
            vn.Fade_in(0);
        }



        //Laya Movements

        //Laya Flip Right
        if (scenec == 34)
        {
            vn.Flip_Right(1);
        }

        //Laya Flip Left
        if (scenec == 33)
        {

            vn.Flip_Left(1);
        }

        //Right Laya Appear
        if (scenec == 1 || scenec == 28 || scenec == 35)
        {
            vn.Right_Appear(1);
        }

        //Right Laya Disappear
        if (scenec == 0)
        {
            vn.Right_Disappear(1);
        }

        //Left Laya Appear
        if (scenec == 35)
        {
            vn.Left_Appear(1);
        }

        //Left Laya Disappear
        if (scenec == 34)
        {
            vn.Left_Disappear(1);
        }



        //Mercado Movements

        //Right Mercado Flip 
        if (scenec == 22 || scenec == 29 || scenec == 34)
        {
            vn.Flip_Right(2);
        }

        //Left Mercado Flip
        if (scenec == 21 || scenec == 33)
        {
            vn.Flip_Left(2);
        }

        //Left Mercado Appear
        if (scenec == 3 || scenec == 21 || scenec == 33)
        {
            vn.Left_Appear(2);
        }

        //Left Mercado Disappear
        if (scenec == 2 || scenec == 22 || scenec == 29 || scenec == 34)
        {
            vn.Left_Disappear(2);
        }


        //Cast Talking Animations

        //Talk in Laya
        if (scenec == 4 || scenec == 7 || scenec == 11 || scenec == 15 || scenec == 17 || scenec == 20 || scenec == 23 || scenec == 28 || scenec == 32 || scenec == 37)
        {
            vn.Talk_in(1);
            vn.setChara(1);
        }

        //Talk out Laya
        if (scenec == 3 || scenec == 8 || scenec == 10 || scenec == 12 || scenec == 16 || scenec == 18 || scenec == 21 || scenec == 22 || scenec == 24 || scenec == 27 || scenec == 29 || scenec == 31 || scenec == 35)
        {
            vn.Talk_out(1);
        }

        //Talk in Mercado
        if (scenec == 5 || scenec == 6 || scenec == 12 || scenec == 14 || scenec == 16 || scenec == 18 || scenec == 19 || scenec == 21 || scenec == 33)
        {
            vn.Talk_in(2);
            vn.setChara(2);
        }

        //Talk out Mercado
        if (scenec == 4 || scenec == 7 || scenec == 15 || scenec == 17 || scenec == 20 || scenec == 22 || scenec == 29 || scenec == 32 || scenec == 34)
        {
            vn.Talk_out(2);
        }

        //No Chara
        if (scenec == 3 || scenec == 8 || scenec == 10 || scenec == 22 || scenec == 24 || scenec == 27 || scenec == 29 || scenec == 31 || scenec == 34 || scenec == 36)
        {
            vn.setChara(0);
        }

        //LAYA EXPRESSION

        //Smile
        if (scenec == 1 || scenec == 6 || scenec == 13 || scenec == 14 || scenec == 16 || scenec == 21 || scenec == 35)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[0].SetActive(true);
        }

        //Hihi
        if (scenec == 2 || scenec == 3 || scenec == 7 || scenec == 8 || scenec == 10 || scenec == 17 || scenec == 18 || scenec == 36)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[1].SetActive(true);
        }

        //Ahhh
        if (scenec == 4 || scenec == 15 || scenec == 20)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[2].SetActive(true);
        }

        //Happy + Hihi
        if (scenec == 11 || scenec == 12 || scenec == 37)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[4].SetActive(true);
        }

        //Hm
        if (scenec == 13 || scenec == 14 || scenec == 19 || scenec == 22)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[6].SetActive(true);
        }

        //Bittersweet
        if (scenec == 9 || scenec == 31)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[10].SetActive(true);
        }

        //Worried 1
        if (scenec == 30 || scenec == 32 || scenec == 33)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[13].SetActive(true);
        }

        //Worried 2
        if (scenec == 32)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[14].SetActive(true);
        }

        //Worried 3
        if (scenec == 23)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[15].SetActive(true);
        }

        //Wondering + Sad
        if (scenec == 24 || scenec == 27)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[11].SetActive(true);
        }

        //Very Worried
        if (scenec == 28)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[16].SetActive(true);
        }



        //MERCADO EXPRESSION

        //Smile
        if (scenec == 4 || scenec == 20)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[0].SetActive(true);
        }

        //Huh
        if (scenec == 5 || scenec == 13)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[15].SetActive(true);
        }

        //Eyyyy
        if (scenec == 6 || scenec == 7)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[6].SetActive(true);
        }

        //I see
        if (scenec == 8 || scenec == 9)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[16].SetActive(true);
        }

        //Wondering
        if (scenec == 10)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[21].SetActive(true);
        }

        //Eating
        if (scenec == 11)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[5].SetActive(true);
        }

        //Haha of course
        if (scenec == 12)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[12].SetActive(true);
        }

        //Happy
        if (scenec == 14)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[13].SetActive(true);
        }

        //Hehe
        if (scenec == 16 || scenec == 17)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[14].SetActive(true);
        }

        //Ahh
        if (scenec == 15)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[1].SetActive(true);
        }

        //Blush + Happy
        if (scenec == 19)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[2].SetActive(true);
        }

        //Eyyy + Hand
        if (scenec == 21)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[8].SetActive(true);
        }

        //Smile + Hat
        if (scenec == 29 || scenec == 30)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[22].SetActive(true);
        }

        //SideEye + Hmmmm
        if (scenec == 33)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[18].SetActive(true);
        }




        if (scenec == 36)
        {
            aud.music.DOFade(1f, 2f);
        }

        if (scenec == 37)
        {
            aud.music.DOFade(0f, 1f);
        }

        //Scene Ending
        if (scenec == 38)
        {
            trans.Black_Slide_in();
            vn.ConvoControls = false;
            yield return new WaitForSeconds(1);
            aud.music.Stop();
            vn.component[0].SetActive(false);
            vn.component[1].SetActive(false);
            vn.component[2].SetActive(false);
            vn.component[3].SetActive(true);
            trans.Black_Slide_out();
            aud.music.DOFade(1f, 0.5f);
            StartCoroutine(BGM_Cooking());
            b_scene1 = false;
        }
    }

    //Extra Animation Methods
    void Approach()
    {
        vn.cast[1].transform.position = new Vector2(vn.Right_Inside, vn.Height[1]);
        vn.cast[1].LeanMoveLocalX(-2.3f, 2).setOnComplete(Arrived);
    }

    void Arrived()
    {
        foreach (GameObject obj in mercado) obj.SetActive(false);
        mercado[4].SetActive(true);
        vn.Flip_Left(2);
        vn.ConvoControls = true;
        StartCoroutine(vn.dialogue());
        vn.Talk_in(2);
        vn.setChara(2);
        text.SetActive(true);
        vn.bg[2].SetActive(true);
    }


    //Transition to Minigame
    public void MinigameFinish()
    {
        aud.music.DOFade(0f, 0.5f);
        StartCoroutine(Co_MinigameFinish());
    }



    public IEnumerator Co_MinigameFinish()
    {
        trans.Black_Slide_in();
        yield return new WaitForSeconds(1);

        trans.Black_Slide_out();
        vn.ConvoControls = true;
        vn.component[0].SetActive(true);
        vn.component[1].SetActive(true);
        vn.component[2].SetActive(true);
        vn.component[3].SetActive(false);
        vn.convoc = 0;
        vn.convomax = 0;
        scenemax = 1;
        vn.text_convo.text = "";
        vn.LoadScenario(Scene_2, true);
        b_scene1 = false;
        b_scene2 = true;
        
        yield return new WaitForSeconds(0.5f);
        vn.DialogueStart();
        StartCoroutine(BGM_Day_alter());
    }

    

    IEnumerator Scene_Two()
    {
        //Initial
        if (scenec == 0)
        {
            vn.Fade_out(1);
            vn.Fade_out(0);
            vn.Left_Appear(1);
            vn.Flip_Right(1);
            vn.Flip_Right(2);
            vn.Right_Disappear(2);
        }

        //CAST MOVEMENTS

        //Mercado Right Appear
        if (scenec == 1)
        {
            vn.Right_Appear(2);
        }




        //CAST TALKING ANIMATIONS

        //Talk in Laya
        if (scenec == 2 || scenec == 9 || scenec == 11 || scenec == 13 || scenec == 18 || scenec == 21 || scenec == 23)
        {
            vn.Talk_in(1);
            vn.setChara(1);
        }

        //Talk out Laya
        if (scenec == 0 || scenec == 1 || scenec == 3 || scenec == 8 || scenec == 10 || scenec == 12 || scenec == 14 || scenec == 17 || scenec == 19 || scenec == 20 || scenec == 22 || scenec == 24)
        {
            vn.Talk_out(1);
        }



        //Talk in Mercado
        if (scenec == 3 || scenec == 4 || scenec == 7 || scenec == 8 || scenec == 12 || scenec == 14 || scenec == 15 || scenec == 19 || scenec == 20 || scenec == 22)
        {
            vn.Talk_in(2);
            vn.setChara(2);
        }

        //Talk out Mercado
        if (scenec == 0 || scenec == 2 || scenec == 5 || scenec == 6 || scenec == 9 || scenec == 11 || scenec == 13 || scenec == 16 || scenec == 18 || scenec == 21 || scenec == 23)
        {
            vn.Talk_out(2);
        }



        //No Chara
        if (scenec == 0 || scenec == 1 || scenec == 5 || scenec == 6 || scenec == 10 || scenec == 16 || scenec == 17 || scenec == 24)
        {
            vn.setChara(0);
        }
        


        //LAYA EXPRESSION

        //Smile
        if (scenec == 0 || scenec == 3 || scenec == 4)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[0].SetActive(true);
        }

        //Hihi
        if (scenec == 1 || scenec == 5)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[1].SetActive(true);
        }

        //Ahhh
        if (scenec == 2 || scenec == 9)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[2].SetActive(true);
        }

        //Bittersweet
        if (scenec == 10 || scenec == 25 || scenec == 26)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[10].SetActive(true);
        }

        //Worried 1
        if (scenec == 12)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[13].SetActive(true);
        }

        //Worried 2
        if (scenec == 11)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[14].SetActive(true);
        }

        //Worried 3
        if (scenec == 13 || scenec == 14)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[15].SetActive(true);
        }

        //Hm
        if (scenec == 15)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[6].SetActive(true);
        }

        //Haaa
        if (scenec == 16 || scenec == 28)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[9].SetActive(true);
        }

        //Disturbed
        if (scenec == 17 || scenec == 19 || scenec == 20)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[17].SetActive(true);
        }

        //Disturbed + Wondering
        if (scenec == 18)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[18].SetActive(true);
        }

        //Very Worried
        if (scenec == 22 || scenec == 24)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[16].SetActive(true);
        }

        //Very Worried talking
        if (scenec == 21 || scenec == 23)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[19].SetActive(true);
        }

        //Surprised
        if (scenec == 27)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[3].SetActive(true);
        }

        //Wondering + sad
        if (scenec == 29)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[11].SetActive(true);
        }



        //MERCADO EXPRESSION

        //Smile
        if (scenec == 0)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[0].SetActive(true);
        }

        //Eating
        if (scenec == 1 || scenec == 2 || scenec == 4 || scenec == 6 || scenec == 10 || scenec == 13)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[5].SetActive(true);
        }

        //Eyyy + crossed
        if (scenec == 3)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[7].SetActive(true);
        }

        //Glad
        if (scenec == 7 || scenec == 8)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[9].SetActive(true);
        }

        //Ahh
        if (scenec == 12)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[1].SetActive(true);
        }

        //HA
        if (scenec == 14)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[10].SetActive(true);
        }

        //Wondering
        if (scenec == 15 || scenec == 23)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[21].SetActive(true);
        }

        //Surprised
        if (scenec == 16 || scenec == 18)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[20].SetActive(true);
        }

        //Eyyy + Hahahaha
        if (scenec == 19 || scenec == 21 || scenec == 22)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[17].SetActive(true);
        }

        //Huh
        if (scenec == 20)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[15].SetActive(true);
        }

        //Hehe
        if (scenec == 4)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[14].SetActive(true);
        }






        //Ending
        if (scenec == 29 && choices == true)
        {
            vn.ConvoControls = false;
            vn.dial_comp[1].transform.LeanMoveLocalY(-4.87f, 1).setEaseOutBounce().setOnComplete(() => {
                vn.ConvoControls = true;
                vn.dial_comp[2].SetActive(false);
            });
            yield return new WaitForSeconds(0.03f);
            aud.sfx.clip = aud.sfx_paper;
            aud.sfx.Play();

            choices = false;
        }

        if (scenec == 30 && choices == false)
        {
            vn.ConvoControls = false;
            vn.dial_comp[1].transform.LeanMoveLocalY(-8.6f, 1).setEaseOutBounce().setOnComplete(() => {
                vn.ConvoControls = true;
            });
            yield return new WaitForSeconds(0.03f);
            aud.sfx.clip = aud.sfx_paper;
            aud.sfx.Play();

            vn.dial_comp[2].SetActive(true);
            choices = true;
            ChoiceFear();
        }
    }

    bool choices = false;
    bool activated = false;
    bool fear = true;

    //CHOICES
    void ChoiceFear()
    {
        if (activated == false)
        {
            StartCoroutine(ChoiceFearTimer());
            activated = true;
        }
    }

    public void ChoiceHelp()
    {
        StopCoroutine(ChoiceFearTimer());
        fear = false;

        //Dialogue
        vn.LoadScenario(Choice_Help, true);
        vn.convoc = 0;
        vn.convomax = 1;
        vn.DialogueStart();
        b_scene2 = false;
        b_help = true;

        //DialBox
        vn.ConvoControls = false;
        vn.dial_comp[1].transform.LeanMoveLocalY(-4.87f, 1).setEaseOutBounce().setOnComplete(() => {
            vn.ConvoControls = true;
            vn.dial_comp[2].SetActive(false);
        });
    }

    public void ChoiceTrust()
    {
        StopCoroutine(ChoiceFearTimer());
        fear = false;

        //Dialogue
        vn.LoadScenario(Choice_Trust, true);
        vn.convoc = 0;
        vn.convomax = 1;
        vn.DialogueStart();
        b_scene2 = false;
        b_trust = true;

        //DialBox
        vn.ConvoControls = false;
        vn.dial_comp[1].transform.LeanMoveLocalY(-4.87f, 1).setEaseOutBounce().setOnComplete(() => {
            vn.ConvoControls = true;
            vn.dial_comp[2].SetActive(false);
        });

        //Set Cast Behavior
        /*foreach (GameObject obj in laya) obj.SetActive(false);
        laya[18].SetActive(true);
        foreach (GameObject obj in mercado) obj.SetActive(false);
        mercado[20].SetActive(true);*/
    }

    IEnumerator ChoiceFearTimer()
    {
        //Timer
        yield return new WaitForSeconds(5);
        Debug.Log("Timer Ended");

        if (fear == true)
        {
            //Dialogue
            vn.LoadScenario(Choice_Fear, true);
            vn.convoc = 0;
            vn.convomax = 1;
            vn.DialogueStart();
            b_scene2 = false;
            b_fear = true;

            //DialBox
            vn.ConvoControls = false;
            vn.dial_comp[1].transform.LeanMoveLocalY(-4.87f, 1).setEaseOutBounce().setOnComplete(() => {
                vn.ConvoControls = true;
                vn.dial_comp[2].SetActive(false);
            });

            //Set Cast Behavior
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[18].SetActive(true);
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[20].SetActive(true);
        }
        Debug.Log("Fear avoided");
    }

    IEnumerator Scene_Choice_Help()
    {
        //Laya Talk in
        if (scenec == 2 || scenec == 4 || scenec == 9 || scenec == 11 || scenec == 13 || scenec == 15 || scenec == 18 || scenec == 22 || scenec == 24)
        {
            vn.Talk_in(1);
        }

        //Laya Talk out
        if (scenec == 1 || scenec == 3 || scenec == 5 || scenec == 8 || scenec == 10 || scenec == 12 || scenec == 14 || scenec == 19 || scenec == 21 || scenec == 23 || scenec == 25)
        {
            vn.Talk_out(1);
        }

        //Mercado Talk in
        if (scenec == 0 || scenec == 3 || scenec == 5 || scenec == 6 || scenec == 10 || scenec == 19 || scenec == 21 || scenec == 23 || scenec == 26)
        {
            vn.Talk_in(2);
        }

        //Mercado Talk out
        if (scenec == 1 || scenec == 2 || scenec == 4 || scenec == 7 || scenec == 9 || scenec == 11 || scenec == 18 || scenec == 22 || scenec == 24 || scenec == 25 || scenec == 27)
        {
            vn.Talk_out(2);
        }



        //Movements
        if (scenec == 0 || scenec == 1)
        {

        }


        //Illustration
        if (scenec == 6)
        {
            vn.Fade_out(4);
        }

        if (scenec == 7)
        {
            vn.Fade_in(4);
        }



        yield return null;
    }

    IEnumerator Scene_Choice_Trust()
    {
        //Laya Talk in
        if (scenec == 0 || scenec == 1 || scenec == 2 || scenec == 5 || scenec == 6 || scenec == 8 || scenec == 10 || scenec == 11 || scenec == 17 || scenec == 19)
        {
            vn.Talk_in(1);
        }

        //Laya Talk out
        if (scenec == 3 || scenec == 4 || scenec == 7 || scenec == 9 || scenec == 12 || scenec == 16 || scenec == 18 || scenec == 20)
        {
            vn.Talk_out(1);
        }

        //Mercado Talk in
        if (scenec == 3 || scenec == 4 || scenec == 7 || scenec == 9 || scenec == 18)
        {
            vn.Talk_in(2);
        }

        //Mercado Talk out
        if (scenec == 2 || scenec == 5 || scenec == 6 || scenec == 8 || scenec == 10 || scenec == 16 || scenec == 20)
        {
            vn.Talk_out(2);
        }



        //Other Animation
        if (scenec == 11)
        {
            vn.GoTo(2, vn.Right_Inside, 1);
        }

        if (scenec == 12)
        {
            vn.Flip_Right(2);
            vn.GoTo(2, vn.Left_Outside, 1);
        }

        if (scenec == 14)
        {
            vn.Flip_Right(2);
            vn.GoTo(2, vn.Left_Outside, 1);
        }

        if (scenec == 15)
        {
            vn.Flip_Left(2);
            vn.GoTo(2, -5, 1);
        }



        //LAYA

        //Bittersweet
        if (scenec == 2 || scenec == 5)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[10].SetActive(true);
        }

        //Guilt
        if (scenec == 1)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[20].SetActive(true);
        }

        //Wondering + Sad
        if (scenec == 0 || scenec == 3 || scenec == 4 || scenec == 10)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[11].SetActive(true);
        }

        //Worried 1
        if (scenec == 12 || scenec == 15)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[13].SetActive(true);
        }

        //Worried 2
        if (scenec == 6 || scenec == 11)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[14].SetActive(true);
        }

        //Worried 3
        if (scenec == 8)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[15].SetActive(true);
        }

        //Hm
        if (scenec == 7 || scenec == 9)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[6].SetActive(true);
        }

        //Surprised
        if (scenec == 16)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[3].SetActive(true);
        }



        //MERCADO

        //Surprised
        if (scenec == 0 || scenec == 2)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[20].SetActive(true);
        }

        //Anxiety
        if (scenec == 3 || scenec == 4)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[28].SetActive(true);
        }

        //I see
        if (scenec == 15)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[16].SetActive(true);
        }

        //Anxiety + Closed
        if(scenec == 5 || scenec == 6)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[29].SetActive(true);
        }

        //Haha
        if (scenec == 7 || scenec == 8)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[14].SetActive(true);
        }

        //Eating
        if (scenec == 12)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[5].SetActive(true);
        }



        //Illustration
        if (scenec == 16)
        {
            vn.Fade_out(5);
        }

        if (scenec == 17)
        {
            vn.Fade_in(5);
        }
        yield return null;
    }

    IEnumerator Scene_Choice_Fear()
    {
        //Laya Talk in
        if (scenec == 0 || scenec == 2 || scenec == 4 || scenec == 7 || scenec == 11 || scenec == 12 || scenec == 15 || scenec == 16 || scenec == 19)
        {
            vn.Talk_in(1);
        }

        //Laya Talk out
        if (scenec == 3 || scenec == 8 || scenec == 10 || scenec == 13 || scenec == 14 || scenec == 17 || scenec == 18 || scenec == 20)
        {
            vn.Talk_out(1);
        }

        //Mercado Talk in
        if (scenec == 1 || scenec == 8 || scenec == 10 || scenec == 13 || scenec == 14 || scenec == 17 || scenec == 18)
        {
            vn.Talk_in(2);
        }

        //Mercado Talk out
        if (scenec == 0 || scenec == 2 || scenec == 7 || scenec == 11 || scenec == 12 || scenec == 15 || scenec == 16 || scenec == 19)
        {
            vn.Talk_out(2);
        }

        //No Chara
        if (scenec == 20)
        {
            vn.setChara(0);
        }



        //LAYA EXPRESSOINS
        
        //Haaa
        if (scenec == 2)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[9].SetActive(true);
        }

        //Wondering + Sad
        if (scenec == 3 || scenec == 7 || scenec == 10 || scenec == 14 || scenec == 15 || scenec == 18)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[11].SetActive(true);
        }

        //Guilt
        if (scenec == 4 || scenec == 16)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[20].SetActive(true);
        }

        //VeryWorried
        if (scenec == 9 || scenec == 11)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[16].SetActive(true);
        }

        //VeryWorried talking
        if (scenec == 5 || scenec == 6 || scenec == 12)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[19].SetActive(true);
        }

        //Surprised
        if (scenec == 8 || scenec == 17)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[3].SetActive(true);
        }

        //Worried 1
        if (scenec == 18)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[13].SetActive(true);
        }

        //Bittersweet
        if (scenec == 19)
        {
            foreach (GameObject obj in laya) obj.SetActive(false);
            laya[10].SetActive(true);
        }

        //Ha
        if (scenec == 1 || scenec == 4)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[10].SetActive(true);
        }

        //Surprised
        if (scenec == 0 || scenec == 2 || scenec == 3 || scenec == 16)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[20].SetActive(true);
        }

        //Sad
        if (scenec == 5 || scenec == 7 || scenec == 9 || scenec == 11 || scenec == 12 || scenec == 15)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[23].SetActive(true);
        }

        //Sad + Open
        if (scenec == 8 || scenec == 10 || scenec == 14)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[24].SetActive(true);
        }

        //Sad + Assurance
        if (scenec == 13 || scenec == 18)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[25].SetActive(true);
        }

        //Serious
        if (scenec == 17)
        {
            foreach (GameObject obj in mercado) obj.SetActive(false);
            mercado[26].SetActive(true);
        }



        //Illustration
        if (scenec == 16)
        {
            vn.Fade_out(3);
        }

        if (scenec == 17)
        {
            vn.Fade_in(3);
        }

        if (scenec == 21)
        {
            if (end_black_fade == false)
            {
                trans.Black_Fade();
                //trans.WhiteText();
                end_black_fade = true;
            }
        }

        if (scenec == 22)
        {
            if (end_black_fade == true)
            {
                trans.text_obj.SetActive(true);
                if (end_active == true)
                {
                    vn.LoadScenario(Conclusion, false);
                    
                    trans.text_obj.transform.position = new Vector2(0, 0);
                    end_active = false;
                }
                trans.Black_Fade();
                //trans.WhiteText();




                end_black_fade = false;
            }
        }

        

        yield return null;
    }
    bool end_active = false;
    bool end_black_fade = false;


    //CUTSCENES
    IEnumerator Intro()
    {
        vn.DialBox_Hide(false);
        vn.ConvoControls = false;
        vn.text_narrator.text = "";
        trans.white.SetActive(false);
        trans.logo.SetActive(false);

        StartCoroutine(vn.dialogue()); //Convo 0
        vn.convoc++;
        yield return new WaitForSeconds(3);

        aud.music.clip = aud.bgm_tinikling;
        aud.music.loop = false;
        aud.music.Play();

        trans.white.SetActive(true);
        trans.White_Fade();
        trans.WhiteText();
        yield return new WaitForSeconds(1);

        StartCoroutine(vn.dialogue());  //Convo 1
        FadeImage(0);
        yield return new WaitForSeconds(2);
        vn.convoc++;

        StartCoroutine(vn.dialogue());  //Convo 2
        FadeImage(0);
        FadeImage(1);
        yield return new WaitForSeconds(2);
        vn.convoc++;

        StartCoroutine(vn.dialogue());  //Convo 3
        FadeImage(1);
        yield return new WaitForSeconds(3);
        vn.convoc++;

        StartCoroutine(vn.dialogue());  //Convo 4
        yield return new WaitForSeconds(2);
        vn.convoc++;
        trans.WhiteText();
        yield return new WaitForSeconds(1);

        FadeImage(2);
        yield return new WaitForSeconds(1);
        
        FadeImage(3);
        yield return new WaitForSeconds(1);

        FadeImage(4);
        yield return new WaitForSeconds(1);

        FadeImage(2);
        FadeImage(3);
        FadeImage(4);

        yield return new WaitForSeconds(1);

        trans.WhiteText();
        StartCoroutine(vn.dialogue());  //Convo 5 
        FadeImage(5);
        prologue_intro[5].LeanMoveY(prologue_intro[5].transform.position.y+1,5);
        yield return new WaitForSeconds(3);
        vn.convoc++;

        StartCoroutine(vn.dialogue());  //Convo 6
        FadeImage(5);
        FadeImage(6);
        prologue_intro[6].LeanMoveY(prologue_intro[5].transform.position.y + 1, 5);
        yield return new WaitForSeconds(3);
        vn.convoc++;

        StartCoroutine(vn.dialogue());  //Convo 7
        FadeImage(6);
        yield return new WaitForSeconds(4);
        vn.convoc++;

        StartCoroutine(vn.dialogue());  //Convo 8
        yield return new WaitForSeconds(1);
        vn.convoc++;

        trans.WhiteText();
        yield return new WaitForSeconds(1);
        
        trans.text_obj.SetActive(false);
        trans.logo.SetActive(true);
        trans.Logo_Fade();

        yield return new WaitForSeconds(2);
        
        trans.Logo_Fade();
        yield return new WaitForSeconds(0.5f);

        FadeImage(7);
        yield return new WaitForSeconds(1.5f);

        FadeImage(7);
        FadeImage(8);
        yield return new WaitForSeconds(1.5f);

        FadeImage(8);
        FadeImage(9);
        yield return new WaitForSeconds(1f);

        FadeImage(9);
        FadeImage(10);
        yield return new WaitForSeconds(1.5f);

        FadeImage(10);
        yield return new WaitForSeconds(1.5f);

        vn.text_convo.text = "";
        vn.text_chara.text = "";
        trans.Black_Fade();
        trans.White_Fade();

        aud.music.DOFade(0f, 1f);

        yield return new WaitForSeconds(1);
        vn.DialBox_Show(true);

        yield return new WaitForSeconds(1.5f);
        vn.ConvoControls = true;
        vn.LoadScenario(Scene_1, true);
        vn.convoc = 0;
        b_scene1 = true;
        vn.DialogueStart();
        trans.black.SetActive(false); 
        trans.white.SetActive(false);
        trans.logo.SetActive(false);
        trans.text_obj.SetActive(false);

        aud.music.Stop();

        StartCoroutine(BGM_Day());
    }
}
