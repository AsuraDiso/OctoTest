using System.Collections.Generic;
using UnityEngine;

namespace Popup
{
    public class PopupServiceUsage : MonoBehaviour
    {
        [SerializeField] private PopupViewBase popupViewBase;
        private IPopupService _popupService;

        private void Start()
        {
            _popupService = new PopupService(popupViewBase);
            var buttons = new List<ButtonData>
            {
                new(
                    "OK",
                    () => Debug.Log("OK clicked")
                ),
                new(
                    "Cancel",
                    () =>
                    {
                        Debug.Log("Cancel clicked");
                        _popupService.Pop();
                    })
            };

            var req =  new PopupRequest("Test", "Are you sure?", buttons);
            _popupService.Show(req);

            buttons = new List<ButtonData>
            {
                new(
                    "OK2",
                    () => Debug.Log("OK clicked")
                ),
                new(
                    "Cancel2",
                    () =>
                    {
                        Debug.Log("Cancel clicked");
                        _popupService.Pop();
                    })
            };

            req =  new PopupRequest("Test2", "Are you sure?", buttons, popupViewBase);
            _popupService.Show(req);
        }
    }
}