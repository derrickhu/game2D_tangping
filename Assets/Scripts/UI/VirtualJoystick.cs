using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using QuarantineTp.Core;

namespace QuarantineTp.UI
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform bgRect;
        public RectTransform knobRect;
        public float maxRadius = 95f;

        public Vector2 InputVector { get; private set; }

        public static VirtualJoystick Create(Transform parent)
        {
            GameObject root = new GameObject("VirtualJoystick", typeof(RectTransform), typeof(Image), typeof(VirtualJoystick));
            root.transform.SetParent(parent, false);
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 270f);
            rt.sizeDelta = new Vector2(240f, 240f);

            Image bgImg = root.GetComponent<Image>();
            bgImg.sprite = ResourceBank.GetCircleSprite();
            bgImg.color = new Color(0.85f, 0.92f, 1f, 0.16f);

            // Inner ring outline feel
            GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
            knobGo.transform.SetParent(root.transform, false);
            RectTransform krt = knobGo.GetComponent<RectTransform>();
            krt.sizeDelta = new Vector2(96f, 96f);
            krt.anchoredPosition = Vector2.zero;

            Image kImg = knobGo.GetComponent<Image>();
            kImg.sprite = ResourceBank.GetCircleSprite();
            kImg.color = new Color(0.92f, 0.96f, 1f, 0.42f);
            kImg.raycastTarget = false;

            VirtualJoystick vj = root.GetComponent<VirtualJoystick>();
            vj.bgRect = rt;
            vj.knobRect = krt;
            return vj;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                bgRect, eventData.position, eventData.pressEventCamera, out Vector2 localPt))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPt, maxRadius);
                knobRect.anchoredPosition = clamped;
                InputVector = clamped / maxRadius;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            knobRect.anchoredPosition = Vector2.zero;
            InputVector = Vector2.zero;
        }

        void OnDisable()
        {
            if (knobRect != null) knobRect.anchoredPosition = Vector2.zero;
            InputVector = Vector2.zero;
        }
    }
}
