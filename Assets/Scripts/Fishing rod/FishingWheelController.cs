using UnityEngine;

public class FishingWheelController : MonoBehaviour
{
    [Header("曲柄 UI")]
    public RectTransform crankPivot;
    public RectTransform crankKnob;

    private bool isDragging;

    private float previousAngle;

    // 尚未被小游戏读取的旋转角度
    private float pendingRotationDelta;

    // 获取曲柄旋转输入
    public float ConsumeRotationDelta()
    {
        float result = pendingRotationDelta;

        pendingRotationDelta = 0f;

        return result;
    }

    void Update()
    {
        // 小游戏结束时停止拖动
        if (!FishingMinigame.IsPlaying)
        {
            isDragging = false;
            pendingRotationDelta = 0f;
            return;
        }

        if (crankPivot == null || crankKnob == null)
            return;

        // 鼠标按下：检查是否点击了握把
        if (Input.GetMouseButtonDown(0))
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(
                crankKnob,
                Input.mousePosition,
                null))
            {
                isDragging = true;

                previousAngle = GetMouseAngle();
            }
        }

        // 鼠标按住：旋转曲柄
        if (isDragging && Input.GetMouseButton(0))
        {
            float currentAngle = GetMouseAngle();

            float deltaAngle = Mathf.DeltaAngle(
                previousAngle,
                currentAngle
            );

            crankPivot.Rotate(
                Vector3.forward,
                deltaAngle,
                Space.Self
            );

            pendingRotationDelta += deltaAngle;

            previousAngle = currentAngle;
        }

        // 鼠标松开
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    // 计算鼠标相对于曲柄中心的角度
    float GetMouseAngle()
    {
        RectTransform parentRect =
            crankPivot.parent as RectTransform;

        if (parentRect == null)
            return 0f;

        Vector2 localMousePosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            Input.mousePosition,
            null,
            out localMousePosition
        );

        Vector2 pivotPosition =
            crankPivot.localPosition;

        Vector2 direction =
            localMousePosition - pivotPosition;

        return Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;
    }

    // 每局开始时重置曲柄
    public void ResetCrank()
    {
        isDragging = false;

        pendingRotationDelta = 0f;

        if (crankPivot != null)
        {
            crankPivot.localRotation =
                Quaternion.identity;
        }
    }

    // 停止拖动
    public void StopDragging()
    {
        isDragging = false;

        pendingRotationDelta = 0f;
    }
}