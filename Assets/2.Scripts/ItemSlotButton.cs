using UnityEngine;

public class ItemSlotButton : MonoBehaviour
{
    public GameObject InventoryInfo;

    public void OnItemButtonClicked()
    {
        InventoryInfo.SetActive(true);
    }
}
