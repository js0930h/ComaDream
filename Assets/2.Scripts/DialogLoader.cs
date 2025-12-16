using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

[System.Serializable]
public class DialogLine
{
    public int id;
    public string character;
    public string line;
    public string command;
    public string background;
}

[System.Serializable]
public class SurveyTag
{
    public string tagName;
    public int startId;
}


public class DialogLoader : MonoBehaviour
{
    [Header("파일 설정")]
    public string fileName = "dialogue.csv"; // StreamingAssets/dialogue.csv

    [Header("로드된 대사 목록")]
    public List<DialogLine> lines = new List<DialogLine>();

    [Header("TAG 목록")]
    public List<SurveyTag> surveyTags = new List<SurveyTag>();


    public void LoadDialogue()
    {
        lines.Clear();

        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

        if (!File.Exists(filePath))
        {
            Debug.LogError("대사 파일을 찾을 수 없습니다: " + filePath);
            return;
        }

        string[] data;
        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var reader = new StreamReader(stream))
        {
            var content = reader.ReadToEnd();
            data = content.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
        }

        var csvPattern = new Regex("(?:^|,)(\"(?:[^\"]|\"\")*\"|[^,]*)");

        for (int i = 1; i < data.Length; i++) // 첫 줄은 헤더
        {
            MatchCollection matches = csvPattern.Matches(data[i]);
            List<string> row = new List<string>();

            foreach (Match match in matches)
            {
                string value = match.Value.TrimStart(',');
                value = value.Trim('"').Replace("\"\"", "\"");
                row.Add(value);
            }

            if (row.Count < 3) continue;

            DialogLine line = new DialogLine();
            int.TryParse(row[0], out line.id);
            // 필터링 기능 추가 (2025-11-25)
            //line.character = row[1];
            line.character = TextFilter.Filter(row[1]);
            line.line = TextFilter.Filter(row[2]);
            //line.line = row[2];
            line.command = row.Count > 3 ? row[3] : "";
            line.background = row.Count > 4 ? row[4] : "";

            lines.Add(line);

            // TAG 인식 기능
            if (!string.IsNullOrEmpty(line.command))
            {
                string[] cmds = line.command.Split('|');

                foreach (string c in cmds)
                {
                    string command = c.Trim();

                    if (!string.IsNullOrEmpty(command) &&
                        command.StartsWith("TAG:", System.StringComparison.OrdinalIgnoreCase))
                    {
                        string tagName = command.Substring(4).Trim();

                        surveyTags.Add(new SurveyTag
                        {
                            tagName = tagName,
                            startId = line.id
                        });

                        Debug.Log($"TAG 등록됨: {tagName} → ID {line.id}");
                    }
                }
            }
        }


        Debug.Log($"대사 {lines.Count}줄 로드 완료");


    }
}

