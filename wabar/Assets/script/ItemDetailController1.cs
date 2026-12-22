using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemDetailController1 : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void Item_0_button()
    {
        SetItemNumber(0);
    }

    public void Item_1_button()
    {
        SetItemNumber(1);
    }

    public void Item_2_button()
    {
        SetItemNumber(2);
    }

    public void Item_3_button()
    {
        SetItemNumber(3);
    }

    private void SetItemNumber(int index)
    {
        for (int i = 0; i < ItemDataManager.instance.Item_number.Length; i++)
        {
            ItemDataManager.instance.Item_number[i] = false;
        }

        ItemDataManager.instance.Item_number[index] = true;

        Debug.Log("選択番号：" + index);

        for (int i = 0; i < ItemDataManager.instance.Item_number.Length; i++)
        {
            Debug.Log("Item_number[" + i + "] = " +
                ItemDataManager.instance.Item_number[i]);
        }

        SceneManager.LoadScene(sceneName);
    }
}