using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ItemDataManager))]
public sealed class ItemDataManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var data = (ItemDataManager)target;
        bool play = Application.isPlaying;
        if (!play && PrefabUtility.IsPartOfPrefabInstance(data))
        {
            EditorGUILayout.HelpBox("全シーン共通のプレハブで設定します。", MessageType.Info);
            if (GUILayout.Button("図鑑とマーカーの設定を開く"))
                Selection.activeObject = AssetDatabase.LoadMainAssetAtPath(GreenTargetBuild.Prefab);
            return;
        }

        serializedObject.Update();
        var files = serializedObject.FindProperty("targetFiles");
        var ids = Enumerable.Range(0, 3).SelectMany(type =>
            data.Names(type).Select((name, i) => (id: $"{type}_{i}", name))).ToList();
        ids.Insert(0, ("", "未割り当て"));
        string[] labels = ids.Select(x => $"{x.id}  {x.name}").ToArray();

        EditorGUILayout.LabelField("MindAR マーカー設定", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(play ? "「テスト」で認識を再現します。発見状態はエディターに保存されます。" :
            "MindArTest にファイルを置いて追加します。左がマーカー名、右が解放する図鑑項目です。番号はファイル内の画像順です。", MessageType.Info);
        for (int f = 0; f < files.arraySize; f++)
        {
            var file = files.GetArrayElementAtIndex(f);
            string name = file.FindPropertyRelative("fileName").stringValue;
            var markers = file.FindPropertyRelative("markers");
            using (new EditorGUILayout.HorizontalScope())
            {
                file.isExpanded = EditorGUILayout.Foldout(file.isExpanded, $"{name} （{markers.arraySize}件）", true);
                if (!play && GUILayout.Button("外す", GUILayout.Width(51)) &&
                    EditorUtility.DisplayDialog(name, "対応設定を外します。元ファイルは残ります。", "外す", "戻る"))
                {
                    files.DeleteArrayElementAtIndex(f);
                    break;
                }
            }
            if (!play)
            {
                int count = GreenTargetBuild.Count(name);
                if (count > 0 && count != markers.arraySize && GUILayout.Button($"{name} を {count} 件に更新"))
                {
                    if (count > markers.arraySize || EditorUtility.DisplayDialog(name, "末尾の余分な設定を削除します。", "更新", "戻る"))
                        Resize(markers, name, count);
                }
            }
            if (!file.isExpanded) continue;
            for (int i = 0; i < markers.arraySize; i++)
            {
                var marker = markers.GetArrayElementAtIndex(i);
                var key = marker.FindPropertyRelative("markerName");
                var item = marker.FindPropertyRelative("itemId");
                using var row = new EditorGUILayout.HorizontalScope();
                GUILayout.Label(i.ToString(), GUILayout.Width(24));
                using (new EditorGUI.DisabledScope(play))
                {
                    key.stringValue = EditorGUILayout.TextField(key.stringValue, GUILayout.MinWidth(50));
                    int index = ids.FindIndex(x => x.id == item.stringValue);
                    int next = EditorGUILayout.Popup(index, labels, GUILayout.MinWidth(75));
                    if (next >= 0 && next != index) item.stringValue = ids[next].id;
                }
                if (play && GUILayout.Button("テスト", GUILayout.Width(56)))
                    FindFirstObjectByType<WebARBridge>().OnMarkerDetected(key.stringValue);
            }
        }
        if (!play)
        {
            foreach (string path in Directory.GetFiles(GreenTargetBuild.Folder).OrderBy(p => p))
            {
                string name = Path.GetFileName(path);
                string extension = Path.GetExtension(name).ToLowerInvariant();
                if (extension != ".mind" && extension != ".target") continue;
                if (data.targetFiles.Any(file => file.fileName == name)) continue;
                int count = GreenTargetBuild.Count(name);
                if (count == 0)
                {
                    EditorGUILayout.HelpBox($"{name} は MindAR v2 形式で読み込めません。", MessageType.Warning);
                    continue;
                }
                if (!GUILayout.Button($"＋ {name} を追加（{count}件）")) continue;
                var file = files.GetArrayElementAtIndex(files.arraySize++);
                file.FindPropertyRelative("fileName").stringValue = name;
                var markers = file.FindPropertyRelative("markers");
                markers.ClearArray();
                Resize(markers, name, count);
                file.isExpanded = true;
            }
        }
        serializedObject.ApplyModifiedProperties();
        string error = GreenTargetBuild.Validate(data);
        if (error != null) EditorGUILayout.HelpBox(error, MessageType.Error);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("図鑑データ", EditorStyles.boldLabel);
        DrawPropertiesExcluding(serializedObject, "m_Script", "targetFiles");
        serializedObject.ApplyModifiedProperties();
    }

    private static void Resize(SerializedProperty markers, string name, int count)
    {
        int first = markers.arraySize;
        markers.arraySize = count;
        for (int i = first; i < count; i++)
        {
            var marker = markers.GetArrayElementAtIndex(i);
            marker.FindPropertyRelative("markerName").stringValue = $"{Path.GetFileNameWithoutExtension(name)}_{i}";
            marker.FindPropertyRelative("itemId").stringValue = "";
        }
    }
}
