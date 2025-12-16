using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public ItemInfoWindow infoWindow;

    public List<string> acquiredItems = new List<string>();
    public List<ItemData> itemDB = new List<ItemData>();

    public GameObject[] itemObjects;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // 아이템 버튼 기본 비활성화
        for (int i = 0; i < itemObjects.Length; i++)
        {
            itemObjects[i].SetActive(false);
        }

        LoadItemDB();
    }

    private void LoadItemDB()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "itemData.csv");

        if (!File.Exists(path))
        {
            Debug.LogError("ItemData.csv 파일을 찾을 수 없습니다: " + path);
            return;
        }

        string[] lines = File.ReadAllLines(path);
        itemDB.Clear();

        for (int i = 1; i < lines.Length; i++) 
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] row = line.Split(',');
            if (row.Length < 3) continue; 

            ItemData item = new ItemData();
            item.id = row[0].Trim().ToLower();
            item.name = row[1].Trim();
            item.description = row[2].Trim();

            Sprite icon = Resources.Load<Sprite>($"Icons/{item.id}");
            item.icon = icon;

            itemDB.Add(item);
            Debug.Log($"ItemDB 등록: {item.id}, {item.name}");
        }

        Debug.Log($"총 {itemDB.Count}개 아이템 등록 완료");
    }


    //public void AddItem(string id)
    //{
    //    id = id.ToLower().Trim();
    //    if (acquiredItems.Contains(id)) return;

    //    acquiredItems.Add(id);

    //    // 아이템 버튼 활성화
    //    for (int i = 0; i < itemObjects.Length; i++)
    //    {
    //        if (itemObjects[i].name.ToLower() == id)
    //        {
    //            itemObjects[i].SetActive(true);
    //            break;
    //        }
    //    }
    //}

    // 아이템 획득
    public void AddItem(string id)
    {
        id = id.ToLower().Trim();
        if (acquiredItems.Contains(id)) return;

        acquiredItems.Add(id);

        RefreshUI();
    }

    //  UI 갱신
    public void RefreshUI()
    {
        // 전체 비활성화
        foreach (var obj in itemObjects)
            obj.SetActive(false);

        // 획득한 아이템만 이름으로 매칭해 활성화
        foreach (string id in acquiredItems)
        {
            foreach (GameObject obj in itemObjects)
            {
                if (obj.name.ToLower() == id)
                {
                    obj.SetActive(true);
                    break;
                }
            }
        }
    }

    // 인벤토리 슬롯 버튼에서 호출할 함수
    public void ShowWindow(int index)
    {
        if (index < 0 || index >= acquiredItems.Count) return;

        string id = acquiredItems[index];
        ItemData data = itemDB.Find(item => item.id == id);

        if (data != null && infoWindow != null)
        {
            infoWindow.Show(data);
        }
    }


    // 저장용 리스트 반환
    public List<string> GetItemList()
    {
        return new List<string>(acquiredItems);
    }

    // 불러오기
    public void LoadItems(List<string> items)
    {
        if (items == null)
        {
            acquiredItems.Clear();
        }
        else
        {
            acquiredItems = new List<string>(items);
        }

        RefreshUI();
    }

}
