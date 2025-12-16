using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

[System.Serializable]
public class ChoiceData
{
    public int id;
    public string choice1;
    public int next1;
    public string choice2;
    public int next2;
    public string choice3;
    public int next3;
}

public class ChoiceLoader : MonoBehaviour
{
    public string fileName = "choices.csv"; // StreamingAssets/choices.csv
    public List<ChoiceData> choices = new List<ChoiceData>();

    public void LoadChoices()
    {
        choices.Clear();

        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);
        if (!File.Exists(filePath))
        {
            Debug.LogError("선택지 파일을 찾을 수 없습니다: " + filePath);
            return;
        }

        string[] data = File.ReadAllLines(filePath);
        var csvPattern = new Regex("(?:^|,)(\"(?:[^\"]|\"\")*\"|[^,]*)");

        for (int i = 1; i < data.Length; i++) // 첫 줄 헤더
        {
            MatchCollection matches = csvPattern.Matches(data[i]);
            List<string> row = new List<string>();
            foreach (Match match in matches)
            {
                string value = match.Value.TrimStart(',').Trim('"').Replace("\"\"", "\"");
                row.Add(value);
            }

            if (row.Count < 7) continue;

            ChoiceData c = new ChoiceData();
            int.TryParse(row[0], out c.id);

            c.choice1 = row[1].Trim();
            int.TryParse(row[2], out c.next1);

            c.choice2 = row[3].Trim();
            int.TryParse(row[4], out c.next2);

            c.choice3 = row[5].Trim();
            int.TryParse(row[6], out c.next3);

            choices.Add(c);
        }

        Debug.Log($"선택지 {choices.Count}개 로드 완료");
    }

    public ChoiceData GetChoiceById(int id)
    {
        return choices.Find(c => c.id == id);
    }
}
