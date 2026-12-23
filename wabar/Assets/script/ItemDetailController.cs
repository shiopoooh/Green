using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailController : MonoBehaviour
{
    [SerializeField] private GameObject explanation_panel;
    [SerializeField] private Image item_image;
    [SerializeField] private TextMeshProUGUI item_name;
    [SerializeField] private TextMeshProUGUI item_explanation;
    [SerializeField] private Sprite unknown_image;

    private int currentType;
    private int currentIndex;
    private ItemDataManager data;

    private void Start()
    {
        data = ItemDataManager.instance;
        data.Discovered += Refresh;
        ClosePanel();
    }

    private void OnDestroy()
    {
        if (data != null) data.Discovered -= Refresh;
    }

    private void Refresh(int type, int index)
    {
        if (explanation_panel.activeSelf && currentType == type && currentIndex == index)
            ShowItem(type, index);
    }

    public void ShowItem(int type, int index)
    {
        currentType = type;
        currentIndex = index;
        explanation_panel.SetActive(true);
        bool found = data.IsDiscovered(type, index);
        var sprite = found ? Resources.Load<Sprite>($"images/Item/{type}_{index}img") : null;
        item_image.sprite = sprite != null ? sprite : unknown_image;
        item_name.text = found ? data.Names(type)[index] : "？？？";
        item_explanation.text = found ? data.Explanation(type, index) : "まだ発見されていません。";
    }

    public void ClosePanel() => explanation_panel.SetActive(false);
}
