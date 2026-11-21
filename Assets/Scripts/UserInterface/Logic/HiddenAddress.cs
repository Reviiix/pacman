using System;

namespace UserInterface.Logic
{
    /// <summary>
    /// Builds an email address from its two halves stored backwards, so the whole address never appears in any file the game ships.
    /// </summary>
    public static class HiddenAddress
    {
        /// <summary>
        /// Joins the backwards part before the @ and the backwards part after it into the readable address.
        /// </summary>
        public static string Join(string reversedLocalPart, string reversedDomain)
        {
            return Reverse(reversedLocalPart) + "@" + Reverse(reversedDomain);
        }

        /// <summary>
        /// Returns the text backwards, which also turns a readable half into the form to store.
        /// </summary>
        public static string Reverse(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var characters = text.ToCharArray();
            Array.Reverse(characters);
            return new string(characters);
        }
    }
}
