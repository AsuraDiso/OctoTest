namespace Popup
{
    public interface IPopupService
    {
        void Show(PopupRequest request);
        void Pop();
    }
}