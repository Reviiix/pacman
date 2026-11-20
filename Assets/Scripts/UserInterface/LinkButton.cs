#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine.EventSystems;
#endif
using UnityEngine;
using UnityEngine.UI;

namespace UserInterface
{
    /// <summary>
    /// Opens a link (such as a mailto: address) when its button is clicked, tapped or submitted; in a web build it opens on the browser's release event, the only place browsers allow it.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class LinkButton : MonoBehaviour
    #if UNITY_WEBGL && !UNITY_EDITOR
        , IPointerDownHandler, ISubmitHandler
    #endif
    {
        [SerializeField] private string url = "mailto:jobs@leonmichaelhiggin.co.uk";

        #if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void OpenLinkOnNextRelease(string link);

        /// <summary>
        /// Arms the link to open on the release that follows this press.
        /// </summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) OpenLinkOnNextRelease(url);
        }

        /// <summary>
        /// Arms the link to open when the submit key is released.
        /// </summary>
        public void OnSubmit(BaseEventData eventData)
        {
            OpenLinkOnNextRelease(url);
        }
        #else
        /// <summary>
        /// Opens the link from the button's click outside web builds.
        /// </summary>
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => Application.OpenURL(url));
        }
        #endif
    }
}
