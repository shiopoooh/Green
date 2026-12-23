using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Scripting;

public sealed class WebARBridge : MonoBehaviour
{
    [System.Serializable]
    public sealed class MarkerDetectedEvent : UnityEvent<string> { }

    [System.Serializable]
    private class ScanRequest
    {
        public string receiver;
        public string[] names;
    }

    [SerializeField] private MarkerDetectedEvent onMarkerDetected = new();
    public MarkerDetectedEvent OnMarkerDetectedEvent => onMarkerDetected;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void StartWebAR_Internal(string request);
    [DllImport("__Internal")] private static extern void WebARResult_Internal(string message);
#endif

    public void StartWebAR()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        var data = ItemDataManager.instance;
        StartWebAR_Internal(JsonUtility.ToJson(new ScanRequest
        {
            receiver = gameObject.name,
            names = data == null ? new string[0] : data.Markers().Select(m => m.markerName).ToArray()
        }));
#else
        Debug.Log("カメラはWebビルドで使用できます。再生中は ItemDataManeger の「テスト」で認識を試せます。");
#endif
    }

    [Preserve]
    public void OnMarkerDetected(string markerName)
    {
        var data = ItemDataManager.instance;
        if (data != null)
        {
            if (data.TryDiscover(markerName, out var item, out var message))
                ItemDetailController.OpenFromMarker(item.type, item.index);
#if UNITY_WEBGL && !UNITY_EDITOR
            WebARResult_Internal(message);
#else
            Debug.Log(message);
#endif
        }
        onMarkerDetected.Invoke(markerName);
    }
}
