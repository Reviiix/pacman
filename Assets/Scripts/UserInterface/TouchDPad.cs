using Movement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UserInterface
{
    /// <summary>
    /// An on-screen D-pad for touch screens: press or slide a thumb over it to steer. It shows only where touch input exists. On a wide screen it is drawn faintly over the game's corner, scaled in whole pixel-art steps to at most 45% of the screen's shorter side; on a tall one the screen layout puts it, more solid, in the space below the maze.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class TouchDPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        /// <summary>
        /// The D-pad art's width and height at 1x, in art pixels.
        /// </summary>
        public const float ArtSize = 48f;
        [SerializeField] private Image upButton;
        [SerializeField] private Image downButton;
        [SerializeField] private Image leftButton;
        [SerializeField] private Image rightButton;
        [SerializeField] private Sprite buttonSprite;
        [SerializeField] private Sprite pressedSprite;
        [SerializeField] [Range(0.1f, 0.6f)] private float screenFraction = 0.45f;
        [SerializeField] [Range(0f, 0.9f)] private float deadZoneFraction = 0.25f;
        [SerializeField] private bool showWithoutTouch;
        [SerializeField] [Range(0f, 1f)] private float idleOpacity = 0.3f;
        [SerializeField] [Range(0f, 1f)] private float heldOpacity = 0.6f;
        [SerializeField] [Tooltip("How solid the D-pad is at rest when it sits below the maze on a tall screen, where it covers nothing.")] [Range(0f, 1f)]
        private float belowMazeIdleOpacity = 0.8f;
        [SerializeField] [Tooltip("How solid the D-pad is while held when it sits below the maze on a tall screen.")] [Range(0f, 1f)]
        private float belowMazeHeldOpacity = 1f;
        private CanvasGroup group;
        private RectTransform rect;
        private Image pressedButton;
        private MovementManager.Direction? heldDirection;
        private Vector2 cornerAnchorMin;
        private Vector2 cornerAnchorMax;
        private Vector2 cornerPivot;
        private Vector2 cornerPosition;
        private float restingOpacity;
        private float pressedOpacity;

        /// <summary>
        /// Whether the D-pad is shown, which it is only where touch input exists (or when forced for testing).
        /// </summary>
        public bool IsShown => gameObject.activeSelf;

        /// <summary>
        /// Shows the D-pad only on touch devices (or when forced for testing) and remembers its corner placement; the screen layout then places it.
        /// </summary>
        public void Initialise()
        {
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            cornerAnchorMin = rect.anchorMin;
            cornerAnchorMax = rect.anchorMax;
            cornerPivot = rect.pivot;
            cornerPosition = rect.anchoredPosition;
            SetOpacities(idleOpacity, heldOpacity);
            gameObject.SetActive(showWithoutTouch || TouchScreen.IsAvailable);
        }

        /// <summary>
        /// Puts the D-pad faintly over the game's corner, scaled by the whole number that brings it closest to its share of the screen at the given canvas scale, at least 1x.
        /// </summary>
        public void PlaceInCorner(float canvasScale)
        {
            rect.anchorMin = cornerAnchorMin;
            rect.anchorMax = cornerAnchorMax;
            rect.pivot = cornerPivot;
            rect.anchoredPosition = cornerPosition;
            var target = screenFraction * Mathf.Min(Screen.width, Screen.height);
            var steps = Mathf.Max(1, Mathf.FloorToInt(target / (ArtSize * Mathf.Max(0.01f, canvasScale))));
            rect.localScale = new Vector3(steps, steps, 1f);
            SetOpacities(idleOpacity, heldOpacity);
        }

        /// <summary>
        /// Puts the D-pad's centre at a point below the maze, given in art pixels from the screen's centre, at a whole-number size and more solid, since it covers nothing there.
        /// </summary>
        public void PlaceBelowMaze(Vector2 centre, int steps)
        {
            var middle = new Vector2(0.5f, 0.5f);
            rect.anchorMin = middle;
            rect.anchorMax = middle;
            rect.pivot = middle;
            rect.anchoredPosition = centre;
            rect.localScale = new Vector3(steps, steps, 1f);
            SetOpacities(belowMazeIdleOpacity, belowMazeHeldOpacity);
        }

        /// <summary>
        /// Sets how solid the D-pad is at rest and while held, and shows whichever applies now.
        /// </summary>
        private void SetOpacities(float resting, float pressed)
        {
            restingOpacity = resting;
            pressedOpacity = pressed;
            group.alpha = heldDirection.HasValue ? pressedOpacity : restingOpacity;
        }

        /// <summary>
        /// Brightens the D-pad while it is held and steers towards the pressed arm.
        /// </summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            group.alpha = pressedOpacity;
            Steer(eventData);
        }

        /// <summary>
        /// Steers again when the thumb slides onto another arm.
        /// </summary>
        public void OnDrag(PointerEventData eventData)
        {
            Steer(eventData);
        }

        /// <summary>
        /// Releases the pressed arm and fades the D-pad back.
        /// </summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            heldDirection = null;
            Highlight(null);
            group.alpha = restingOpacity;
        }

        /// <summary>
        /// Turns the player towards the arm under the pointer, ignoring the centre, and only when the arm changes.
        /// </summary>
        private void Steer(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out var local)) return;
            var offset = local - rect.rect.center;
            if (offset.magnitude < deadZoneFraction * ArtSize / 2f) return;
            var direction = Mathf.Abs(offset.x) > Mathf.Abs(offset.y)
                ? offset.x > 0f ? MovementManager.Direction.Right : MovementManager.Direction.Left
                : offset.y > 0f ? MovementManager.Direction.Up : MovementManager.Direction.Down;
            if (heldDirection == direction) return;
            heldDirection = direction;
            Highlight(ButtonFor(direction));
            if (MovementManager.Instance != null) MovementManager.Instance.TurnPlayer(direction);
        }

        /// <summary>
        /// Shows one arm as pressed and the rest as released.
        /// </summary>
        private void Highlight(Image button)
        {
            if (pressedButton != null) pressedButton.sprite = buttonSprite;
            pressedButton = button;
            if (pressedButton != null) pressedButton.sprite = pressedSprite;
        }

        /// <summary>
        /// Returns the arm for a direction.
        /// </summary>
        private Image ButtonFor(MovementManager.Direction direction)
        {
            return direction switch
            {
                MovementManager.Direction.Up => upButton,
                MovementManager.Direction.Down => downButton,
                MovementManager.Direction.Left => leftButton,
                _ => rightButton,
            };
        }
    }
}
