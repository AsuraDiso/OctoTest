using TMPro;
using UnityEngine;

namespace Characters
{
    public class CharactersView : MonoBehaviour 
    { 
        [SerializeField] private TMP_Text _text;
        public void SetText(string text) => _text.text = text;
    }
}