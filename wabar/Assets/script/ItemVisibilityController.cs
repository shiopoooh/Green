using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ItemVisibilityController : MonoBehaviour
{
    [SerializeField] private GameObject lock_image;
    private int itemType;
    private int itemIndex;
    private ItemDataManager data;
    private ItemDetailController detailController;
    private TMP_Text label;

    public void Initialize(int type, int index, ItemDetailController detail)
    {
        itemType = type;
        itemIndex = index;
        detailController = detail;
        data = ItemDataManager.instance;
        label = GetComponentInChildren<TMP_Text>();
        data.Discovered += Refresh;
        Refresh(type, index);
    }

    private void OnDestroy()
    {
        if (data != null) data.Discovered -= Refresh;
    }

    // 1.prefab の Button.onClick に登録済み
    public void OnButtonClick()
    {
        detailController.ShowItem(itemType, itemIndex);
    }

    private void Refresh(int type, int index)
    {
        if (type != itemType || index != itemIndex) return;
        bool found = data.IsDiscovered(type, index);
        lock_image.SetActive(!found);
        label.text = found ? data.Names(type)[index] : "？？？";
    }
}
