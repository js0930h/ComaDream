using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class SplinterDB : MonoBehaviour
{
    public Dictionary<string, SplinterData> data = new Dictionary<string, SplinterData>();

    void Awake()
    {
        LoadCSV();
    }

    void LoadCSV()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "SplinterData.csv");

        if (!File.Exists(path))
        {
            Debug.LogError("SplinterData.csv 파일이 존재하지 않습니다: " + path);
            return;
        }
        else
            Debug.Log("SplinterData.cvs 파일 확인");

            string[] lines = File.ReadAllLines(path);

        for (int i = 1; i < lines.Length; i++) // 첫 줄은 헤더
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            string[] cells = lines[i].Split(',');
            if (cells.Length < 3) continue;

            string id = cells[0].Trim();
            string name = cells[1].Trim();
            string desc = cells[2].Trim();

            data[id] = new SplinterData(id, name, desc);
        }

        Debug.Log("Splinter CSV 로딩 완료: " + data.Count + "개");
    }
}
