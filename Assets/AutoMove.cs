using System.Collections;
using UnityEngine;
using System.Threading;

public class AutoMove : MonoBehaviour
{
    //Initial
    public GameObject pos;


    //Direction
    [SerializeField] private bool isUp = true;
    [SerializeField] private bool isRight = true;
    [SerializeField] private bool isBig = true;


    //Movement Trigger
    public bool yMovement;
    public bool xMovement;
    public bool scaleMovement;
    public bool Active = true;

    //Loop
    public bool loopX;
    public bool loopY;
    public bool spawned = false;


    //Speed
    public float speed_up;
    public float speed_down;
    public float speed_left;
    public float speed_right;
    public float speed_big;
    public float speed_small;


    //Limit
    public float limit_up;
    public float limit_down;
    public float limit_left;
    public float limit_right;
    public float limit_big;
    public float limit_small;



    void Update()
    {
        //Initial
        float posx = pos.transform.position.x;
        float posy = pos.transform.position.y;
        float scalex = pos.transform.localScale.x;
        float scaley = pos.transform.localScale.y;



        if (Active == true)
        {

            //Movement for X
            if (xMovement == true)
            {
                if (isRight == true)
                {
                    pos.transform.position = new Vector2(posx + speed_right, posy);
                    if (posy <= limit_right)
                    {
                        isRight = false;
                    }
                }
                if (isRight == false)
                {
                    pos.transform.position = new Vector2(posx - speed_left, posy);
                    if (posy >= limit_left)
                    {
                        isRight = true;
                    }
                }
            }

            //Movement for Y
            if (yMovement == true)
            {
                if (isUp == true)
                {
                    pos.transform.position = new Vector2(posx, posy - speed_up);
                    if (posy <= limit_down)
                    {
                        if (loopY == true)
                        {
                            //Loop
                            
                            if (spawned == false)
                            {
                                Instantiate(pos, new Vector2(posx, posy + 20), Quaternion.Euler(0, 0, 90));
                                spawned = true;
                                pos.SetActive(false);
                            }


                        }
                        else
                        {
                            isUp = false;
                        }
                    }
                }

                if (isUp == false)
                {
                    pos.transform.position = new Vector2(posx, posy + speed_down);
                    if (posy >= limit_up)
                    {
                        isUp = true;
                    }
                }
            }

            //Movement for scale
            if (scaleMovement == true)
            {
                if (isBig == true)
                {
                    pos.transform.localScale = new Vector2(scalex - speed_big, scaley - speed_big);
                    if (scalex <= limit_big)
                    {
                        isBig = false;
                    }
                }
                if (isBig == false)
                {
                    pos.transform.localScale = new Vector2(scalex + speed_small, scaley + speed_small);
                    if (scaley >= limit_small)
                    {
                        isBig = true;
                    }
                }
            }

            
        }
    }
}