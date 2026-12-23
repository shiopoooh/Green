using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemDataManager : MonoBehaviour
{
    [Serializable]
    public class Marker
    {
        public string markerName;
        public string itemId;
    }

    [Serializable]
    public class TargetFile
    {
        public string fileName;
        public Marker[] markers;
    }

    public TargetFile[] targetFiles = Array.Empty<TargetFile>();
    public static ItemDataManager instance;
    public event Action<int, int> Discovered;
    // 一覧シーンを読み込むときだけ引き継ぎ、詳細を開いたら消す。
    public (int type, int index)? PendingDetail { get; set; }

    // 0: 化石、1: 動物、2: 植物、3: 総合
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

    private readonly Dictionary<string, (int type, int index)> byMarker = new();
    private const string SavePrefix = "Green.discovered.";

    public string[] Names(int type) => type switch
    {
        0 => Item_0_name,
        1 => Item_1_name,
        2 => Item_2_name,
        _ => Array.Empty<string>()
    };

    private bool[] Flags(int type) => type switch
    {
        0 => Item_0_number,
        1 => Item_1_number,
        2 => Item_2_number,
        _ => Array.Empty<bool>()
    };

    public string Explanation(int type, int index)
    {
        string[] texts = type switch
        {
            0 => Item_0_explanation,
            1 => Item_1_explanation,
            _ => Item_2_explanation
        };
        return index < texts.Length ? texts[index] : "";
    }

    public bool IsDiscovered(int type, int index) => Flags(type)[index];

    public IEnumerable<Marker> Markers()
    {
        foreach (var file in targetFiles)
            foreach (var marker in file.markers)
                yield return marker;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        Array.Resize(ref Item_0_number, Item_0_name.Length);
        Array.Resize(ref Item_1_number, Item_1_name.Length);
        Array.Resize(ref Item_2_number, Item_2_name.Length);

        var items = new Dictionary<string, (int, int)>();
        for (int type = 0; type < 3; type++)
        {
            for (int index = 0; index < Names(type).Length; index++)
            {
                string id = $"{type}_{index}";
                items.Add(id, (type, index));
                Flags(type)[index] |= PlayerPrefs.GetInt(SavePrefix + id) == 1;
            }
        }

        foreach (var marker in Markers())
        {
            if (items.TryGetValue(marker.itemId, out var item))
                byMarker.Add(marker.markerName, item);
        }
    }

    public void SelectCategory(int type)
    {
        Array.Clear(Item_number, 0, Item_number.Length);
        Item_number[type] = true;
        PendingDetail = null;
    }

    public bool TryDiscover(string markerName, out (int type, int index) item, out string message)
    {
        if (!byMarker.TryGetValue(markerName ?? "", out item))
        {
            message = "このマーカーには図鑑項目が設定されていません。";
            return false;
        }

        var (type, index) = item;
        string itemName = Names(type)[index];
        if (IsDiscovered(type, index))
        {
            message = $"{itemName} は発見済みです";
            return true;
        }

        Flags(type)[index] = true;
        PlayerPrefs.SetInt($"{SavePrefix}{type}_{index}", 1);
        PlayerPrefs.Save();
        Discovered?.Invoke(type, index);
        message = $"{itemName} を図鑑に登録しました！";
        return true;
    }
}
