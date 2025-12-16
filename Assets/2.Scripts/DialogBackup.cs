using UnityEngine;
using UnityEngine.UI;

public class DialogueBackup : MonoBehaviour
{
    public static DialogueBackup Instance;

    public Transform contentParent;
    public GameObject dialogPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public void AddDialogue(string characterName, string dialog)
    {
        if (contentParent == null || dialogPrefab == null)
        {
            Debug.LogError("DialogueBackup 설정이 누락되었습니다. Content 또는 Prefab 확인 필요");
            return;
        }

        GameObject obj = Instantiate(dialogPrefab, contentParent);

        Text nameText = obj.transform.Find("NameText").GetComponent<Text>();
        Text dialogText = obj.transform.Find("DialogText").GetComponent<Text>();

        nameText.text = characterName;
        dialogText.text = dialog;
    }
}
