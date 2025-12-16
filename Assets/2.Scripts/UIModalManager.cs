using UnityEngine;

public class UIModalManager : MonoBehaviour
{
    public static UIModalManager Instance;

    [Header("전체 화면 입력 차단 패널(투명 Panel)")]
    [SerializeField] private GameObject inputBlocker;

    private GameObject currentWindow;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (inputBlocker != null) inputBlocker.SetActive(false);
    }

    public void OpenWindow(GameObject window)
    {
        if (window == null) return;

        // 이미 다른 창이 열려 있으면 닫기(겹침 방지 핵심)
        if (currentWindow != null && currentWindow != window)
            currentWindow.SetActive(false);

        currentWindow = window;
        currentWindow.SetActive(true);

        if (inputBlocker != null) inputBlocker.SetActive(true);
    }

    public void CloseCurrentWindow()
    {
        if (currentWindow != null)
        {
            currentWindow.SetActive(false);
            currentWindow = null;
        }

        if (inputBlocker != null) inputBlocker.SetActive(false);
    }

    // 창별로 닫기 버튼에서 호출하고 싶으면
    public void CloseWindow(GameObject window)
    {
        if (window == null) return;

        window.SetActive(false);

        if (currentWindow == window)
            currentWindow = null;

        if (inputBlocker != null) inputBlocker.SetActive(false);
    }

    public bool IsAnyWindowOpen() => currentWindow != null;
}
