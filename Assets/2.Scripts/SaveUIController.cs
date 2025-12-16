using UnityEngine;
using UnityEngine.UI;

public class SaveUIController : MonoBehaviour
{
    [Header("설정")]
    // 이 체크박스가 켜져 있으면 '저장 모드', 꺼져 있으면 '로드 모드'로 동작
    public bool isSaveMode = true;

    [Header("UI 연결")]
    public SaveSlotButton[] saveSlots; 
    public SaveConfirmDialog confirmDialog; 

    private void Start()
    {
        RefreshAllSlots();
    }

    // 외부에서 모드를 변경하고 싶을 때 호출
    public void SetSaveMode(bool save)
    {
        isSaveMode = save;
        RefreshAllSlots();
    }

    public void OnClickSlot(int slotIndex)
    {
        // 해당 슬롯에 데이터가 있는지 확인
        bool hasSave = SaveLoadManager.Instance.HasSave(slotIndex);
        string date = SaveLoadManager.Instance.GetSavedDate(slotIndex);

        if (hasSave)
        {
            confirmDialog.Show(
                "데이터 불러오기",
                $"{date}",
                () => {
                    // '예'를 눌렀을 때 실행될 코드
                    SaveLoadManager.Instance.LoadGame(slotIndex);
                    // 로드 후 필요한 처리 
                    Debug.Log("로드 완료!");
                }
            );
        }
        else
        {
            confirmDialog.Show(
                "데이터 저장",
                "데이터가 없습니다.",
                () => {
                    // '예'를 눌렀을 때 실행될 코드
                    SaveLoadManager.Instance.SaveGame(slotIndex);
                    RefreshAllSlots(); // 저장했으니 아이콘을 '저장됨'으로 갱신
                }
            );
        }
    }

    // 저장 삭제 버튼
    public void OnClickDelete(int slotIndex)
    {
        bool hasSave = SaveLoadManager.Instance.HasSave(slotIndex);
        string date = SaveLoadManager.Instance.GetSavedDate(slotIndex);

        if (!hasSave)
        {
            confirmDialog.Show(
                "삭제 불가",
                "삭제할 데이터가 없습니다.",
                () => { /* OK 누르면 그냥 닫힘 */ }
            );
            return;
        }

        confirmDialog.Show(
            "데이터 삭제",
            $"{date}",
            () => {
                SaveLoadManager.Instance.DeleteSave(slotIndex);
                RefreshAllSlots();
                Debug.Log($"슬롯 {slotIndex} 삭제 완료!");
            }
        );
    }

    // 모든 슬롯의 아이콘 상태를 최신화
    public void RefreshAllSlots()
    {
        foreach (var slot in saveSlots)
        {
            slot.RefreshState();
        }
    }
}