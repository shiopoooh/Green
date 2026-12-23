using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class back_scene_button : MonoBehaviour
{
    // Start is called before the first frame update
    private void Start()
    {
        
    }

    // Update is called once per frame

// 設定ボタンがクリックされたときに呼び出されるメソッド
    public void OnMouseDown()
    {
        // 現在のシーン名を保存する。
        Scene_Controller.CurrentSceneName();
    }

// 戻るがクリックされたときに呼び出されるメソッド
    public void BackToBeforeScene()
    {
        // 直前のシーンに遷移する。
        Scene_Controller.BackToBeforeScene();
    }
}
