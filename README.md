# Farmer Run

A 3D endless-runner-style platformer built in **Unity (C#)** for the Video Game Development course at the University of Patras (CEID).

The player stays in place while the world scrolls towards them, creating the feel of a 2D platformer inside a 3D scene. The goal is to jump over obstacles and enemies, keep your lives, and reach the end of each level.

## Features

- **Scrolling world:** objects move towards the player along the X axis (`MoveLeft`), and the background repeats seamlessly (`RepeatBackground`).
- **Obstacles, platforms and enemies**, spawned by a `SpawnManager`.
- **Player controller:** jumping with physics (adjustable jump force and gravity) and Animator-driven animations.
- **Lives system:** 3 lives; enemy hits cost a life, with on-screen lives counter.
- **Game states:** win and lose panels, death animation, restart and next-level buttons.
- **Audio:** looping gameplay music and sound effects for different collisions.
- **Finish condition:** the finish line appears only after the player has passed enough obstacles and enemies.
- **Two levels** with progression between them.

## Controls

| Input             | Action               |
| ----------------- | -------------------- |
| `Space`           | Jump                 |
| Restart button    | Play the level again |
| Next Level button | Go to the next level |

## Scripts

| Script                | Responsibility                                                                                      |
| --------------------- | --------------------------------------------------------------------------------------------------- |
| `PlayerController.cs` | Jumping, collisions, lives, win/lose state, audio                                                   |
| `SpawnManager.cs`     | Spawning obstacles and enemies                                                                      |
| `MoveLeft.cs`         | Moving objects towards the player                                                                   |
| `RepeatBackground.cs` | Looping background                                                                                  |
| `ProgressManager.cs`  | Counts passed platforms, obstacles and enemies, and spawns the finish line once the targets are met |

## Tech

Unity **2022.3.62f2** (Universal Render Pipeline) · C# · TextMeshPro

## Running the project

1. Install Unity Hub and the editor version **2022.3.62f2**.
2. Clone this repository and open the folder in Unity Hub.
3. Open the scene `Assets/Scenes/Level 1.unity` and press Play.

> **Note on assets:** the 3D models and prefabs come from Unity's _Create with Code_ course library (3D assets by Synty Studios, provided for learning and not for commercial use). They are not redistributable and are therefore **not included** in this repository, so the scenes will show missing references until you import that asset pack from Unity Learn / the Unity Asset Store. The gameplay scripts and scenes in this repo were written for the course assignment.

## Author

Konstantina Magalou — University of Patras, Department of Computer Engineering and Informatics (CEID)
