using UnityEngine;
using UnityEngine.UI;

public class ItemInfoWindow : MonoBehaviour
{
    public Image iconImage;
    public Text nameText;
    public Text descriptionText;
    public Button closeButton;

    private void Start()
    {
        closeButton.onClick.AddListener(Hide);
        gameObject.SetActive(false);
    }

    //public void Show(ItemData item)
    //{
    //    if (item == null) return;

    //    iconImage.gameObject.SetActive(true);
    //    iconImage.sprite = item.icon;          // 아이콘 표시
    //    nameText.text = item.name;             // 이름 표시
    //    descriptionText.text = item.description; // 설명 표시

    //    gameObject.SetActive(true);            // 창 켜기
    //}

    public void Show(ItemData item)
    {
        if (item == null) return;

        if (item.icon != null)
        {
            iconImage.sprite = item.icon;
            iconImage.gameObject.SetActive(true);
        }
        else
        {
            iconImage.gameObject.SetActive(false);
        }

        nameText.text = item.name;
        descriptionText.text = item.description;

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
