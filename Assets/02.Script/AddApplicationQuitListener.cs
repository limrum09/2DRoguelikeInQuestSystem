using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddApplicationQuitListener : MonoBehaviour
{
    private void Awake()
    {
        GameObject listenerObject = new GameObject("ApplicationQuitListener");
        listenerObject.AddComponent<ApplicationQuitListener>();
        DontDestroyOnLoad(listenerObject);
    }
}
