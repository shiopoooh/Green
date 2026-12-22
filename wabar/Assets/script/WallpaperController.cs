using UnityEngine;
using UnityEngine.UI;

public class WallpaperController : MonoBehaviour
{
    [SerializeField] private Image wallpaperImage;   // 壁紙を表示するImage
    [SerializeField] private Sprite[] wallpapers;    // 0,1,2,3 の順に4枚設定

    private void Start()
    {
        bool[] flags = ItemDataManager.instance.Item_number;

        for (int i = 0; i < flags.Length; i++)
        {
            if (flags[i])
            {
                wallpaperImage.sprite = wallpapers[i];
                Debug.Log("壁紙を " + i + " に変更");
                return;
            }
        }
    }
}