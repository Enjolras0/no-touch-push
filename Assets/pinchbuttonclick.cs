using Leap.Tracking;
using UnityEngine;
using UnityEngine.UI;

public class PinchToClickUI : MonoBehaviour
{
    public Leap.PinchDetector pinchDetector;
    private Button currentHoveredButton;  // ¥” raycast ªÒ»°

    void Update()
    {
        if (pinchDetector.IsPinching && currentHoveredButton != null)
        {
            currentHoveredButton.onClick.Invoke();
        }
    }
}