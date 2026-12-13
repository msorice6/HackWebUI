using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DraggableZoneItemCpy : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform zoneRect;
    public GameObject zone_1;

    [SerializeField] private RectTransform allWindow;
    private Vector2 initialPosition;
    private RectTransform windowCopy;
    private Canvas dragCanvas;

    public void OnBeginDrag(PointerEventData eventData)
    {
        initialPosition = allWindow.anchoredPosition;
        if (allWindow == null)
            return;

        if (zone_1 != null)
            zoneRect = zone_1.GetComponent<RectTransform>();

        if (windowCopy != null)
            Destroy(windowCopy.gameObject);
        
        windowCopy = Instantiate(allWindow, allWindow.transform, true);
        
// Prevent the original Button from firing onClick when the drag ends
        eventData.eligibleForClick = false;
        
        windowCopy.SetAsLastSibling();

        foreach (var script in windowCopy.GetComponentsInChildren<DraggableZoneItemCpy>(true))
        {
            Destroy(script);
        }

        // Remove Button components from the cloned object
        foreach (Button btn in windowCopy.GetComponentsInChildren<Button>(true))
        {
            Destroy(btn);
        }
        
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (windowCopy == null)
            return;

        windowCopy.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (windowCopy == null)
            return;

        // Check if the item was dropped inside zone_1's boundaries
        if (zoneRect != null && RectTransformUtility.RectangleContainsScreenPoint(zoneRect, eventData.position, eventData.pressEventCamera))
        {
            Vector2 originalSize = allWindow.rect.size;

            
//            windowCopy.SetParent(zone_1.transform.parent, true); does not work this way
            windowCopy.SetParent(zone_1.transform.parent, false); // this way it does not scretch correctly when there is a customizable anchor preset, but if i replace zone1.transform.parent it fix it but it makes a mess on ZoneSpawenChk because it does not attach the copy as children of zone_1. 
            
            // this way windowCopy gets the same size anchror preset and everythhink of zone_1
            windowCopy.anchorMin = zoneRect.anchorMin;
            windowCopy.anchorMax = zoneRect.anchorMax;
            windowCopy.pivot = zoneRect.pivot;
            windowCopy.anchoredPosition = zoneRect.anchoredPosition;
            windowCopy.sizeDelta = zoneRect.sizeDelta;
            
            windowCopy.SetParent(zone_1.transform, true); 
 
        }
        else
        {
            Destroy(windowCopy.gameObject);
        }

        windowCopy = null;
    }

    private void OnDisable()
    {
        if (windowCopy != null)
        {
            Destroy(windowCopy.gameObject);
            windowCopy = null;
        }
    }
}
