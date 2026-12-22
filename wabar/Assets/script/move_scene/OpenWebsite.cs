using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class OpenWebsite : MonoBehaviour
{
    // 開きたいWebサイトのURL
    [SerializeField]
    private string websiteURL = "https://www.google.com";

    // Webサイトを開く
    public void OpenURL()
    {
        Application.OpenURL(websiteURL);
    }
}