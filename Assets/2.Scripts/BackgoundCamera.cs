using UnityEngine;
using UnityEngine.SceneManagement;

public class BackgoundCamera : MonoBehaviour
{
    public float scrollSpeed = 100f; // 속도 조정
    public RectTransform bg1;
    public RectTransform bg2;

    public string nextSceneName = "ChapterScene";

    private float imageWidth;
    private Vector2 startPos1;
    private Vector2 startPos2;

    void Start()
    {
        startPos1 = bg1.anchoredPosition;
        startPos2 = bg2.anchoredPosition;
        imageWidth = bg1.rect.width;
    }

    void Update()
    {
        // 왼쪽으로 이동
        float movement = scrollSpeed * Time.deltaTime;

        bg1.anchoredPosition -= new Vector2(movement, 0);
        bg2.anchoredPosition -= new Vector2(movement, 0);

        if (bg1.anchoredPosition.x <= -imageWidth)
        {
            bg1.anchoredPosition = bg2.anchoredPosition + new Vector2(imageWidth, 0);
        }
        if (bg2.anchoredPosition.x <= -imageWidth)
        {
            bg2.anchoredPosition = bg1.anchoredPosition + new Vector2(imageWidth, 0);
        }
    }

    public void LoadChapterScene()
    {
        SceneManager.LoadScene("ChapterScene");
    }

    public void OnStartButtonClicked()
    {
        AudioListener.volume = 1f;  // 씬 넘어갈 때 소리 끔
        SceneManager.LoadScene(nextSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

