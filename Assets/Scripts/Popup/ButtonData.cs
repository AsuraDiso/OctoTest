using System;

namespace Popup
{
    public readonly struct ButtonData
    {
        public readonly string Text;
        public readonly Action Callback;

        public ButtonData(string text, Action callback)
        {
            Text = text;
            Callback = callback;
        }
    }
}
