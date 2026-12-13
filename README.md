# Computer Graphics Project - Isometric Combat Arena
*Finalized project title for registered proposal: **Isometric Combat Sandbox (ICS)***
> **Large File Archive:** https://drive.google.com/drive/folders/1Cdz9r4AowZ89EZsu6Nkj7ocKK2kSaCMi?usp=sharing

---
## 1. Environment & Installation
* **Engine Version:** Unity `6000.0.62f1` (Unity 6 LTS — Universal Render Pipeline)
* **Platform:** Windows 64-bit

### Opening the Project in Unity Editor
1. Open **Unity Hub** and ensure Unity `6000.0.62f1` is installed.
2. Click **Add** and select the root project folder (`CG-Project-ICA`).
3. Wait for Unity to import assets and compile shaders (the `Library/` folder will regenerate automatically).
4. In the **Project** window, open `Assets/Scenes/` and double-click the main arena scene.
> **Editor Console Note:** When opening or playing the scene inside the Unity Editor, the Console may log an `Incompatible keyword states` assertion on third-party materials reassigned from `Universal Render Pipeline/Lit` to `CelShader` (which inherits shadow keywords via `UsePass`). This is an Editor-only `SceneView` repaint warning—it does not affect gameplay, custom shader rendering, or the standalone Windows `.exe` build.

---
## 2. How to Run
1. Navigate to the `Build/` folder in the submission archive.
2. Double-click `CG-Project-ICA.exe` to launch the standalone Windows build.
3. On the **Start Menu**, select either **Survival Mode** (survive for 60 seconds - can custom) or **Endless Mode** (survive as long as possible against escalating enemy waves).
4. Use **Replay**, **Switch Mode**, or **Quit** on the Victory/Defeat screens to restart or exit.

---

## 3. Controls & Demo Toggles
### Gameplay Controls
| Input | Action |
| :--- | :--- |
| **`W` `A` `S` `D`** | Move character |
| **Mouse Cursor** | Aim character facing direction |
| **Left Mouse Button (`LMB`)** | Perform melee attack |
| **`Space`** | Dash in movement direction (or facing direction if stationary; cancels active swing) |

### Inspector Demo Toggles 
* **Custom View & Projection Matrices:** Select `Main Camera` in the Hierarchy and toggle **`Use Built In Camera`** on `CameraMatrix.cs` to switch between Unity's default orthographic camera and the custom camera.
* **Custom Cel-Shading & Rim Lighting:** Select any material using `CelShader` and toggle **`Enable Cel Shading`** and **`Enable Rim Lighting`** in the Material Inspector:
  * `Assets/Third Party/RoninAndWeapons/Material/Weapons.mat` — Player character and weapon material
  * `Assets/Third Party/SazenGames/Skeleton/Art/Materials/Skeleton_Mat.mat` & `Falchion_Mat.mat` — Enemy and weapon materials
  * `Assets/Third Party/PolyOne/Rocks Stylized/Materials/Rocks Stylized_M.mat` — Outer boundary rocks material
  * `Assets/Third Party/JTS_StoneLanterns/Materials/mat_lantern_stone_B1.mat` — Arena lanterns material
  * `Assets/Material/Materials/Mat_StoneDark.mat` — Inner arena pebbles material

---

## 4. Code Inventory
All C# scripts and HLSL shaders written for this project are listed below with their file paths and line counts:

| File Path | Lines | Technique / Role |
| :--- | :---: | :--- |
| `Assets/Scripts/CameraMatrix.cs` | 92 | Custom $4 \times 4$ View Matrix ($30^\circ$ pitch, $45^\circ$ yaw) & Orthographic Projection Matrix |
| `Assets/Shader/CelShader.shader` | 172 | Custom URP HLSL shader with cel-shading and Fresnel rim light |
| `Assets/Scripts/PlayerAim.cs` | 52 | Parametric ray-plane ($y = 0$) intersection for cursor aiming |
| `Assets/Scripts/PlayerMovement.cs` | 127 | Custom delta-time velocity integration, input rotation, and dash kinematics |
| `Assets/Scripts/PlayerMeleeAttack.cs` | 132 | Radial distance and dot-product cone hit detection |
| `Assets/Scripts/MeleeEnemyKinematics.cs` | 231 | Enemy state machine, normalized vector pursuit, and dot-product attack cone |
| `Assets/Scripts/HUD/EnemySpawner.cs` | 101 | Polar-coordinate radial spawning clamped within arena bounds and wave pacing |
| `Assets/Scripts/HUD/GameManager.cs` | 127 | Central match state machine (`StartMenu`, `Playing`, `Victory`, `Defeat`) and mode timers |
| `Assets/Scripts/HUD/MatchHUD.cs` | 139 | Event-driven HUD for mode timers, kill counter, and end-of-match UI panels |
| `Assets/Scripts/HUD/PlayerHUD.cs` | 41 | Event-driven player health slider controller |
| `Assets/Scripts/EnemyHealthBar.cs` | 69 | Camera-aligned billboarding world-space health bar |
| `Assets/Scripts/EnemyAnimatorBridge.cs` | 97 | Decoupled event bridge between enemy kinematics/health and Animator states |
| `Assets/Scripts/EnemyHealth.cs` | 58 | Enemy HP management, death state handling, and kill event broadcasting |
| `Assets/Scripts/PlayerHealth.cs` | 38 | Player HP management |
| `Assets/Scripts/IDamageable.cs` | 4 | Damage interface shared across combat entities |
| `Assets/Scripts/SoundManager.cs` | 122 | Event-driven BGM and combat SFX audio manager |

---

## 5. Third-Party Packages & Asset Credits
### Unity Packages (`Packages/manifest.json`) - Auto/Default import
* **Universal Render Pipeline** 
* **Input System** 
* **TextMeshPro**

### 3D Models, Animations & Textures
* **Ground Texture (`Assets/Material/Texture/Ground078_1K-JPG_AmbientOcclusion`):** Created using "Ground078" from ambientCG (`https://ambientcg.com/view?id=Ground078`), licensed under the Creative Commons CC0 1.0 Universal License.
* **Rock Models & Prefabs (`Assets/Third Party/PolyOne`):** Created using "Free Pack - Rocks Stylized" by PolyOne Studio (`https://assetstore.unity.com/packages/3d/environments/free-pack-rocks-stylized-316250`), licensed under the Standard Unity Asset Store EULA.
* **Player Animations (`Assets/Third Party/DoubleL`):** Created using "RPG Animations Pack Free" by DoubleL (`https://assetstore.unity.com/packages/3d/animations/rpg-animations-pack-free-288783`), licensed under the Standard Unity Asset Store EULA (Extension Asset).
* **Player Character & Katana Prefabs (`Assets/Third Party/RoninAndWeapons`):** Created using "Low Poly Ronin and Japanese Weapons Pack" by polymirage (`https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-ronin-and-japanese-weapons-pack-317114`), licensed under the Standard Unity Asset Store EULA (Extension Asset).
* **Enemy & Weapon Prefabs and Animations (`Assets/Third Party/SazenGames`):** Created using "Stylized Low Poly Skeleton" by Sazen Games (`https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/stylized-low-poly-skeleton-306857`), licensed under the Standard Unity Asset Store EULA (Extension Asset).
* **Lantern Prefabs (`Assets/Third Party/JTS_StoneLanterns`):** Created using "Stone Lantern Pack" by Tanuki Digital (`https://assetstore.unity.com/packages/3d/environments/historic/stone-lantern-pack-139776#description`), licensed under the Standard Unity Asset Store EULA (Extension Asset).


### Audio Assets (`Assets/Audio/`)
* **Background Music (`Assets/Audio/boss_battle_10_retro`):** Created using "Boss Battle 10 Retro" from OpenGameArt.org (`https://opengameart.org/content/boss-battle-10-retro`), licensed under the Creative Commons CC0 1.0 Universal License.
* **Hit Impact Sound (`Assets/Audio/hit`):** Created using "35 Wooden Cracks/Hits/Destructions" from OpenGameArt.org (`https://opengameart.org/content/35-wooden-crackshitsdestructions`), licensed under the Creative Commons CC0 1.0 Universal License (modified).
* **Victory Music (`Assets/Audio/victory`):** Created using "Medieval: Victory Theme" from OpenGameArt.org (`https://opengameart.org/content/medieval-victory-theme`), licensed under the Creative Commons CC0 1.0 Universal License.
* **Defeat Music (`Assets/Audio/defeat`):** Created using "Medieval: Defeat Theme" from OpenGameArt.org (`https://opengameart.org/content/medieval-defeat-theme`), licensed under the Creative Commons CC0 1.0 Universal License.
* **Sword Slash Sound (`Assets/Audio/sword sound`):** Created using "3 Melee Sounds" from OpenGameArt.org (`https://opengameart.org/content/3-melee-sounds`), licensed under the Creative Commons CC0 1.0 Universal License.
* **Player Damage Sound (`Assets/Audio/impact`):** Created using "Impact" from OpenGameArt.org (`https://opengameart.org/content/impact`), licensed under the Creative Commons CC0 1.0 Universal License.