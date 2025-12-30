using Leap; // 或 Leap.Unity，根据你的插件命名空间
using UnityEngine;
using UnityEngine.UI; // 如果按钮是Unity UI Button

public class PinchButtonActivator : MonoBehaviour
{
    public PinchDetector pinchDetector; // Inspector里拖入同一个手的Pinch Detector

    public LayerMask buttonLayerMask; // 设为按钮的Layer（推荐新建"UIButtons" Layer）

    public float maxDistance = 10f; // 射线最大距离

    private Button lastHoveredButton; // 可选高亮

    void Update()
    {
        if (pinchDetector == null) return;

        // 从手位置（或食指尖）向前射线
        Vector3 rayOrigin = pinchDetector.transform.position; // 或用手食指尖位置更准
        Vector3 rayDirection = pinchDetector.transform.forward; // 手掌或食指方向

        Ray ray = new Ray(rayOrigin, rayDirection);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxDistance, buttonLayerMask))
        {
            Button button = hit.collider.GetComponent<Button>();
            if (button != null)
            {
                // 可选：高亮按钮
                if (lastHoveredButton != button) lastHoveredButton = button;

                // 捏合开始时触发按钮点击
                if (pinchDetector.PinchStartedThisFrame)
                {
                    button.onClick.Invoke(); // 直接调用你的按钮功能（Gen Obj、Reset等）
                }
            }
        }
    }
}