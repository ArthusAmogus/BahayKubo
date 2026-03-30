using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenWindow : MonoBehaviour
{
    private void Start()
    {
        Screen.SetResolution(1680, 1050, FullScreenMode.MaximizedWindow);
    }
}
