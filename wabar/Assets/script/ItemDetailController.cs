
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailController : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject explanation_panel;

    [Header("表示UI")]
    [SerializeField] private Image item_image;
    [SerializeField] private TextMeshProUGUI item_name;
    [SerializeField] private TextMeshProUGUI item_explanation;

    [Header("未発見時")]
    [SerializeField] private Sprite unknown_image;

    private void Start()
    {
        explanation_panel.SetActive(false);
    }

    // Prefabのボタンから呼び出す
    public void ShowItem_0(int index)
    {
        ShowItem(0, index);
    }

    public void ShowItem_1(int index)
    {
        ShowItem(1, index);
    }

    public void ShowItem_2(int index)
    {
        ShowItem(2, index);
    }

    // 共通処理
   public void ShowItem(int type, int index)
    {
        explanation_panel.SetActive(true);

        bool discovered = false;
        string name = "";
        string explanation = "";

        switch (type)
        {
            case 0:
                discovered = ItemDataManager.instance.Item_0_number[index];
                name = ItemDataManager.instance.Item_0_name[index];
                explanation = ItemDataManager.instance.Item_0_explanation[index];
                break;

            case 1:
                discovered = ItemDataManager.instance.Item_1_number[index];
                name = ItemDataManager.instance.Item_1_name[index];
                explanation = ItemDataManager.instance.Item_1_explanation[index];
                break;

            case 2:
                discovered = ItemDataManager.instance.Item_2_number[index];
                name = ItemDataManager.instance.Item_2_name[index];
                explanation = ItemDataManager.instance.Item_2_explanation[index];
                break;
        }

        if (discovered)
        {
            string path = $"images/Item/{type}_{index}img";
            Sprite sprite = Resources.Load<Sprite>(path);

            if (sprite != null)
                item_image.sprite = sprite;
            else
                Debug.LogWarning($"画像が見つかりません: Resources/{path}");

            item_name.text = name;
            item_explanation.text = explanation;
        }
        else
        {
            item_image.sprite = unknown_image;
            item_name.text = "？？？";
            item_explanation.text = "まだ発見されていません。";
        }
    }

    public void ClosePanel()
    {
        explanation_panel.SetActive(false);
    }
}
