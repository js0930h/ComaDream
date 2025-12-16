using UnityEngine;
using UnityEngine.UI;

public class SaveSlotButton : MonoBehaviour
{
    public int slotNumber; // 1,2,3
    public Image slotIcon; // 자식 이미지 (INSPECTOR에서 연결)

    [Header("아이콘 스프라이트")]
    public Sprite emptyIcon;   // 저장 없음
    public Sprite savedIcon;   // 저장 있음

    [Header("삭제 버튼(옵션)")]
    public GameObject slotDelete;

    // 슬롯 UI 갱신
    public void RefreshState()
    {
        bool exists = SaveLoadManager.Instance.HasSave(slotNumber);
        Debug.Log($"[RefreshState] slotNumber={slotNumber}, exists={exists}, path={SaveLoadManager.Instance.GetSavePath(slotNumber)}");

        if (exists)
            slotIcon.sprite = savedIcon;
        else
            slotIcon.sprite = emptyIcon;

        // 저장 없으면 삭제 버튼 숨김(원하면 이 줄 삭제해도 됨)
        if (slotDelete != null)
            slotDelete.SetActive(exists);

    }
}
