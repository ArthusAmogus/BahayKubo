using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VNManager : MonoBehaviour
{
    [Header("Convo Processor")]
    [SerializeField] private string[] convo;
    [SerializeField] private string[] chara;

    [Header("Objects")]
    public GameObject[] cast;
    public GameObject[] bg;
    public GameObject[] component;
    public AudioManager a;

    [Header("Dialogue Text")]
    public TextMeshProUGUI text_chara;
    public TextMeshProUGUI text_convo;
    public TextMeshProUGUI text_narrator;
    public bool Corountine = false;
    public float TextSpeed = 0.02f;

    [Header("Counters")]
    public int charac = 0;
    public int convoc = 0;
    public int convomax = 0;

    [Header("Sprite Animation Setup")]
    public bool[] Left_Visible;
    public bool[] Right_Visible;
    public bool[] Talking;
    public bool[] Flipped;
    public bool[] Faded_Bg;
    public bool[] Faded_Compo;
    public bool[] Show_Compo;
    public bool ConvoControls = true;


    [Header("Set Charcter Positions")]
    public float Left_Outside;
    public float Left_Inside;
    public float Right_Inside;
    public float Right_Outside;
    public float[] Height;


    [Header("Position")]
    [SerializeField] private float posx;
    [SerializeField] private float posy;

    [Header("Debug")]
    public bool SaveTextDelay = true;

    [Header("Others")]
    public GameObject[] dial_comp;



    //METHODS

    //Load Scene
    public void LoadScenario(String[] convoref, bool replace)
    {
        if (replace == true)
        {
            Array.Resize(ref convo, convoref.Length);
            Array.Copy(convoref, 0, convo, convo.Length - convoref.Length, convoref.Length);
        }
        else
        {
            int convoLength = convo.Length + convoref.Length;
            Array.Resize(ref convo, convoLength);
            Array.Copy(convoref, 0, convo, convo.Length - convoref.Length, convoref.Length);
        }

        Left_Visible = new bool[cast.Length];
        Right_Visible = new bool[cast.Length];
        Talking = new bool[cast.Length];
        Flipped = new bool[cast.Length];
        Faded_Bg = new bool[bg.Length];
        Faded_Compo = new bool[component.Length];
        Show_Compo = new bool[component.Length];

        Array.Fill(Flipped, false);
        Array.Fill(Talking, true);
        Array.Fill(Right_Visible, false);
        Array.Fill(Left_Visible, false);
        Array.Fill(Faded_Bg, false);
        Array.Fill(Faded_Compo, false);
        Array.Fill(Show_Compo, true);
    }

    //Set Character
    public void setChara(int num)
    {
        charac = num;
        text_chara.text = chara[charac];
        //Debug.Log(chara[charac] + " displayed");
    }

    //Text Animation
    public void DialogueStart()
    {
        StartCoroutine(nameof(dialogue));
        text_chara.text = chara[charac];
    }

    public IEnumerator dialogue()
    {
        Corountine = true;
        text_convo.text = "";
        text_narrator.text = "";
        a.dialogue.clip = a.sfx_dialogue;
        foreach 
            (char chars in convo[convoc]) 
        {
            text_convo.text += chars;
            text_narrator.text += chars;
            if (!a.dialogue.isPlaying)
            {
                a.dialogue.Play();
            }
            yield return new WaitForSeconds(TextSpeed);
        }
        Corountine = false;
    }



    //Button Methods
    public void Next()
    {
        if (convoc < convo.Length-1)
        {
            if (Corountine == false)
            {
                convoc++;
                StopCoroutine(nameof(dialogue));
                if (SaveTextDelay == true)
                {

                    if (convoc > convomax)
                    {
                        convomax++;
                        StartCoroutine(nameof(dialogue));
                        text_chara.text = chara[charac];
                    }
                    else
                    {
                        text_convo.text = convo[convoc];
                        text_narrator.text = convo[convoc];
                        text_chara.text = chara[charac];
                    }
                }
                else
                {
                    StopCoroutine(nameof(dialogue));
                    StartCoroutine(nameof(dialogue));
                    text_chara.text = chara[charac];
                }
                Debug.Log("Convo: " + convoc);
            }
            else
            {
                StopCoroutine(nameof(dialogue));
                text_convo.text = "";
                text_convo.text = convo[convoc];
                text_narrator.text = "";
                text_narrator.text = convo[convoc];
                Corountine = false;
            }
        }
    }

    public void Back()
    {
        if (convoc > 0)
        {
            convoc--;
            if (SaveTextDelay == true)
            {
                StopCoroutine(nameof(dialogue));
                text_convo.text = convo[convoc];
                text_narrator.text = convo[convoc];
                text_chara.text = chara[charac];
            }
            else
            {
                StopCoroutine(nameof(dialogue));
                StartCoroutine(nameof(dialogue));
                text_chara.text = chara[charac];
            }
            Debug.Log("Convo: " + convoc);
        }
    }



    //ANIMATION
    void StopAnimation()
    {
        LeanTween.cancelAll();
    }

    public void GoTo(int num, float pos, float time)
    {
        cast[num].LeanMoveLocalX(pos, time).setEaseInOutQuart();
    }

    public void Left_Appear(int num)
    {
        if (Left_Visible[num] == false)
        {
            cast[num].transform.position = new Vector2(Left_Outside, Height[num]);
            cast[num].transform.LeanMoveLocal(new Vector2(Left_Inside, Height[num]), 1).setEaseInOutQuart();
            Left_Visible[num] = true;
        }
    }

    public void Left_Disappear(int num)
    {
        if (Left_Visible[num] == true)
        {
            cast[num].transform.position = new Vector2(Left_Inside, Height[num]);
            cast[num].transform.LeanMoveLocal(new Vector2(Left_Outside, Height[num]), 1).setEaseInOutQuart();
            Left_Visible[num] = false;
        }
    }

    public void Right_Appear(int num)
    {
        if (Right_Visible[num] == false)
        {
            cast[num].transform.position = new Vector2(Right_Outside, Height[num]);
            cast[num].transform.LeanMoveLocal(new Vector2(Right_Inside, Height[num]), 1).setEaseInOutQuart();
            Right_Visible[num] = true;
        }
    }

    public void Right_Disappear(int num)
    {
        if (Right_Visible[num] == true)
        {
            cast[num].transform.position = new Vector2(Right_Inside, Height[num]);
            cast[num].transform.LeanMoveLocal(new Vector2(Right_Outside, Height[num]), 1).setEaseInOutQuart();
            Right_Visible[num] = false;
        }
    }

    public void SwitchPlace(int num)
    {
        posx = cast[num].transform.position.x;

        if (posx>0)
        {
            cast[num].transform.position = new Vector2(Right_Inside, Height[num]);
            cast[num].transform.LeanMoveLocal(new Vector2(Left_Inside, Height[num]), 1).setEaseInOutQuart();
            Right_Visible[num] = false;
            Left_Visible[num] = true;
        }
        else
        {
            cast[num].transform.position = new Vector2(Left_Inside, Height[num]);
            cast[num].transform.LeanMoveLocal(new Vector2(Right_Inside, Height[num]), 1).setEaseInOutQuart();
            Right_Visible[num] = true;
            Left_Visible[num] = false;
        }
    }

    public void Left_Run(int num)
    {
        cast[num].transform.LeanMoveLocal(new Vector2(Left_Outside, Height[num]), 1).setEaseInOutQuart();
        Right_Visible[num] = false;
        Left_Visible[num] = false;
    }

    public void Right_Run(int num)
    {
        cast[num].transform.LeanMoveLocal(new Vector2(Right_Outside, Height[num]), 1).setEaseInOutQuart();
        Right_Visible[num] = false;
        Left_Visible[num] = false;
    }

    public void Talk_in(int num) 
    {
        if (Talking[num] == false)
        {
            for (int i = 0; i < chara.Length; i++)
            {
                Talk_out(i);
            }
            cast[num].LeanScale(new Vector2(1 + 0.01f, 1 + 0.01f), 0.1f);
            cast[num].LeanColor(new Color(1, 1, 1, 1), 0.1f);
            Talking[num] = true;
        }
    }

    public void Talk_out(int num)
    {
        if (Talking[num] == true)
        {
            cast[num].LeanScale(new Vector2(1 - 0.01f, 1 - 0.01f), 0.1f);
            cast[num].LeanColor(new Color(0.5f, 0.5f, 0.5f, 1), 0.1f);
            Talking[num] = false;
        }
    }

    public void Fade_out(int num)
    {
        if (Faded_Bg[num] == false)
        {
            bg[num].LeanColor(new Color(1, 1, 1, 0), 0.3f);
            Faded_Bg[num] = true;
        }
    }

    public void Fade_in(int num)
    {
        if (Faded_Bg[num] == true)
        {
            bg[num].LeanColor(new Color(1, 1, 1, 1), 0.3f);
            Faded_Bg[num] = false;
        }
    }

    public void Flip_Right(int num)
    {
        if (Flipped[num] == false)
        {
            cast[num].LeanRotateY(180, 1).setEaseOutQuart();
            Flipped[num] = true;
        }
    }

    public void Flip_Left(int num)
    {
        if (Flipped[num] == true)
        {
            cast[num].LeanRotateY(0, 1).setEaseOutQuart();
            Flipped[num] = false;
        }
    }

    public void Jump(int num)
    {
        
    }

    public void DialBox_Show(bool transition)
    {
        a.sfx.clip = a.sfx_paper;
        a.sfx.Play();

        int delay;
        if (transition == true)
        {
            delay = 1;
        }
        else
        {
            delay = 0;
        }

        //Dialogue
        if (Show_Compo[2] == false)
        {
            posx = component[2].transform.position.x;
            component[2].transform.LeanMoveLocal(new Vector2(posx, 0), delay).setEaseInOutQuart();
            component[2].LeanScale(new Vector2(108, 108), delay).setEaseInOutQuart();
            Show_Compo[2] = true;
        }

        //Characters
        if (Show_Compo[1] == false)
        {
            posx = component[1].transform.position.x;
            component[1].transform.LeanMoveLocal(new Vector2(posx, -20), delay).setEaseInOutQuart();
            component[1].LeanScale(new Vector2(160, 160), delay).setEaseInOutQuart();
            Show_Compo[1] = true;
        }

        //Background
        if (Show_Compo[0] == false)
        {
            posx = component[0].transform.position.x;
            component[0].transform.LeanMoveLocal(new Vector2(posx, -65), delay).setEaseInOutQuart();
            component[0].LeanScale(new Vector2(100, 100), delay).setEaseInOutQuart();
            Show_Compo[0] = true;
        }
        ConvoControls = true;
    }

    public void DialBox_Hide(bool transition)
    {
        a.sfx.clip = a.sfx_paper;
        a.sfx.Play();

        int delay;
        if (transition == true)
        {
            delay = 1;
        }
        else
        {
            delay = 0;
        }

        //Dialogue
        if (Show_Compo[2] == true)
        {
            posx = component[2].transform.position.x;
            component[2].transform.LeanMoveLocal(new Vector2(posx, -375), delay).setEaseInOutQuart();
            component[2].LeanScale(new Vector2(182, 182), delay).setEaseInOutQuart();
            Show_Compo[2] = false;
        }

        //Characters
        if (Show_Compo[1] == true)
        {
            posx = component[1].transform.position.x;
            component[1].transform.LeanMoveLocal(new Vector2(posx, -300), delay).setEaseInOutQuart();
            component[1].LeanScale(new Vector2(220, 220), delay).setEaseInOutQuart();
            Show_Compo[1] = false;
        }

        //Background
        if (Show_Compo[0] == true)
        {
            posx = component[0].transform.position.x;
            component[0].transform.LeanMoveLocal(new Vector2(posx, -270), delay).setEaseInOutQuart();
            component[0].LeanScale(new Vector2(120, 120), delay).setEaseInOutQuart();
            Show_Compo[0] = false;
        }
        ConvoControls = false;
    }


    //Key Controls
    int hide = 0;
    int refhide = 0;
    public GameObject button;
    void Update()
    {
        if (ConvoControls == true)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                BackButton();
            }

            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                NextButton();
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                NextButton();
            }
        }

        //Zoom
        if (Show_Compo[2] == true)
        {
            hide = 1;
        }
        else
        {
            hide = 0;
        }

        if (hide != refhide)
        {
            if (hide == 1)
            {
                button.transform.LeanMoveLocal(new Vector2(1350, 725), 1).setEaseInOutQuart();
            }
            else
            {
                button.transform.LeanMoveLocal(new Vector2(1200, 725), 1).setEaseInOutQuart();
            }
            refhide = hide;
        }


    }

    public void Home()
    {
        component[0].LeanAlpha(0, 1);
        component[1].LeanAlpha(0, 1);
        component[2].LeanAlpha(0, 1);
        component[3].LeanAlpha(0, 1).setOnComplete(() =>
        {
            SceneManager.LoadScene("MainMenu");
        });
    }


    public bool fastforward = false;
    public bool fastforward_toggle = false;
    public void FastForward()
    {
        if (fastforward_toggle == false)
        {
            fastforward = true;
            Corountine = true;
            ConvoControls = false;
            StartCoroutine(C_FastForward());
            fastforward_toggle = true;
        }
        else
        {
            ConvoControls = true;
            fastforward = false;
            fastforward_toggle = false;
        }
    }

    IEnumerator C_FastForward()
    {
        while(fastforward==true)
        {
            convoc++;
            StartCoroutine(dialogue());
            while(Corountine==true)
                yield return null;
            yield return new WaitForSeconds(1);
        }
    }

    public void NextButton()
    {
        a.sfx.clip = a.sfx_click;
        a.sfx.Play();
        Next();
    }

    public void BackButton()
    {
        a.sfx.clip = a.sfx_click;
        a.sfx.Play();
        Back();
    }

    public void ZoomButton()
    {

    }
}

