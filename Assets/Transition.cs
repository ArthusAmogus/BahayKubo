using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Runtime.InteropServices;

public class Transition : MonoBehaviour
{
    public GameObject black;
    public GameObject white;
    public GameObject logo;
    public GameObject text_obj;
    public TextMeshProUGUI text;

    public string NextScene;
    public string PrevScene;
    public float delay = 0.5f;

    bool White_Faded = false;
    bool Black_Faded = false;
    bool TextIsBlack = false;
    bool Logo = false;


    public void Black_Slide_in()
    {
        black.SetActive(true);
        black.LeanColor(new Color(0, 0, 0, 1), 0);
        black.transform.position = new Vector2(20, 0);
        black.transform.LeanMoveLocal(new Vector2(-2, 0), delay);
    }

    public void Black_Slide_out()
    {
        black.SetActive(true);
        black.LeanColor(new Color(0, 0, 0, 1), 0);
        black.transform.position = new Vector2(0, 0);
        black.transform.LeanMoveLocal(new Vector2(-3200, 0), delay);
    }

    public void White_Slide()
    {
        white.SetActive(true);
        white.LeanColor(new Color(1, 1, 1, 1), 0);
        white.transform.position = new Vector2(20, 0);
        white.transform.LeanMoveLocal(new Vector2(-2, 0), delay);
    }

    //BLACK------------------------------------------------------------------------------------

    public void Black_Fade()
    {
        if (Black_Faded == false)
        {
            StopAllCoroutines();
            StartCoroutine(Black_Fade_in());
            Black_Faded = true;
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(Black_Fade_out());
            Black_Faded = false;
        }
    }

    IEnumerator Black_Fade_in()
    {
        black.transform.position = new Vector2(0, 0);
        black.GetComponent<Renderer>().material.color = new Color(0, 0, 0, 0);
        float a = 0;
        while (a <= 1)
        {
            a = a + 0.09f;
            black.GetComponent<Renderer>().material.color = new Color(0, 0, 0, a);
            yield return new WaitForSeconds(0.01f);
        }
    }

    IEnumerator Black_Fade_out()
    {
        black.GetComponent<Renderer>().material.color = new Color(0, 0, 0, 1);
        float a = 1;
        while (a >= 0)
        {
            a = a - 0.09f;
            black.GetComponent<Renderer>().material.color = new Color(0, 0, 0, a);
            yield return new WaitForSeconds(0.01f);
        }
        black.transform.position = new Vector2(20, 0);
    }

    public void Black_ResetTrans()
    {
        black.transform.position = new Vector2(3200, 0);
        black.GetComponent<Renderer>().material.color = new Color(0, 0, 0, 1);
    }

    //WHITE------------------------------------------------------------------------------------
    public void White_Fade()
    {
        if (White_Faded == false)
        {
            StopAllCoroutines();
            StartCoroutine(White_Fade_in());
            White_Faded = true;
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(White_Fade_out());
            White_Faded = false;
        }
    }

    IEnumerator White_Fade_in()
    {
        white.GetComponent<Renderer>().material.color = new Color(1, 1, 1, 1);
        float a = 0;
        while (a <= 1)
        {
            a = a + 0.09f;
            white.GetComponent<Renderer>().material.color = new Color(1, 1, 1, a);
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator White_Fade_out()
    {
        white.GetComponent<Renderer>().material.color = new Color(1, 1, 1, 1);
        float a = 1;
        while (a >= 0)
        {
            a = a - 0.09f;
            white.GetComponent<Renderer>().material.color = new Color(1, 1, 1, a);
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void WhiteText()
    {
        if (TextIsBlack == false)
        {
            StartCoroutine(nameof(White_In));
            TextIsBlack = true;
        }
        else
        {
            StartCoroutine(nameof(White_Out));
            TextIsBlack = false;
        }
    }

    public IEnumerator White_Out()
    {
        text.color = Color.black;
        float a = 0;
        while (a <= 1)
        {
            a = a + 0.09f;
            text.color = new Color(a, a, a, 1);
            yield return new WaitForSeconds(0.05f);
        }
    }

    public IEnumerator White_In()
    {
        text.color = Color.white;
        float a = 1;
        while (a >= 0)
        {
            a = a - 0.09f;
            text.color = new Color(a, a, a, 1);
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void White_ResetTrans()
    {
        white.transform.position = new Vector2(3200, 0);
        white.GetComponent<Renderer>().material.color = new Color(0, 0, 0, 1);
    }

    public void Logo_Fade()
    {
        if (Logo == false)
        {
            StopAllCoroutines();
            StartCoroutine(Logo_Fade_in());
            Logo = true;
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(Logo_Fade_out());
            Logo = false;
        }
    }

    IEnumerator Logo_Fade_in()
    {
        logo.transform.position = new Vector2(0, 0);
        logo.GetComponent<Renderer>().material.color = new Color(1, 1, 1, 1);
        float a = 0;
        while (a <= 1)
        {
            a = a + 0.09f;
            logo.GetComponent<Renderer>().material.color = new Color(1, 1, 1, a);
            yield return new WaitForSeconds(0.05f);
        }
    }

    IEnumerator Logo_Fade_out()
    {
        logo.transform.position = new Vector2(0, 0);
        logo.GetComponent<Renderer>().material.color = new Color(1, 1, 1, 1);
        float a = 1;
        while (a >= 0)
        {
            a = a - 0.09f;
            logo.GetComponent<Renderer>().material.color = new Color(1, 1, 1, a);
            yield return new WaitForSeconds(0.03f);
        }
    }

    public void ChangeScene(bool next)
    {
        if (next == true)
        {
            SceneManager.LoadScene(NextScene);
        }
        else
        {
            SceneManager.LoadScene(PrevScene);
        }
    }
}
