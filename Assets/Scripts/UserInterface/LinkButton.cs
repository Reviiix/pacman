#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine.EventSystems;
#endif
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UserInterface.Logic;

namespace UserInterface
{
    /// <summary>
    /// An email link: shows the address on its labels and opens it in the visitor's mail app when clicked, tapped or submitted. The address is stored as two backwards halves so it never appears whole in the build; in a web build the link opens on the browser's release event, the only place browsers allow it.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class LinkButton : MonoBehaviour
    #if UNITY_WEBGL && !UNITY_EDITOR
        , IPointerDownHandler, ISubmitHandler
    #endif
    {
        private const string MailtoPrefix = "mailto:";
        [SerializeField] [Tooltip("The part of the email address before the @, written backwards, so the address is never stored whole in the build.")]
        private string reversedLocalPart;
        [SerializeField] [Tooltip("The part of the email address after the @, written backwards.")]
        private string reversedDomain;
        [SerializeField] [Tooltip("The texts that show the address; it is written into them at start-up.")]
        private TMP_Text[] addressLabels;
        private string link;

        /// <summary>
        /// Builds the address from its backwards halves, shows it on the labels and gets the link ready to open.
        /// </summary>
        public void Initialise()
        {
            var address = HiddenAddress.Join(reversedLocalPart, reversedDomain);
            foreach (var label in addressLabels) label.SetText(address);
            link = MailtoPrefix + address;
            #if !UNITY_WEBGL || UNITY_EDITOR
            GetComponent<Button>().onClick.AddListener(() => Application.OpenURL(link));
            #endif
        }

        #if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void OpenLinkOnNextRelease(string url);

        /// <summary>
        /// Arms the link to open on the release that follows this press.
        /// </summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) OpenLinkOnNextRelease(link);
        }

        /// <summary>
        /// Arms the link to open when the submit key is released.
        /// </summary>
        public void OnSubmit(BaseEventData eventData)
        {
            OpenLinkOnNextRelease(link);
        }
        #endif
    }
}
