using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// 元ファイルは変更せず、Web ビルドにだけ全マーカーをまとめたファイルを入れる。
public sealed class GreenTargetBuild : BuildPlayerProcessor
{
    public const string Prefab = "Assets/prefab/ItemDataManeger.prefab";
    public const string Folder = "Assets/WebGLTemplates/MindArTest";
    private const string Libraries = "Assets/WebGLTemplates/WebARStamp/Libraries/";

    // MindAR v2 の MessagePack { v: 2, dataList: [...] }。配列の要素は再エンコードしない。
    private static readonly byte[] Prefix =
        { 0x82, 0xa1, (byte)'v', 2, 0xa8, 100, 97, 116, 97, 76, 105, 115, 116 };

    private static int ReadHeader(Stream input)
    {
        foreach (byte b in Prefix)
            if (input.ReadByte() != b) return 0;

        int tag = input.ReadByte();
        if (tag >= 0x90 && tag <= 0x9f) return tag - 0x90;
        if (tag != 0xdc) return 0;
        int high = input.ReadByte(), low = input.ReadByte();
        return high < 0 || low < 0 ? 0 : high * 256 + low;
    }

    public static int Count(string fileName)
    {
        var path = Path.Combine(Folder, fileName);
        if (Path.GetFileName(fileName) != fileName || !File.Exists(path)) return 0;
        using var input = File.OpenRead(path);
        return ReadHeader(input);
    }

    public static string Validate(ItemDataManager data)
    {
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new HashSet<string>();
        var ids = new HashSet<string>();
        for (int type = 0; type < 3; type++)
            for (int i = 0; i < data.Names(type).Length; i++)
                ids.Add($"{type}_{i}");

        foreach (var file in data.targetFiles)
        {
            if (!files.Add(file.fileName)) return $"ファイルが重複しています。{file.fileName}";
            int count = Count(file.fileName);
            if (count == 0) return $"MindAR v2 ファイルを確認してください。{file.fileName}";
            if (count != file.markers.Length) return $"{file.fileName} の件数を更新してください。";
            foreach (var marker in file.markers)
            {
                if (string.IsNullOrWhiteSpace(marker.markerName)) return "マーカー名を入力してください。";
                if (!names.Add(marker.markerName)) return $"マーカー名が重複しています。{marker.markerName}";
                if (!string.IsNullOrEmpty(marker.itemId) && !ids.Contains(marker.itemId))
                    return $"{marker.markerName} の図鑑項目を選び直してください。";
            }
        }
        if (names.Count == 0 || names.Count > ushort.MaxValue) return "マーカー数は1～65535件です。";
        return null;
    }

    public static void Merge(ItemDataManager data, string outputPath)
    {
        string error = Validate(data);
        if (error != null) throw new BuildFailedException($"{Prefab} を確認してください。{error}");
        int total = data.Markers().Count();
        using var output = File.Create(outputPath);
        output.Write(Prefix, 0, Prefix.Length);
        output.WriteByte(0xdc);
        output.WriteByte((byte)(total >> 8));
        output.WriteByte((byte)(total & 255));
        foreach (var file in data.targetFiles)
        {
            using var input = File.OpenRead(Path.Combine(Folder, file.fileName));
            ReadHeader(input);
            input.CopyTo(output);
        }
    }

    public override void PrepareForBuild(BuildPlayerContext context)
    {
        if (context.BuildPlayerOptions.target != BuildTarget.WebGL ||
            PlayerSettings.WebGL.template != "PROJECT:Green") return;

        var data = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab).GetComponent<ItemDataManager>();
        const string output = "Library/GreenTargets.mind";
        Merge(data, output);
        context.AddAdditionalPathToStreamingAssets(output, "GreenTargets.mind");
        // ブラウザー側で展開できる場合は圧縮版だけを取得する。
        using (var input = File.OpenRead(output))
        using (var file = File.Create(output + ".gz"))
        using (var gzip = new GZipStream(file, System.IO.Compression.CompressionLevel.Optimal))
            input.CopyTo(gzip);
        context.AddAdditionalPathToStreamingAssets(output + ".gz", "GreenTargets.mind.gz");
        foreach (string script in new[] { "aframe.min.js", "mindar-image-aframe.prod.js" })
            context.AddAdditionalPathToStreamingAssets(Libraries + script, script);
    }
}
