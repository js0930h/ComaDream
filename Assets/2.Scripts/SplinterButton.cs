using UnityEngine;

public class SplinterButton : MonoBehaviour
{
    public string splinterId;
    public SplinterManager splinterManager;

    public void OnButtonPressed()
    {
        if (splinterManager != null)
        {
            Debug.Log("버튼 클릭: " + splinterId);
            splinterManager.ShowSplinter(splinterId);
        }
        else
        {
            Debug.LogError("SplinterManager가 연결되지 않았습니다!");
        }
    }
}
