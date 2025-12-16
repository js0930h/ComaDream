using System;
using UnityEngine;
using UnityEngine.UI;

public class SaveConfirmDialog : MonoBehaviour
{
    public Text titleText;
    public Text messageText;
    public Button okButton;
    public Button cancelButton;

    private Action onOk;

    private void Awake()
    {
        if (okButton != null) okButton.onClick.AddListener(OnClickOk);
        if (cancelButton != null) cancelButton.onClick.AddListener(Hide);

        gameObject.SetActive(false);
    }

    public void Show(string title, string message, Action okAction)
    {
        if (titleText != null) titleText.text = title;
        if (messageText != null) messageText.text = message;

        onOk = okAction;
        gameObject.SetActive(true);
    }

    private void OnClickOk()
    {
        gameObject.SetActive(false);
        onOk?.Invoke();
        onOk = null;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        onOk = null;
    }
}
