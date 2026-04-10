using System.Collections.Generic;

namespace Popup
{
    public readonly struct PopupRequest
    {
        public readonly PopupViewBase PopupView;
        public readonly string Title;
        public readonly string Description;
        public readonly List<ButtonData> Buttons;

        public PopupRequest(string title, string description, List<ButtonData> buttons)
        {
            Title = title;
            Description = description;
            Buttons = buttons;
            PopupView = null;
        }

        public PopupRequest(string title, string description, List<ButtonData> buttons, PopupViewBase popupViewBase)
            : this(title, description, buttons)
        {
            PopupView = popupViewBase;
        }
    }
}