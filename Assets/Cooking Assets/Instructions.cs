using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using TMPro;

public class Instructions : MonoBehaviour
{
    [SerializeField] private GameObject laya;
    [SerializeField] private GameObject dialog;
    [SerializeField] private TextMeshProUGUI text;
    private string instruct = "Laya: First, I need to chop these ingredients and put them on the pan.";
    public AudioManager a;

    float pos;
    bool active = true;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Laya_in());
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    IEnumerator Laya_in()
    {
        pos = laya.transform.position.x;
        laya.transform.LeanMoveX(pos + 5, 1).setEaseInOutQuart();

        yield return new WaitForSeconds(0.3f);

        a.sfx.clip = a.sfx_paper;
        a.sfx.Play();

        pos = dialog.transform.position.y;
        dialog.transform.LeanMoveY(pos + 4, 1).setEaseInOutQuart().setOnComplete(() => {
            StartCoroutine(dialogue());
            active = true;
        });

        yield return new WaitForSeconds(5);

        a.sfx.clip = a.sfx_paper;
        a.sfx.Play();

        pos = dialog.transform.position.y;
        dialog.transform.LeanMoveY(pos - 4, 1).setEaseInOutQuart();
        yield return new WaitForSeconds(0.3f);

        pos = laya.transform.position.x;
        laya.transform.LeanMoveX(pos - 5, 1).setEaseInOutQuart().setOnComplete(() => {
            active = true;
        });
    }

    IEnumerator dialogue()
    {
        text.text = "";
        a.dialogue.clip = a.sfx_dialogue;
        foreach
            (char chars in instruct)
        {
            text.text += chars;
            if (!a.dialogue.isPlaying)
            {
                a.dialogue.Play();
            }
            yield return new WaitForSeconds(0.02f);
        }
    }
}
