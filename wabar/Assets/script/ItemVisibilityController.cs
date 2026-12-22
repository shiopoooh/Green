
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ItemVisibilityController : MonoBehaviour
{
    [SerializeField] private GameObject lock_image;

    private int itemType;
    private int itemIndex;

    // 詳細画面の管理スクリプト
    private ItemDetailController detailController;

    public void Initialize(int type, int index)
    {
        itemType = type;
        itemIndex = index;

        UpdateVisibility();
    }

    private void Start()
    {
        // 非アクティブなオブジェクトも検索対象に含める
        detailController = FindFirstObjectByType<ItemDetailController>(FindObjectsInactive.Include);

        GetComponent<Button>().onClick.AddListener(OnButtonClick);
    }

    public void OnButtonClick()
    {
        if (detailController != null)
        {
            detailController.ShowItem(itemType, itemIndex);
        }
        else
        {
            Debug.LogError("ItemDetailControllerが見つかりません！");
        }
    }

    private void UpdateVisibility()
    {
        bool discovered = false;

        switch (itemType)
        {
            case 0:
                discovered = ItemDataManager.instance.Item_0_number[itemIndex];
                break;

            case 1:
                discovered = ItemDataManager.instance.Item_1_number[itemIndex];
                break;

            case 2:
                discovered = ItemDataManager.instance.Item_2_number[itemIndex];
                break;
        }

        lock_image.SetActive(!discovered);
    }
}
