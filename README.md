# pacman
A recreation of the original pacman arcade game made with Unity.

Grid System
The grid system generates works in the editor to generate a grid layout for you to create levels with. Grid items can either be blank or walls.
There are two levels, each with its own scene:
- Assets/Scenes/Leon.unity plays Assets/Prefabs/Levels/LEON.prefab, the level on the portfolio site.
- Assets/Scenes/Pacman.unity plays Assets/Prefabs/Levels/ClassicPacMan.prefab, a 17x22 maze like the original's, with all four enemies.

LEON is 31x16 cells whose walls spell LEON; Tools/PixelArt/maps/leon-map.txt is a text copy of it (# wall, . pellet, P power pellet, B bonus, 1 and 2 the two transport pad pairs). Two enemies patrol it: Chase (pink) heads for the player and CutOff (orange) aims ahead of them.

Movement System
MovementManager moves the player and enemies every frame. Each MovingObject advances an unrounded logical position a fixed number of tiles per second and draws the character on the nearest whole art pixel.

Game over
Each enemy has a small trigger collider (EnemyContact); when one touches the player the game ends with a GAME OVER, tap to retry dialog, which reloads the level.

Transport tiles
A TransportPad prefab (or its TransportPad_Gold variant, for a second pair) placed as the first child of a grid tile turns that tile into a transport tile; set each pad's Partner to the other pad of its pair. At start-up ProjectInitializer links them (TransportLinks, plain C# in GridSystem.Transport.Logic) and hands the links to the player's movement: arriving on a pad's tile from another tile moves the player onto its partner's tile, still heading the same way. Enemies walk over pads. In ClassicPacMan the pair sits at the two ends of the side corridor, (1,10) and (15,10). In LEON there are two pairs, one pad inside each letter: azure from the L (4,10) to the O (16,7), and gold from the E (10,5) to the N (26,9). The linking rules are unit tested in Assets/Tests/EditMode (Window > General > Test Runner, or `unity command test run --mode editor`).
Power pellets
The four corner pellets are power pellets (the PowerPellet prefab, a Pellet variant). Eating one starts PowerMode (in GRP_GameManagers) for 5 seconds: the player and enemies swap colours (each CharacterAnimator's powered frames) and an enemy that touches the player is defeated instead. A defeated enemy leaves the board and MovementManager brings it back on its start tile 5 seconds later. The looks flash for the last second, then return to normal. The durations are on PowerMode and MovementManager.

Visuals
The pixel-art presentation (integer canvas scaling, autotiled walls, sprite flipbooks, pickup effects, CRT overlays and the stepped fade from black when a level starts) lives in Assets/Scripts/Visuals. The art source, toolchain and style guide are in Tools/PixelArt.

Audio
Sound effects are original chiptune sounds synthesised by Tools/Audio (see its README) into Assets/Audio/SFX. SoundEffects in Assets/Scripts/Audio plays them from the pellet, pickup, power-mode start and end, pause and win events and the level start.

Project Initialiser
Handles the order of game initialisation. Allows for better debugging of race conditions by giving granular control over order or initialisation. Also gives an easy way to inject dependencies.

# Coding standards
Every change follows the Unity coding standards in the unity-coding-standards submodule (Reviiix/unity-coding-standards). After cloning, fetch it with `git submodule update --init`. The target platform is WebGL (see Web build). Older code predates some of the rules (it uses Singleton<T> instances rather than a service locator); it is brought in line when it is changed for other reasons.

# Abstractions
Singleton
A type singleton abstract class. Inheritors will follow the singleton pattern.
# Web build
The game is built for WebGL to run inside the portfolio site's player (an iframe whose shape changes with the page and full screen).
- Template: Assets/WebGLTemplates/Portfolio fills the frame, shows a loading percentage and loads nothing from other sites (the site's Content-Security-Policy blocks that). Player Settings select it.
- Settings: Brotli compression, no decompression fallback, data caching on, explicitly thrown exceptions only, engine code stripping and Medium managed stripping, hardware statistics off, Name Files As Hashes on (each build file is named after its contents, so a cache can never serve an old one after an update).
- Fit: ScreenLayoutController (on GRP_UserInterface) lays the game out at start-up and whenever the screen's size changes, using the plain C# ScreenLayout (unit tested) and telling each PixelPerfectCanvasScaler its scale. Each scene sets the area it fits (Landscape Reference and Portrait Block): 512x288 in Leon, 288x392 in Pacman. A screen as wide as it is tall or wider fits that area at whole-number scales for crisp pixels (LEON is 3x on a 1920x1080 screen), shrinking to fit exactly when the screen is smaller than the area, with the touch D-pad drawn faintly over the bottom-right of the game. A taller screen (an upright phone) fits the HUD and maze to its width exactly (tick Is Whole Number Scale In Portrait for whole numbers instead), moves GRP_Playfield and GRP_HUD up together, centres the dialogs and pause overlay on the maze, and puts the D-pad, larger and more solid, in the space below the maze; without touch the maze is centred. The page frame can be any shape; the layout never rotates the canvas, so touch input maps directly.
- Controls: arrow keys or WASD, swipe or the on-screen D-pad (bottom-right, shown only on touch screens) on phones and tablets, P to pause, M or the speaker button in the HUD's top-right to mute (never Esc, which the site uses to leave the game). The game also pauses when it loses focus, and the game-complete and game-over dialogs restart the level.
- Sound: browsers only let audio play after a click, tap or key press in the game's page, so the start jingle waits for that (and is skipped after four seconds) and earlier effects are silent.
- Build: File > Build Profiles > Web, with both scenes ticked in the Scene List and the one to open first at the top (Leon for the portfolio site; restarting a level needs its scene in the list), output Builds/WebGL (ignored by git). Empty that folder first: the file names change, so old files are not overwritten. Then replace index.html and Build/ in the site's public/games/pac-man/ folder with the new ones.
