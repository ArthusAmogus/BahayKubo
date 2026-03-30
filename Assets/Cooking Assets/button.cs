using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class button : MonoBehaviour
{
    [SerializeField] private GameObject steps;
    bool active = true;
    float pos;

    private void OnMouseOver()
    {
        if (active==true)
        {
            StartCoroutine(DoIt());
        }
    }

    private IEnumerator DoIt()
    {
        active = false;

        pos = steps.transform.position.x;
        steps.transform.LeanMoveX(pos - 6.5f, 1).setEaseOutBounce();

        yield return new WaitForSeconds(5);

        pos = steps.transform.position.x;
        steps.transform.LeanMoveX(pos + 6.5f, 1).setEaseInOutQuart();

        active = true;
    }
}
