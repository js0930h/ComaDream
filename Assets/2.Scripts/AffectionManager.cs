using System.Collections.Generic;
using UnityEngine;

public class AffectionManager : MonoBehaviour
{
    public static AffectionManager Instance;

    [Header("캐릭터별 하트 UI 등록")]
    public List<AffectionHeartUI> heartUIList = new List<AffectionHeartUI>();

    private Dictionary<string, int> affectionData = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 호감도 증가 함수
    public void AddAffection(string character, int value)
    {
        character = character.ToLower();

        if (!affectionData.ContainsKey(character))
        {
            affectionData[character] = 0;
        }

        affectionData[character] += value;
        if (affectionData[character] > 5)
            affectionData[character] = 5;

        Debug.Log($"{character} 현재 호감도: {affectionData[character]}");

        UpdateHeartUI(character);
    }

    // 호감도 값 가져오기
    public int GetAffection(string character)
    {
        character = character.ToLower();
        return affectionData.ContainsKey(character) ? affectionData[character] : 0;
    }

    // UI 업데이트
    public void UpdateHeartUI(string character)
    {
        character = character.ToLower();
        int value = GetAffection(character);

        foreach (var ui in heartUIList)
        {
            if (ui.characterName.ToLower() == character)
            {
                for (int i = 0; i < ui.hearts.Length; i++)
                {
                    ui.hearts[i].SetActive(i < value);
                }
            }
        }
    }

    public Dictionary<string, int> GetAllAffection()
    {
        return new Dictionary<string, int>(affectionData);
    }

    public void LoadAffection(Dictionary<string, int> data)
    {
        affectionData = new Dictionary<string, int>(data);

        // UI 업데이트
        foreach (var pair in affectionData)
        {
            UpdateHeartUI(pair.Key);
        }
    }

}

[System.Serializable]
public class AffectionHeartUI
{
    public string characterName;       // 캐릭터 이름
    public GameObject[] hearts;        // 5개의 하트 오브젝트
}
