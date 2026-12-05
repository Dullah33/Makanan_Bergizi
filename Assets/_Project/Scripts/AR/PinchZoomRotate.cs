using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

/// <summary>
/// Mengatur interaksi sentuh pada model 3D AR: rotasi 1 jari di sumbu Y dan pinch-to-zoom 2 jari (skala 0.5x - 2.0x).
/// Mendukung Unity Input System (EnhancedTouch + fallback mouse di Editor).
/// </summary>
public class PinchZoomRotate : MonoBehaviour
{
    [Header("Pengaturan Rotasi & Skala")]
    [SerializeField] private float rotationSpeed = 0.35f;
    [SerializeField] private float pinchZoomSpeed = 0.004f;
    [SerializeField] private float mouseWheelZoomSpeed = 0.12f;
    [SerializeField] private float minScaleMultiplier = 0.5f;
    [SerializeField] private float maxScaleMultiplier = 2.0f;

    private Vector3 initialLocalScale;
    private float currentScaleFactor = 1f;
    private float previousPinchDistance;
    private bool isPinching;

    private void Awake()
    {
        initialLocalScale = transform.localScale;
        if (initialLocalScale == Vector3.zero)
            initialLocalScale = Vector3.one;
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        isPinching = false;
    }

    private void Update()
    {
        int activeCount = Touch.activeTouches.Count;

        if (activeCount == 1)
        {
            isPinching = false;
            Touch touch = Touch.activeTouches[0];
            if (IsTouchOverUI(touch)) return;
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                float deltaX = touch.delta.x;
                transform.Rotate(Vector3.up, -deltaX * rotationSpeed, Space.Self);
            }
        }
        else if (activeCount >= 2)
        {
            Touch t0 = Touch.activeTouches[0];
            Touch t1 = Touch.activeTouches[1];
            if (IsTouchOverUI(t0) || IsTouchOverUI(t1)) return;
            float currentDistance = Vector2.Distance(t0.screenPosition, t1.screenPosition);

            if (!isPinching || t0.phase == UnityEngine.InputSystem.TouchPhase.Began || t1.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                previousPinchDistance = currentDistance;
                isPinching = true;
            }
            else
            {
                float deltaDist = currentDistance - previousPinchDistance;
                previousPinchDistance = currentDistance;
                ApplyScaleDelta(deltaDist * pinchZoomSpeed);
            }
        }
        else
        {
            isPinching = false;
            HandleMouseFallback();
        }
    }

    private void HandleMouseFallback()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.isPressed)
        {
            float deltaX = mouse.delta.x.ReadValue();
            if (Mathf.Abs(deltaX) > 0.01f)
                transform.Rotate(Vector3.up, -deltaX * rotationSpeed, Space.Self);
        }

        float scrollY = mouse.scroll.y.ReadValue();
        if (Mathf.Abs(scrollY) > 0.01f)
        {
            ApplyScaleDelta(Mathf.Sign(scrollY) * mouseWheelZoomSpeed);
        }
    }

    private void ApplyScaleDelta(float delta)
    {
        currentScaleFactor = Mathf.Clamp(currentScaleFactor + delta, minScaleMultiplier, maxScaleMultiplier);
        transform.localScale = initialLocalScale * currentScaleFactor;
    }

    private static bool IsTouchOverUI(Touch touch)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.touchId);
    }

    public void ResetTransform()
    {
        currentScaleFactor = 1f;
        transform.localScale = initialLocalScale;
        transform.localRotation = Quaternion.identity;
    }
}
