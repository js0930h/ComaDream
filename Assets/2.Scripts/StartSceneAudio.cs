using UnityEngine;

public class StartSceneAudio : MonoBehaviour
{
    void Awake()
    {
        // StartScene에서는 자기 Listener ON
        AudioListener.volume = 1f;
    }
}
