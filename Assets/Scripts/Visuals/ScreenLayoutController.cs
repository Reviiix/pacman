using UnityEngine;
using UserInterface;
using Visuals.Logic;

namespace Visuals
{
    /// <summary>
    /// Lays the game out for the screen's shape, at start-up and whenever the screen's size changes: the 16:9 layout on a wide screen, and on a tall one the maze fitted to the width with the HUD above it and the D-pad below it.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class ScreenLayoutController : MonoBehaviour
    {
        [SerializeField] [Tooltip("The canvas scalers to set to the layout's scale, one per canvas.")]
        private PixelPerfectCanvasScaler[] canvasScalers;
        [SerializeField] [Tooltip("The groups that move together as the HUD-and-maze block, such as the playfield and the HUD.")]
        private RectTransform[] blockGroups;
        [SerializeField] [Tooltip("Full-screen panels, such as dialogs, whose centre follows the maze; they grow so they still cover the screen.")]
        private RectTransform[] blockCentredPanels;
        [SerializeField] [Tooltip("The on-screen D-pad: over the game's corner on a wide screen, below the maze on a tall one.")]
        private TouchDPad touchDPad;
        [SerializeField] [Tooltip("The area a wide screen fits, in art pixels.")]
        private Vector2Int landscapeReference = new(512, 288);
        [SerializeField] [Tooltip("The HUD-and-maze block a tall screen fits to its width, in art pixels.")]
        private Vector2Int portraitBlock = new(512, 288);
        [SerializeField] [Tooltip("The largest share of a tall screen's width the D-pad may take.")] [Range(0.2f, 0.9f)]
        private float controlsWidthShare = 0.5f;
        [SerializeField] [Tooltip("Keep tall screens to whole-number scales for the crispest pixels, rather than fitting the maze to the width exactly.")]
        private bool isWholeNumberScaleInPortrait;
        private ScreenLayoutSettings settings;
        private Vector2[] blockGroupPositions;
        private Vector2[] panelPositions;
        private Vector2[] panelSizes;
        private Vector2Int laidOutForScreen;
        private bool isInitialised;

        /// <summary>
        /// Remembers where the moving parts start, prepares the canvas scalers and lays the game out for the current screen.
        /// </summary>
        public void Initialise()
        {
            settings = new ScreenLayoutSettings(landscapeReference, portraitBlock, TouchDPad.ArtSize, controlsWidthShare, isWholeNumberScaleInPortrait);
            foreach (var scaler in canvasScalers) scaler.Initialise();
            blockGroupPositions = new Vector2[blockGroups.Length];
            for (var i = 0; i < blockGroups.Length; i++) blockGroupPositions[i] = blockGroups[i].anchoredPosition;
            panelPositions = new Vector2[blockCentredPanels.Length];
            panelSizes = new Vector2[blockCentredPanels.Length];
            for (var i = 0; i < blockCentredPanels.Length; i++)
            {
                panelPositions[i] = blockCentredPanels[i].anchoredPosition;
                panelSizes[i] = blockCentredPanels[i].sizeDelta;
            }
            isInitialised = true;
            LayOut();
        }

        /// <summary>
        /// Lays the game out again when this canvas changes size because the screen did, such as on rotating a phone or resizing the browser.
        /// </summary>
        private void OnRectTransformDimensionsChange()
        {
            if (!isInitialised || (laidOutForScreen.x == Screen.width && laidOutForScreen.y == Screen.height)) return;
            LayOut();
        }

        /// <summary>
        /// Works out the layout for the screen's size and applies it: the canvases' scale, the HUD-and-maze block's position, the panels' centres and the D-pad's place.
        /// </summary>
        private void LayOut()
        {
            laidOutForScreen = new Vector2Int(Screen.width, Screen.height);
            var hasControls = touchDPad != null && touchDPad.IsShown;
            var layout = ScreenLayout.Calculate(Screen.width, Screen.height, settings, hasControls);
            foreach (var scaler in canvasScalers) scaler.ApplyScale(layout.Scale);
            var offset = new Vector2(0f, layout.BlockOffsetY);
            for (var i = 0; i < blockGroups.Length; i++) blockGroups[i].anchoredPosition = blockGroupPositions[i] + offset;
            for (var i = 0; i < blockCentredPanels.Length; i++)
            {
                blockCentredPanels[i].anchoredPosition = panelPositions[i] + offset;
                blockCentredPanels[i].sizeDelta = panelSizes[i] + new Vector2(0f, 2f * Mathf.Abs(layout.BlockOffsetY));
            }
            if (touchDPad == null) return;
            if (layout.IsPortrait && hasControls) touchDPad.PlaceBelowMaze(layout.ControlsCentre, layout.ControlsSteps);
            else touchDPad.PlaceInCorner(layout.Scale);
        }
    }
}
