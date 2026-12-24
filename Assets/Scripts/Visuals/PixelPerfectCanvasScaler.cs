using UnityEngine;
using UnityEngine.UI;

namespace Visuals
{
    /// <summary>
    /// Holds its canvas at a constant pixel size and applies the scale the screen layout picks for it, so the pixel art stays crisp.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class PixelPerfectCanvasScaler : MonoBehaviour
    {
        private CanvasScaler canvasScaler;

        /// <summary>
        /// Switches the canvas scaler to constant pixel size, ready for a scale to be applied.
        /// </summary>
        public void Initialise()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        }

        /// <summary>
        /// Sets the canvas to the given number of screen pixels per art pixel.
        /// </summary>
        public void ApplyScale(float scale)
        {
            if (!Mathf.Approximately(canvasScaler.scaleFactor, scale)) canvasScaler.scaleFactor = scale;
        }
    }
}
