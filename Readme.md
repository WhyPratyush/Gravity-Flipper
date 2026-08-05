# Gravity Flipper

## Overview
Gravity Flipper is a 2D endless runner developed in Unity. The project emphasizes clean architectural systems, deterministic procedural generation, and a responsive, hardware-inspired retro UI. 

## Core Features

* **Deterministic Level Generation:** Implemented a coordinate-based chunk spawning system that calculates exact instantiation vectors. This prevents floating-point inaccuracies and ensures seamless environmental generation regardless of the player's velocity or physics-based dash mechanics.
* **Persistent Local Storage:** Integrated a high-score caching system utilizing Unity's PlayerPrefs class to read and write state data directly to the local machine's registry, complete with dynamic UI updates upon record-breaking runs.
* **Engine-Native Asset Composition:** Constructed high-contrast, multi-layered 2D objects (such as collectibles) entirely within the engine using nested SpriteRenderers and sorting layer hierarchies, bypassing the need for complex external graphical assets.
* **Responsive UI Architecture:** Built a modular UI utilizing TextMeshPro and Unity's Canvas Scaler. The interface is hard-anchored and configured to dynamically scale based on a 1080p reference resolution, preventing element overlap across different monitor aspect ratios.
* **Frame-Independent Animation:** Engineered lightweight C# behaviors using `unscaledDeltaTime` to manage optical 2D rotations and visual effects, ensuring UI consistency irrespective of the core physics time scale.
* **Optimized Memory Management:** The procedural generation system utilizes a queue-based cleanup protocol to systematically destroy legacy environmental chunks, maintaining a strict memory footprint during extended gameplay sessions.

## Technical Stack
* **Engine:** Unity 2D
* **Language:** C#
* **Version Control:** Git (Configured with standard Unity ignore rules to exclude temporary cache and Library directories)

## Installation and Setup
1. Clone the repository to your local machine.
2. Open Unity Hub and select "Add project from disk".
3. Navigate to the cloned repository folder and select it.
4. Open `SampleScene` (or `MainMenu`) located in the `Assets/Scenes` directory.
5. Press Play in the Unity Editor to initialize the game.

## Project Structure
* **Assets/Scripts:** Contains all C# game logic, including the Game Manager, Chunk Spawner, and UI controllers.
* **Assets/Prefabs:** Houses the modular environmental chunks and layered 2D world objects.
* **Assets/Scenes:** Contains the Main Menu and Core Gameplay scenes.