# Killing Machine - 2D Top-Down Vertical Slice (W14)

## How to Run
1. Open the `Build/` folder and run `KillingMachine.exe` (or open `Assets/Scenes/KillingMachineScene.unity` in Unity 6 and press **Play**).
2. **Controls:**
   - **Move:** WASD or Arrow Keys
   - **Aim:** Mouse Cursor
   - **Shoot:** Left Mouse Button
   - **Restart:** Press `R` at any time or after Win/Game Over
3. **Goal:** Survive for 120 seconds (`YOU WIN`) while fighting cybernetic zombies. Your weapon automatically toggles between **Single Shot** (yellow) and **Rapid Fire** (green) every 30 seconds.

## Starting Point
- Started from the course base Unity project structure (`LanternHollow` namespace and `Tuning.cs` pattern), creating a brand-new 2D top-down scene (`KillingMachineScene.unity`) with custom gameplay mechanics, procedural audio, and AI-generated assets based on the *Killing Machine* game briefing.

## AI Agent System
- **Agent Type:** **Simple Reflex / Goal-Based Agent** (`EnemyAI2D.cs`).
- **Why:** Each enemy perceives the player's current position (`target.position`) every frame and moves directly toward that goal state to deal contact damage, without maintaining historical memory or learning models.

## Placeholders & Scope Cuts (Declared)
- **Mechanics omitted for Vertical Slice:** Diegetic wrist-mounted upgrade menu, teammate rescue objective, coin shop, and final boss fight from the original briefing were scoped out to deliver a playable 2-minute survival loop.
- **Visuals & Audio:** Simple geometric sprites are used as placeholders for projectiles; all sound effects and ambient BGM are generated procedurally in `SoundManager.cs` without external audio files.
