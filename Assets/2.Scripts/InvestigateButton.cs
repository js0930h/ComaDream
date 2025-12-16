using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InvestigateButton : MonoBehaviour
{
    public string tagName;                  
    public string[] appearOnBackgrounds;   

    [Header("연결된 오브젝트")]
    public GameObject Inventory;
    public GameObject Splinter;
    public GameObject Setting;
    public GameObject Dialog;
    public GameObject SaveWindow;
    public GameObject Affection;

    [Header("느낌표 UI")]
    public GameObject exclamationMark;

    [Header("관리자 스크립트")]
    public DialogManager dialogManager;
    public SplinterManager splinterManager;

    [Header("오디오 토글 버튼 설정")]
    public Image buttonImage;          
    public Sprite soundOnSprite;       
    public Sprite soundOffSprite;

    [Header("Restart 설정")]
    public string chapterSceneName = "ChapterScene";

    [Header("확인 팝업")]
    public SaveConfirmDialog confirmDialog;

    public void ShowInventoryButton()
    {
        if (Inventory == null)
        {
            Debug.LogWarning($"{gameObject.name}의 targetObject가 연결되지 않았습니다!");
            return;
        }

        Inventory.SetActive(true);
    }

    public void ShowSplinterButton()
    {
        if (Splinter == null)
        {
            Debug.LogWarning($"{gameObject.name}의 targetObject가 연결되지 않았습니다!");
            return;
        }

        Splinter.SetActive(true);
    }

    public void ShowSettingButton()
    {
        if (Setting == null)
        {
            Debug.LogWarning($"{gameObject.name}의 targetObject가 연결되지 않았습니다!");
            return;
        }

        Setting.SetActive(true);
    }

    public void ShowSaveWindowButton()
    {
        if (Setting == null)
        {
            Debug.LogWarning($"{gameObject.name}의 targetObject가 연결되지 않았습니다!");
            return;
        }

        
        SaveWindow.SetActive(true);
        Setting.SetActive(false);
    }

    public void ShowDialogButton()
    {
        if (Setting == null)
        {
            Debug.LogWarning($"{gameObject.name}의 targetObject가 연결되지 않았습니다!");
            return;
        }

        Dialog.SetActive(true);
    }

    public void ShowAffectionButton()
    {
        if (Setting == null)
        {
            Debug.LogWarning($"{gameObject.name}의 targetObject가 연결되지 않았습니다!");
            return;
        }

        Affection.SetActive(true);
    }

    public void CloseWindow(UnityEngine.Object windowObj)
    {
        GameObject window = windowObj as GameObject;
        if (window == null) return;

        window.SetActive(false);

        if (splinterManager != null)
            splinterManager.ResetSplinterView();

        // 조사 UI를 닫았을 때만 해제
        if (dialogManager != null)
            dialogManager.isInvestigationActive = false;
    }

    public void OnInvestigateClicked()
    {
        if (dialogManager != null)
        {
            dialogManager.isInvestigationActive = true; // 버튼이 아니라 조사 시작에서만 Active
            dialogManager.OnInvestigationButtonPressed(this);
        }
    }

    public void HideExclamation()
    {
        if (exclamationMark != null)
            exclamationMark.SetActive(false);
    }

    public void OnExitButton()
    {
        // 소리 음소거
        AudioListener.volume = 0f;

        // StartScene으로 이동
        SceneManager.LoadScene("StartScene");
    }

    // 오디오 음소거
    public void ToggleAudio()
    {
        bool muted = AudioListener.volume > 0f;

        AudioListener.volume = muted ? 0f : 1f;

        if (buttonImage != null)
            buttonImage.sprite = muted ? soundOffSprite : soundOnSprite;

        PlayerPrefs.SetInt("AudioMuted", muted ? 1 : 0);

        Debug.Log("Audio Muted = " + muted);
    }

    public void OnClickRestart()
    {
        if (confirmDialog == null)
        {
            Debug.LogError("InvestigateButton: confirmDialog가 인스펙터에 연결되지 않았습니다.");
            return;
        }

        confirmDialog.Show(
            "처음부터 시작하시겠습니까?",
            "",
            () =>
            {
                SceneManager.LoadScene(chapterSceneName);
            }
        );
    }


    // 게임 종료
    public void QuitGame()
    {
        Debug.Log("StartScene으로 이동");
        SceneManager.LoadScene("StartScene");
    }
    //public void QuitGame()
    //    {
    //#if UNITY_EDITOR
    //        UnityEditor.EditorApplication.isPlaying = false;
    //#else
    //        Application.Quit();
    //#endif
    //    }


}
