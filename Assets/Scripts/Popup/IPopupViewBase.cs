using System;

namespace Popup
{
    public interface IPopupViewBase
    {
        void SetTitle(string title);
        void SetDescription(string desc);
        void Close();
        void AddButton(string btnText, Action callback);
        void SetSortOrder(int index);
    }
}