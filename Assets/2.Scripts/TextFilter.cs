using System.Text.RegularExpressions;
using UnityEngine;

public static class TextFilter
{
    // 필터할 단어 목록
    private static readonly string[] bannedWords = new string[]
    {
        "수술", "지구", "토끼", "형제", "소꿉친구", "단짝친구", "체온", "맥박"
    };

    // 필터 적용 메서드
    public static string Filter(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        string original = input;
        string result = input;

        foreach (var word in bannedWords)
        {
            if (string.IsNullOrEmpty(word)) continue;
            string pattern = Regex.Escape(word);

            if (Regex.IsMatch(result, pattern))
            {
                result = Regex.Replace(result, pattern, m => new string('■', m.Value.Length));
                Debug.Log($"[TextFilter] '{word}' 필터링 적용: \"{original}\" -> \"{result}\"");
            }
        }

        return result;
    }
}
