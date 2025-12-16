using UnityEngine;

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

        currentBGMName = name;
        AudioClip clip = FindBGM(bgmName);

        if (clip == null)
        {
            Debug.LogWarning($"AudioManager: '{bgmName}' 이름의 BGM을 찾을 수 없습니다.");
            return;
        }

        if (bgmName.ToLower() == "mirrorbreak")
            bgmSource.loop = false;
        else
            bgmSource.loop = true;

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

    // 저장용
    public string GetCurrentBGMName()
    {
        return currentBGMName;
    }

    // 불러오기용
    public void LoadBGM(string bgmName)
    {
        if (!string.IsNullOrEmpty(bgmName))
        {
            PlayBGM(bgmName);
        }
    }
}
