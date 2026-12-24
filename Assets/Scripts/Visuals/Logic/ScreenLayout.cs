using UnityEngine;

namespace Visuals.Logic
{
    /// <summary>
    /// The fixed sizes, in art pixels, that the screen layout is worked out from.
    /// </summary>
    public readonly struct ScreenLayoutSettings
    {
        /// <summary>
        /// The area a landscape screen fits: the HUD and maze with their margins.
        /// </summary>
        public Vector2Int LandscapeReference { get; }

        /// <summary>
        /// The HUD-and-maze block that a portrait screen fits to its width, with the HUD at its top and the maze flush with its bottom.
        /// </summary>
        public Vector2Int PortraitBlock { get; }

        /// <summary>
        /// The width and height of the on-screen controls' art at 1x.
        /// </summary>
        public float ControlsArtSize { get; }

        /// <summary>
        /// The largest share of a portrait screen's width the controls may take.
        /// </summary>
        public float ControlsWidthShare { get; }

        /// <summary>
        /// Whether a portrait screen keeps to whole-number scales (crisper pixels) rather than fitting its width exactly.
        /// </summary>
        public bool IsWholeNumberScaleInPortrait { get; }

        /// <summary>
        /// Creates the settings from the layout's sizes.
        /// </summary>
        public ScreenLayoutSettings(Vector2Int landscapeReference, Vector2Int portraitBlock, float controlsArtSize, float controlsWidthShare, bool isWholeNumberScaleInPortrait)
        {
            LandscapeReference = landscapeReference;
            PortraitBlock = portraitBlock;
            ControlsArtSize = controlsArtSize;
            ControlsWidthShare = controlsWidthShare;
            IsWholeNumberScaleInPortrait = isWholeNumberScaleInPortrait;
        }
    }

    /// <summary>
    /// Where everything goes on one screen size: the canvas scale, how far the HUD-and-maze block moves, and where the controls sit.
    /// </summary>
    public readonly struct ScreenLayoutResult
    {
        /// <summary>
        /// Whether the screen is taller than it is wide, so the controls go below the maze rather than over it.
        /// </summary>
        public bool IsPortrait { get; }

        /// <summary>
        /// Screen pixels per art pixel, for every canvas.
        /// </summary>
        public float Scale { get; }

        /// <summary>
        /// How far, in whole art pixels, the HUD-and-maze block moves up from the screen's centre.
        /// </summary>
        public float BlockOffsetY { get; }

        /// <summary>
        /// Where the centre of the controls goes, in whole art pixels from the screen's centre (portrait only).
        /// </summary>
        public Vector2 ControlsCentre { get; }

        /// <summary>
        /// The whole-number size of the controls' art (portrait only; 0 when there are none).
        /// </summary>
        public int ControlsSteps { get; }

        /// <summary>
        /// Creates a layout result.
        /// </summary>
        public ScreenLayoutResult(bool isPortrait, float scale, float blockOffsetY, Vector2 controlsCentre, int controlsSteps)
        {
            IsPortrait = isPortrait;
            Scale = scale;
            BlockOffsetY = blockOffsetY;
            ControlsCentre = controlsCentre;
            ControlsSteps = controlsSteps;
        }
    }

    /// <summary>
    /// Works out the game's layout from the screen's size in pixels: the 16:9 layout on a wide screen, and on a tall one the maze fitted to the width with the controls in the space below it.
    /// </summary>
    public static class ScreenLayout
    {
        /// <summary>
        /// The smallest gap, in art pixels, kept between the maze, the controls and the screen's edges in portrait.
        /// </summary>
        public const float MinimumGap = 8f;

        /// <summary>
        /// Returns the scale at which a reference size fits a screen: the largest whole number, or the exact fit when it is under 1x or fractions are allowed.
        /// </summary>
        public static float FitScale(int screenWidth, int screenHeight, Vector2 reference, bool isWholeNumbersOnly)
        {
            if (reference.x <= 0f || reference.y <= 0f || screenWidth <= 0 || screenHeight <= 0) return 1f;
            var exactFit = Mathf.Min(screenWidth / reference.x, screenHeight / reference.y);
            if (exactFit < 1f || !isWholeNumbersOnly) return exactFit;
            return Mathf.Max(1f, Mathf.Floor(exactFit));
        }

        /// <summary>
        /// Returns the layout for a screen, with room for the on-screen controls when they are shown.
        /// </summary>
        public static ScreenLayoutResult Calculate(int screenWidth, int screenHeight, ScreenLayoutSettings settings, bool hasControls)
        {
            if (screenHeight <= screenWidth)
            {
                return new ScreenLayoutResult(false, FitScale(screenWidth, screenHeight, settings.LandscapeReference, true), 0f, Vector2.zero, 0);
            }

            var block = settings.PortraitBlock;
            var controlsRoom = hasControls ? settings.ControlsArtSize + 3f * MinimumGap : 0f;
            var scale = FitScale(screenWidth, screenHeight, new Vector2(block.x, block.y + controlsRoom), settings.IsWholeNumberScaleInPortrait);
            if (!hasControls) return new ScreenLayoutResult(true, scale, 0f, Vector2.zero, 0);

            var screenHeightInArtPixels = screenHeight / scale;
            var spare = screenHeightInArtPixels - block.y;
            var largestControls = Mathf.Min(screenWidth / scale * settings.ControlsWidthShare, spare - 3f * MinimumGap);
            var steps = Mathf.Max(1, Mathf.FloorToInt(largestControls / settings.ControlsArtSize));
            var controlsSize = steps * settings.ControlsArtSize;
            var gap = Mathf.Max(0f, (spare - controlsSize) / 3f);
            var blockCentre = Mathf.Round(screenHeightInArtPixels / 2f - gap - block.y / 2f);
            var controlsCentre = Mathf.Round(blockCentre - block.y / 2f - gap - controlsSize / 2f);
            return new ScreenLayoutResult(true, scale, blockCentre, new Vector2(0f, controlsCentre), steps);
        }
    }
}
