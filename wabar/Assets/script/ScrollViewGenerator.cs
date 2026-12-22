
using UnityEngine;

public class ScrollViewGenerator : MonoBehaviour
{
    [SerializeField]private ItemDetailController detailController;


    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform content;

    private void Start()
    {
        if (ItemDataManager.instance.Item_number[0])
        {
            Item_0_Generate();
        }
        else if (ItemDataManager.instance.Item_number[1])
        {
            Item_1_Generate();
        }
        else if (ItemDataManager.instance.Item_number[2])
        {
            Item_2_Generate();
        }
        else if (ItemDataManager.instance.Item_number[3])
        {
            Item_0_Generate();
            Item_1_Generate();
            Item_2_Generate();
        }
    }

    private void CreateItem(int type, int index, string itemName)
    {
        GameObject obj = Instantiate(prefab, content);

        // TextMeshProの文字を変更
        TMPro.TextMeshProUGUI text =
            obj.GetComponentInChildren<TMPro.TextMeshProUGUI>();

        text.text = itemName;

        // オブジェクト名を変更
        obj.name = itemName;

        // 発見状態を設定
        ItemVisibilityController controller =
            obj.GetComponent<ItemVisibilityController>();

        controller.Initialize(type, index);
    }

    private void Item_0_Generate()
    {
        for (int i = 0; i < ItemDataManager.instance.Item_0_number.Length; i++)
        {
            CreateItem(0, i, ItemDataManager.instance.Item_0_name[i]);
        }
    }

    private void Item_1_Generate()
    {
        for (int i = 0; i < ItemDataManager.instance.Item_1_number.Length; i++)
        {
            CreateItem(1, i, ItemDataManager.instance.Item_1_name[i]);
        }
    }

    private void Item_2_Generate()
    {
        for (int i = 0; i < ItemDataManager.instance.Item_2_number.Length; i++)
        {
            CreateItem(2, i, ItemDataManager.instance.Item_2_name[i]);
        }
    }
}
