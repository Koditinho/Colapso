
using UnityEngine;
using UnityEngine.EventSystems;

public class PaperClickHandler : MonoBehaviour, IPointerClickHandler
{
    public StampingManager stampingManager;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (stampingManager != null)
        {
            stampingManager.StampAt(eventData.position);
        }
    }
}
