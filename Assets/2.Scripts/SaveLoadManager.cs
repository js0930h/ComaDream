using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    private string savePath;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            savePath = Application.persistentDataPath + "/save.json";
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public string GetSavePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save{slot}.json");
    }

    public bool HasSave(int slot)
    {
        return File.Exists(GetSavePath(slot));
    }

    public string GetSavedDate(int slot)
    {
        string path = GetSavePath(slot);
        if (!File.Exists(path)) return "";

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        return data != null ? data.saveDate : "";
    }

    // 삭제하기
    public void DeleteSave(int slot)
    {
        string path = GetSavePath(slot);

        if (!File.Exists(path))
        {
            Debug.LogWarning($"삭제 실패: 저장 파일이 없습니다. 슬롯 {slot}");
            return;
        }

        File.Delete(path);
        Debug.Log($"저장 파일 삭제 완료 → {path}");
    }

    // 저장하기
    public void SaveGame(int slot)
    {
        SaveData data = new SaveData();

        data.chapterName = DialogManager.Instance != null ? DialogManager.Instance.GetCurrentChapter() : "";
        data.dialogIndex = DialogManager.Instance != null ? DialogManager.Instance.GetCurrentLine() : 0;
        data.backgroundName = DialogManager.Instance != null ? DialogManager.Instance.GetCurrentBackground() : "";

        data.bgmName = AudioManager.Instance != null ? AudioManager.Instance.GetCurrentBGMName() : "";

        if (InventoryManager.Instance != null)
            data.inventoryItems = InventoryManager.Instance.GetItemList();

        if (SplinterManager.Instance != null)
            data.splinters = SplinterManager.Instance.GetCollectedSplinters();

        data.affectionList.Clear();
        if (AffectionManager.Instance != null)
        {
            Dictionary<string, int> dict = AffectionManager.Instance.GetAllAffection();
            if (dict != null)
            {
                foreach (var kv in dict)
                    data.affectionList.Add(new AffectionEntry(kv.Key, kv.Value));
            }
        }

        data.saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        string json = JsonUtility.ToJson(data, true);
        string path = GetSavePath(slot);
        File.WriteAllText(path, json);

        Debug.Log($"게임 저장 완료 → {path}");
        Debug.Log("저장된 JSON:\n" + json);
    }

    // 불러오기
    public void LoadGame(int slot)
    {
        string path = GetSavePath(slot);
        if (!File.Exists(path))
        {
            Debug.LogWarning($"저장 파일이 없습니다! 슬롯: {slot}");
            return;
        }

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            Debug.LogError("SaveData 파싱 실패 (JSON 깨짐)");
            return;
        }

        Debug.Log($"불러오기 완료 (슬롯 {slot}) / 저장시각: {data.saveDate}");

        if (DialogManager.Instance != null)
        {
            DialogManager.Instance.LoadChapter(data.chapterName, data.dialogIndex);
            DialogManager.Instance.ChangeBackground(data.backgroundName);
        }

        if (DialogManager.Instance != null)
        {
            DialogManager.Instance.LoadChapter(data.chapterName, data.dialogIndex);
            DialogManager.Instance.ChangeBackground(data.backgroundName);

            // 로드 시점에 마지막 BGM을 역추적해서 즉시 적용
            DialogManager.Instance.ApplyBgmFromHistory(data.dialogIndex);
        }

        //if (AudioManager.Instance != null)
        //{
        //    if (string.IsNullOrEmpty(data.bgmName))
        //        AudioManager.Instance.StopBGM();
        //    else
        //        AudioManager.Instance.PlayBGM(data.bgmName);
        //}

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.LoadItems(data.inventoryItems);

        if (SplinterManager.Instance != null)
            SplinterManager.Instance.LoadSplinters(data.splinters);

        if (AffectionManager.Instance != null)
        {
            Dictionary<string, int> dict = new Dictionary<string, int>();
            if (data.affectionList != null)
            {
                foreach (var e in data.affectionList)
                {
                    if (string.IsNullOrEmpty(e.character)) continue;
                    dict[e.character] = e.value;
                }
            }
            AffectionManager.Instance.LoadAffection(dict);
        }
    }
}
