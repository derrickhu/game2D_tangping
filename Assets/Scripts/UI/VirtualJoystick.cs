using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using QuarantineTp.Core;

namespace QuarantineTp.UI
{
    /// <summary>
    /// Tactile 0.94x press-bounce feedback for hand-drawn object buttons and torn-cloth CTAs.
    /// </summary>
    public class UiPressBounce : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public float pressedScale = 0.93f;
        private Vector3 _baseScale = Vector3.one;
        private bool _captured;

        void Awake()
        {
            _baseScale = transform.localScale;
            _captured = true;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_captured) { _baseScale = transform.localScale; _captured = true; }
            transform.localScale = _baseScale * pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_captured) transform.localScale = _baseScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_captured) transform.localScale = _baseScale;
        }

        void OnDisable()
        {
            if (_captured) transform.localScale = _baseScale;
        }
    }

    /// <summary>
    /// Floating translucent soft thumbstick (reference style): low-opacity ghost ring at rest,
    /// snaps to thumb-down inside lower-center play zone, zero visual clutter.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform zoneRect;
        public RectTransform visualRingRect;
        public RectTransform knobRect;
        public Image ringImg;
        public Image outerStrokeImg;
        public Image knobImg;
        public float maxRadius = 86f;

        private Vector2 _homePos = new Vector2(0f, -36f);

        public Vector2 InputVector { get; private set; }

        public static VirtualJoystick Create(Transform parent)
        {
            // Wide invisible touch-capture pad in lower-center (leaves bottom-left backpack & bottom-right buttons free)
            GameObject zoneGo = new GameObject("VirtualJoystickZone", typeof(RectTransform), typeof(Image), typeof(VirtualJoystick));
            zoneGo.transform.SetParent(parent, false);
            RectTransform zrt = zoneGo.GetComponent<RectTransform>();
            zrt.anchorMin = new Vector2(0.5f, 0f);
            zrt.anchorMax = new Vector2(0.5f, 0f);
            zrt.pivot = new Vector2(0.5f, 0.5f);
            zrt.anchoredPosition = new Vector2(0f, 255f);
            zrt.sizeDelta = new Vector2(540f, 410f);

            Image zoneBg = zoneGo.GetComponent<Image>();
            zoneBg.color = new Color(0f, 0f, 0f, 0f); // Invisible raycast catcher
            zoneBg.raycastTarget = true;

            // Floating visual ring
            GameObject ringGo = new GameObject("JoystickRing", typeof(RectTransform), typeof(Image));
            ringGo.transform.SetParent(zoneGo.transform, false);
            RectTransform rrt = ringGo.GetComponent<RectTransform>();
            rrt.anchoredPosition = new Vector2(0f, -36f);
            rrt.sizeDelta = new Vector2(210f, 210f);

            Image rImg = ringGo.GetComponent<Image>();
            rImg.sprite = ResourceBank.GetCircleSprite();
            rImg.color = new Color(0.86f, 0.90f, 0.88f, 0.11f);
            rImg.raycastTarget = false;

            GameObject strokeGo = new GameObject("OuterStroke", typeof(RectTransform), typeof(Image));
            strokeGo.transform.SetParent(ringGo.transform, false);
            RectTransform srt = strokeGo.GetComponent<RectTransform>();
            srt.sizeDelta = new Vector2(214f, 214f);
            srt.anchoredPosition = Vector2.zero;
            Image sImg = strokeGo.GetComponent<Image>();
            sImg.sprite = ResourceBank.GetHollowRingSprite();
            sImg.color = new Color(0.92f, 0.94f, 0.90f, 0.24f);
            sImg.raycastTarget = false;

            // Soft thumb knob
            GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
            knobGo.transform.SetParent(ringGo.transform, false);
            RectTransform krt = knobGo.GetComponent<RectTransform>();
            krt.sizeDelta = new Vector2(82f, 82f);
            krt.anchoredPosition = Vector2.zero;

            Image kImg = knobGo.GetComponent<Image>();
            kImg.sprite = ResourceBank.GetCircleSprite();
            kImg.color = new Color(0.95f, 0.94f, 0.88f, 0.34f);
            kImg.raycastTarget = false;

            VirtualJoystick vj = zoneGo.GetComponent<VirtualJoystick>();
            vj.zoneRect = zrt;
            vj.visualRingRect = rrt;
            vj.knobRect = krt;
            vj.ringImg = rImg;
            vj.outerStrokeImg = sImg;
            vj.knobImg = kImg;
            return vj;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                zoneRect, eventData.position, eventData.pressEventCamera, out Vector2 pt))
            {
                pt.x = Mathf.Clamp(pt.x, -165f, 165f);
                pt.y = Mathf.Clamp(pt.y, -105f, 105f);
                visualRingRect.anchoredPosition = pt;
            }
            SetAlphaState(true);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                visualRingRect, eventData.position, eventData.pressEventCamera, out Vector2 localPt))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPt, maxRadius);
                knobRect.anchoredPosition = clamped;
                InputVector = clamped / maxRadius;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            knobRect.anchoredPosition = Vector2.zero;
            visualRingRect.anchoredPosition = _homePos;
            InputVector = Vector2.zero;
            SetAlphaState(false);
        }

        private void SetAlphaState(bool active)
        {
            if (ringImg != null) ringImg.color = new Color(0.86f, 0.90f, 0.88f, active ? 0.22f : 0.11f);
            if (outerStrokeImg != null) outerStrokeImg.color = new Color(0.96f, 0.94f, 0.88f, active ? 0.56f : 0.24f);
            if (knobImg != null) knobImg.color = new Color(0.98f, 0.95f, 0.86f, active ? 0.72f : 0.34f);
        }

        void OnDisable()
        {
            if (knobRect != null) knobRect.anchoredPosition = Vector2.zero;
            if (visualRingRect != null) visualRingRect.anchoredPosition = _homePos;
            InputVector = Vector2.zero;
            SetAlphaState(false);
        }
    }
}
