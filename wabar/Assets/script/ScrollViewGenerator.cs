using UnityEngine;

[RequireComponent(typeof(ItemDetailController))]
public class ScrollViewGenerator : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform content;

    private void Start()
    {
        var data = ItemDataManager.instance;
        var detail = GetComponent<ItemDetailController>();
        for (int type = 0; type < 3; type++)
        {
            if (!data.Item_number[type] && !data.Item_number[3]) continue;
            for (int index = 0; index < data.Names(type).Length; index++)
            {
                var row = Instantiate(prefab, content);
                row.name = $"{type}_{index}";
                row.GetComponent<ItemVisibilityController>().Initialize(type, index, detail);
            }
        }
    }
}
