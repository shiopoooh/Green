using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 図鑑1件分のデータ。管理番号は「種類番号_図鑑番号」（例：0_1）。
/// </summary>
[Serializable]
public class ItemDataManager: MonoBehaviour
{
    public static ItemDataManager instance = null;

    public bool[] Item_number;
    public bool[] Item_0_number;
    public bool[] Item_1_number;
    public bool[] Item_2_number;


    public string[] Item_0_name;
    public string[] Item_1_name; 
    public string[] Item_2_name; 

    public string[] Item_0_explanation;
    public string[] Item_1_explanation;
    public string[] Item_2_explanation;

    private void Awake()
    {
        // すでに存在している場合は重複を防ぐ
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // シーン移動後もオブジェクトを保持
        DontDestroyOnLoad(gameObject);
    }


}