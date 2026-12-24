using NUnit.Framework;
using UnityEngine;
using Visuals.Logic;

namespace Tests.EditMode
{
    /// <summary>
    /// Checks how ScreenLayout lays the game out on wide and tall screens.
    /// </summary>
    public class ScreenLayoutTests
    {
        private const float ArtSize = 48f;
        private static readonly ScreenLayoutSettings Settings = new(new Vector2Int(512, 288), new Vector2Int(512, 288), ArtSize, 0.5f, false);
        private static readonly ScreenLayoutSettings WholeNumberSettings = new(new Vector2Int(512, 288), new Vector2Int(512, 288), ArtSize, 0.5f, true);

        /// <summary>
        /// A 1920x1080 screen keeps the 16:9 layout at 3x, with nothing moved.
        /// </summary>
        [Test]
        public void AWideScreenKeepsTheLandscapeLayoutAtWholeNumberScales()
        {
            var layout = ScreenLayout.Calculate(1920, 1080, Settings, true);
            Assert.IsFalse(layout.IsPortrait);
            Assert.AreEqual(3f, layout.Scale);
            Assert.AreEqual(0f, layout.BlockOffsetY);
        }

        /// <summary>
        /// A landscape screen smaller than the reference shrinks to fit exactly, as before.
        /// </summary>
        [Test]
        public void ASmallWideScreenFitsExactlyBelowOneTimes()
        {
            var layout = ScreenLayout.Calculate(341, 192, Settings, true);
            Assert.AreEqual(Mathf.Min(341f / 512f, 192f / 288f), layout.Scale, 0.0001f);
        }

        /// <summary>
        /// A square screen is treated as landscape.
        /// </summary>
        [Test]
        public void ASquareScreenIsLandscape()
        {
            Assert.IsFalse(ScreenLayout.Calculate(800, 800, Settings, true).IsPortrait);
        }

        /// <summary>
        /// A tall phone screen fits the maze to its width exactly.
        /// </summary>
        [Test]
        public void ATallScreenFitsTheMazeToItsWidth()
        {
            var layout = ScreenLayout.Calculate(1125, 2436, Settings, true);
            Assert.IsTrue(layout.IsPortrait);
            Assert.AreEqual(1125f / 512f, layout.Scale, 0.0001f);
        }

        /// <summary>
        /// With whole numbers kept in portrait, a tall phone screen uses the largest whole-number scale that fits its width.
        /// </summary>
        [Test]
        public void ATallScreenCanKeepToWholeNumberScales()
        {
            Assert.AreEqual(2f, ScreenLayout.Calculate(1125, 2436, WholeNumberSettings, true).Scale);
        }

        /// <summary>
        /// On every tall screen, the controls sit below the maze with a gap, stay on screen and are at least 1x.
        /// </summary>
        [Test]
        public void ControlsSitBelowTheMazeAndOnScreenForEveryTallScreen()
        {
            foreach (var settings in new[] { Settings, WholeNumberSettings })
            {
                for (var width = 200; width <= 1400; width += 37)
                {
                    for (var height = width + 1; height <= width * 3; height += 53)
                    {
                        var layout = ScreenLayout.Calculate(width, height, settings, true);
                        var halfHeight = height / layout.Scale / 2f;
                        var blockBottom = layout.BlockOffsetY - 144f;
                        var blockTop = layout.BlockOffsetY + 144f;
                        var controlsHalf = layout.ControlsSteps * ArtSize / 2f;
                        var context = $"{width}x{height}";
                        Assert.GreaterOrEqual(layout.ControlsSteps, 1, context);
                        Assert.LessOrEqual(blockTop, halfHeight + 1f, context);
                        Assert.Less(layout.ControlsCentre.y + controlsHalf, blockBottom, context);
                        Assert.GreaterOrEqual(layout.ControlsCentre.y - controlsHalf, -halfHeight - 1f, context);
                        Assert.LessOrEqual(controlsHalf * 2f, width / layout.Scale + 0.01f, context);
                    }
                }
            }
        }

        /// <summary>
        /// Positions are whole art pixels, so the pixel art lines up.
        /// </summary>
        [Test]
        public void PortraitPositionsAreWholeArtPixels()
        {
            var layout = ScreenLayout.Calculate(1170, 2532, Settings, true);
            Assert.AreEqual(Mathf.Round(layout.BlockOffsetY), layout.BlockOffsetY);
            Assert.AreEqual(Mathf.Round(layout.ControlsCentre.y), layout.ControlsCentre.y);
        }

        /// <summary>
        /// Without on-screen controls, a tall screen centres the maze and still fits it to the width.
        /// </summary>
        [Test]
        public void WithoutControlsATallScreenCentresTheMaze()
        {
            var layout = ScreenLayout.Calculate(600, 1000, Settings, false);
            Assert.IsTrue(layout.IsPortrait);
            Assert.AreEqual(0f, layout.BlockOffsetY);
            Assert.AreEqual(600f / 512f, layout.Scale, 0.0001f);
            Assert.AreEqual(0, layout.ControlsSteps);
        }
    }
}
