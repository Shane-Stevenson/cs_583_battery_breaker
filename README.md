# Battery Breaker

**Battery Breaker** is a 2D twin-stick arena shooter created for CS 583. The game focuses on strategic energy management. Players have a limited pool of "Energy Pips" to spend on powerful abilities, requiring them to balance raw firepower with survival.

## 🕹️ Controls
*   **WASD**: Move
*   **Mouse**: Aim
*   **Left Click**: Basic Attack (0 Energy)
*   **Right Click**: Strong Attack (1 Energy - High Damage/Recoil)
*   **Shift**: Dash (1 Energy - Fast burst movement)
*   **Space**: Railgun (2 Energy - Instant piercing beam)
*   **Q**: Instant Bomb (3 Energy - Massive area clear)

## 🚀 Core Features
*   **Energy Management**: A custom "Pip" UI system that tracks resources. Energy refills at the start of each wave.
*   **Scaling Waves**: Enemies increase in health and spawn frequency as waves progress.
*   **Modular Upgrade System**: Built using **ScriptableObjects**, allowing the player to choose 1 of 3 randomized, mutually exclusive upgrades between waves (Max Energy, Fire Rate, Move Speed, or Damage).
*   **Enemy Variety**: 
    *   *Chasers*: Fast, melee-focused.
    *   *Shooters*: Maintain distance and fire projectiles.
    *   *Chargers*: Slow-moving tanks that dash when close.
*   **Game Feel**: Includes "Juice" such as hit-flashes, screen boundaries, knockback physics, and sound variation.

## 🛠️ Technical Implementation
*   **Unity Version**: [Insert your Unity version here, e.g., Unity 6]
*   **Input**: Uses Unity's New Input System.
*   **Physics**: Optimized using the Layer Collision Matrix to prevent projectile/owner clipping.
*   **Architecture**: Implemented a Singleton-based `GameManager`, `WaveManager`, and `SoundManager` for clean system communication.

## 📂 Installation
1. Clone the repository.
2. Open the project folder in Unity Hub.
3. Open `Assets/Scenes/Main.unity`.
4. Press Play.