using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Popup
{
    public class PopupService : IPopupService, IDisposable
    {
        private readonly PopupViewBase _popupPrefab;
        private readonly Stack<IPopupViewBase> _popupStack = new();

        public PopupService(PopupViewBase popupPrefabViewBase) => _popupPrefab = popupPrefabViewBase;
        
        public void Show(PopupRequest request)
        {
            var popup = Object.Instantiate(request.PopupView != null ? request.PopupView : _popupPrefab);
            popup.SetSortOrder(_popupStack.Count);
            
            if (request.Title != null)
                popup.SetTitle(request.Title);
            
            if (request.Description != null)
                popup.SetDescription(request.Description);

            if (request.Buttons != null)
                foreach (var button in request.Buttons) 
                    popup.AddButton(button.Text, button.Callback);
            
            _popupStack.Push(popup);
        }

        public void Pop()
        {
            if (!_popupStack.TryPop(out var view))
                return;
            
            view.Close();
        }

        public void Dispose()
        {
            while (_popupStack.TryPop(out var view)) 
                view.Close();
        }
    }
}