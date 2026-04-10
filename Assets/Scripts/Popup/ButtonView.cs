using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Popup
{
    public class ButtonView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _text;
        public void SetText(string dataText) => _text.text = dataText;
        public void SetCallback(Action dataCallback) => _button.onClick.AddListener(() => dataCallback());
    }
}
