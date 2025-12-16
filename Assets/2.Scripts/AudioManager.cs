using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("BGM 재생용 AudioSource")]
    public AudioSource bgmSource;

    [Header("등록된 BGM 목록")]
    public AudioClip[] bgmList;

    public string currentBGMName = "";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayBGM(string bgmName)
    {
        if (bgmSource == null)
        {
            Debug.LogError("AudioManager: BGM AudioSource가 연결되지 않았습니다.");
            return;
        }

        AudioClip clip = FindBGM(bgmName);

        if (clip == null)
        {
            Debug.LogWarning($"AudioManager: '{bgmName}' 이름의 BGM을 찾을 수 없습니다.");
            foreach (var c in bgmList)
                if (c != null) Debug.Log($"[AudioManager] 등록된 BGM: {c.name}");
            return;
        }

        currentBGMName = bgmName;

        bgmSource.loop = !bgmName.Equals("mirrorbreak", System.StringComparison.OrdinalIgnoreCase);

        // 같은 클립이 이미 재생 중이면 불필요한 재시작 방지(선택)
        if (bgmSource.isPlaying && bgmSource.clip == clip)
            return;

        bgmSource.clip = clip;
        bgmSource.Play();

        Debug.Log($"[AudioManager] BGM 재생 → {bgmName}");
    }

    private AudioClip FindBGM(string name)
    {
        foreach (var clip in bgmList)
        {
            if (clip != null && clip.name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
                return clip;
        }
        return null;
    }

    public void StopBGM()
    {
        if (bgmSource == null) return;

        bgmSource.Stop();
        bgmSource.clip = null;
        currentBGMName = "";
    }

    public string GetCurrentBGMName() => currentBGMName;

    public void LoadBGM(string bgmName)
    {
        if (!string.IsNullOrEmpty(bgmName))
            PlayBGM(bgmName);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopBGM();

        if (scene.name == "StartScene")
            PlayBGM("StartSceneBGM");      // 실제 클립 이름으로 맞추기
        else if (scene.name == "ChapterScene")
            PlayBGM("ChapterSceneBGM");    // 실제 클립 이름으로 맞추기
    }
}
