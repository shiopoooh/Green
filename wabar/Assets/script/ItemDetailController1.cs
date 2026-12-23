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
        ItemDataManager.instance.SelectCategory(index);
        SceneManager.LoadScene(sceneName);
    }
}