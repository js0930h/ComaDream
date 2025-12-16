using UnityEngine;

public class ChapterSceneAudio : MonoBehaviour
{
    void Awake()
    {
        // ChapterScene 들어오면 이전 씬 오디오 싹 정리 후 자기만 재생됨
        AudioListener.pause = false;
        AudioListener.volume = 1f;
    }
}
