using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    [Header("Default Window Size")]
    public int DefaultX = 1280;
    public int DefaultY = 720;

    [Header("Full Screen Mode Hotkey")]
    public KeyCode FullScreenKey = KeyCode.F11;


    private int lastScreenWidth;
    private int lastScreenHeight;
    private bool isFullScreen = false;

    // Start is called before the first frame update
    void Start()
    {
        Screen.SetResolution(DefaultX, DefaultY, FullScreenMode.Windowed);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(FullScreenKey)) //use hotkey to toggle full screen mode
        {
            HotKeyToggleFullScreen();
        }

        if (Screen.fullScreenMode == FullScreenMode.Windowed)
        {
            if (Input.GetMouseButtonUp(0)) //check if the left mouse button is released
            {
                MannualToggleFullScreen();
                
            }
        }

    }

    void HotKeyToggleFullScreen()
    {
        if (Screen.fullScreen)
        {
            Screen.SetResolution(DefaultX, DefaultY, FullScreenMode.Windowed);
        }
        else
        {
            Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
        }
    }

    void MannualToggleFullScreen()
    {
        if (Screen.fullScreenMode == FullScreenMode.Windowed)
        {
            if (Screen.width != DefaultX || Screen.height != DefaultY)
            {
                Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
            }
        }
        
    }
}
