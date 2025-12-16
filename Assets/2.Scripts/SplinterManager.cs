using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class SplinterManager : MonoBehaviour
{
    public static SplinterManager Instance;
    public List<SplinterData> splintersDB = new List<SplinterData>();
    public List<string> acquiredSplinters = new List<string>();

    public Text splinterNameText; // UI 이름 텍스트
    public Text splinterText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        LoadCSV();
    }

    void LoadCSV()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "SplinterData.csv");
        if (!File.Exists(path))
        {
            Debug.LogError("SplinterData.csv 파일이 없음: " + path);
            return;
        }

        string[] lines = File.ReadAllLines(path);
        splintersDB.Clear();

        for (int i = 1; i < lines.Length; i++)
        { 
            string line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            // 쉼표 포함 텍스트 처리
            string[] cells = line.Split(new string[] { "," }, 3, System.StringSplitOptions.None);
            for (int j = 0; j < cells.Length; j++)
                cells[j] = cells[j].Trim().Trim('"');

            SplinterData data = new SplinterData();
            data.id = cells[0];
            data.name = cells[1];
            data.description = cells[2];

            splintersDB.Add(data);
        }

        Debug.Log("Splinter CSV 로딩 완료: " + splintersDB.Count + "개");
    }

    public void AddSplinter(string id)
    {
        id = id.ToLower().Trim();

        if (!acquiredSplinters.Contains(id))
        {
            acquiredSplinters.Add(id);
            Debug.Log($"획득한 기억 파편: {id}");
        }
    }


    public void ShowSplinter(string id)
    {
        id = id.ToLower().Trim();   // 공백 & 개행 제거

        // 획득 여부 확인
        if (!acquiredSplinters.Contains(id))
        {
            if (splinterNameText != null)
                splinterNameText.text = "기억의 파편 - ■■";  // 이름 숨기기

            if (splinterText != null)
                splinterText.text = "아직 획득하지 않은 기억의 파편입니다.";

            return;
        }

        // 데이터 찾기
        SplinterData data = splintersDB.Find(s => s.id == id);

        if (data != null)
        {
            if (splinterNameText != null)
                splinterNameText.text = data.name;

            if (splinterText != null)
                splinterText.text = data.description;
        }
        else
        {
            if (splinterNameText != null)
                splinterNameText.text = "??";

            if (splinterText != null)
                splinterText.text = "데이터를 찾을 수 없습니다.";
        }
    }

    public void ResetSplinterView()
    {
        if (splinterText != null)
            splinterText.text = "되찾은 기억을 저장하여 모아둔 곳.";

        if (splinterNameText != null)
            splinterNameText.text = "기억의 파편 저장소";
    }

    // 저장용
    public List<string> GetCollectedSplinters()
    {
        return new List<string>(acquiredSplinters);
    }

    public void LoadSplinters(List<string> list)
    {
        if (list == null) acquiredSplinters.Clear();
        else acquiredSplinters = new List<string>(list);
    }

}
