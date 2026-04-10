using System;
using TMPro;
using UnityEngine;

namespace Popup
{
    [RequireComponent(typeof(CanvasGroup))]
    public class PopupViewBase : MonoBehaviour, IPopupViewBase
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _descText;
        [SerializeField] private RectTransform _buttonRoot;
        [SerializeField] private ButtonView _button;
        [SerializeField] [Range(0, 5)] private int _maxButtons;

        private void Start() => _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        public void SetTitle(string title) => _titleText.text = title;

        public void SetDescription(string desc) => _descText.text = desc;

        public void Close() => Destroy(gameObject);

        public void AddButton(string btnText, Action callback)
        {
            var btn = Instantiate(_button, _buttonRoot);
            btn.SetText(btnText);
            btn.SetCallback(callback);
        }

        public void SetSortOrder(int index) => _canvas.sortingOrder = index;
    }
}