using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemDetailController : MonoBehaviour
{
    private const string DetailScene = "home_dic 1";
    [SerializeField] private GameObject explanation_panel;
    [SerializeField] private Image item_image;
    [SerializeField] private TextMeshProUGUI item_name;
    [SerializeField] private TextMeshProUGUI item_explanation;
    [SerializeField] private Sprite unknown_image;

    private ItemDataManager data;

    public static void OpenFromMarker(int type, int index)
    {
        var manager = ItemDataManager.instance;
        if (SceneManager.GetActiveScene().name == DetailScene)
        {
            // 同じ種類または「そうごう」を表示中ならスクロール位置を保つ。
            if (manager.Item_number[type] || manager.Item_number[3])
            {
                FindFirstObjectByType<ItemDetailController>().ShowItem(type, index);
                return;
            }
        }
        else
        {
            Scene_Controller.CurrentSceneName();
        }

        manager.SelectCategory(type);
        manager.PendingDetail = (type, index);
        SceneManager.LoadScene(DetailScene);
    }

    private void Start()
    {
        data = ItemDataManager.instance;
        if (data.PendingDetail is { } item)
        {
            data.PendingDetail = null;
            ShowItem(item.type, item.index);
        }
        else ClosePanel();
    }

    public void ShowItem(int type, int index)
    {
        explanation_panel.SetActive(true);
        bool found = data.IsDiscovered(type, index);
        var sprite = found ? Resources.Load<Sprite>($"images/Item/{type}_{index}img") : null;
        item_image.sprite = sprite != null ? sprite : unknown_image;
        item_name.text = found ? data.Names(type)[index] : "？？？";
        item_explanation.text = found ? data.Explanation(type, index) : "まだ発見されていません。";
    }

    public void ClosePanel() => explanation_panel.SetActive(false);
}
