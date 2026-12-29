# Hnefatafl with AI Commentators — 3D Ancient Board Game & Local LLM Spectators

![Unity](https://img.shields.io/badge/Unity-6000.0.36f1-black?logo=unity)
![Render Pipeline](https://img.shields.io/badge/URP-17.0.3-blue)
![LLMUnity](https://img.shields.io/badge/LLMUnity-v2.4.2-green)
![Model](https://img.shields.io/badge/LLM-DeepSeek--R1--Distill--Llama--8B-purple)

A 3D Unity adaptation of the ancient Scandinavian board game **Hnefatafl (Tafl)** featuring historically inspired game pieces, a medieval tavern setting, and **local LLM-powered AI spectator commentators** designed to investigate the effect of artificial spectators on player engagement.

> **Research Companion Repository**  
> This repository contains the Unity prototype developed as part of the research project *"The Effect of AI Commentators on Player Engagement"* at the Department of Architecture, Design and Media Technology (Medialogy), Aalborg University, and serves as the code companion to the accompanying publication *(citation details below)*.

---

## Table of Contents

- [Overview & Motivation](#overview--motivation)
- [Key Features](#key-features)
- [AI Spectator Personas](#ai-spectator-personas)
- [Evaluation & Key Findings](#evaluation--key-findings)
- [Getting Started](#getting-started)
- [Repository Structure](#repository-structure)
- [Known Limitations](#known-limitations)
- [Citation & Credits](#citation--credits)
- [Third-Party Assets & Dependencies](#third-party-assets--dependencies)

---

## Overview & Motivation

Digital preservation platforms such as [Ludii](https://ludii.games/) (Digital Ludeme Project) make hundreds of historical board games playable online, but typically present them in minimal 2D interfaces that lack the tactile atmosphere and social presence of playing face-to-face.

This project explores whether combining **higher-fidelity 3D presentation** with **real-time LLM-generated spectator commentary** can improve player engagement with historical board games. Specifically, it investigates the research question:

> *What is the effect of an LLM commentator on players' engagement with historical board games?*

---

## Key Features

- **Copenhagen Hnefatafl (11×11) Ruleset**
  - Rook-style orthogonal movement with highlighted valid moves and restricted king-only squares (center throne and four corner goal squares).
  - Full capture mechanics: custodian (sandwich) capture, **shieldwall / phalanx capture**, and hostile king-only square captures.
  - Win conditions for both sides: White wins by escaping the King to a corner (or exit fort); Black wins by surrounding the King on all four sides.
- **Historically Inspired 3D Visuals**
  - Custom-modeled wooden game board inspired by the Trondheim Tafl board (NTNU Vitenskapsmuseet).
  - Custom-modeled pieces based on Late Iron Age Scandinavian archaeological finds: dark glass attackers, bone defenders, and a bronze-capped bone King.
  - Warm, dimly lit medieval tavern environment built in Unity 6 (URP) with parchment-style UI.
- **Local LLM Spectator Commentary**
  - Powered by [LLMUnity](https://github.com/undreamai/LLMUnity) (`v2.4.2`) running a quantized local model (`DeepSeek-R1-Distill-Llama-8B-Q4_K_M.gguf`) — no external API keys or per-token costs required.
  - Streams commentary in real time into dynamically resizing dialogue bubbles every third turn, incorporating the latest move and capture events.
  - Can be toggled on or off in the in-game **Settings** menu (used for A/B experimental testing).
- **In-Game Tutorial & UI**
  - Parchment-styled main menu, illustrated rules tutorial, turn indicator, win screens, and persistent audio volume settings.

---

## AI Spectator Personas

Every third turn, one of three tavern spectators is randomly selected to comment in character on the latest move and any captures:

| Persona | Portrait | Personality |
| :--- | :---: | :--- |
| **Bjorn** | <img src="Tafl%20boardgame/Assets/objects/UI%20elements/Bjorn.png" alt="Bjorn" width="72" /> | Strategic and analytical |
| **Astrid** | <img src="Tafl%20boardgame/Assets/objects/UI%20elements/Astrid.png" alt="Astrid" width="72" /> | Skeptical and sarcastic |
| **Leif** | <img src="Tafl%20boardgame/Assets/objects/UI%20elements/Leif.png" alt="Leif" width="72" /> | Enthusiastic but inexperienced |

<!-- Optional: Add screenshots of the tavern board and in-game dialogue box here (e.g., docs/images/gameplay.png) -->

---

## Evaluation & Key Findings

The prototype was evaluated in a between-groups user study (**N = 20** university students, aged 20–30; 10 playing with AI commentary and 10 without, plus 1 pilot participant) using the **Game Engagement Questionnaire (GEQ)** (flow, immersion, absorption, presence), think-aloud observations, and post-game interviews:

- **Quantitative Results**: Two-tailed Mann-Whitney U tests (both uncorrected and Bonferroni-corrected across all 18 GEQ items, α = 0.05) showed **no statistically significant difference** in engagement between the AI commentary and non-AI conditions.
- **Qualitative Feedback**:
  - Participants consistently praised the **cosy, immersive 3D visuals** and **intuitive controls**.
  - Some participants found the AI commentators amusing or noted that commentary made them second-guess their moves, while others found the text-only responses easy to miss, occasionally repetitive, or out of sync with the board state due to the constraints of a small quantized local model.
- **Future Directions**: Exploring larger or API-hosted LLMs, voice/TTS delivery instead of text-only bubbles, ambient tavern audio, and broader participant demographics.

---

## Getting Started

### Prerequisites

- **Unity Hub** with **Unity `6000.0.36f1`** (Unity 6) installed
- **Git** with **[Git LFS](https://git-lfs.com/)** enabled (required for `LLMUnity` native libraries in `Assets/StreamingAssets/`)
- Sufficient RAM/VRAM to run a quantized 8B LLM locally (alternatively, the LLM commentator can be disabled in the in-game Settings menu)

### Installation & Setup

1. **Clone the repository (with Git LFS):**
   ```bash
   git lfs install
   git clone https://github.com/IvanNik17/P6AncientBoardGames.git
   cd P6AncientBoardGames
   git lfs pull
   ```

2. **Open the project in Unity:**
   - Open **Unity Hub** → **Add** → **Add project from disk**.
   - Select the `Tafl boardgame` subfolder (not the repository root).
   - Open the project using **Unity `6000.0.36f1`**.

3. **Load the Main Scene:**
   - In the Unity Project window, open `Assets/Scenes/Main Scene.unity`.

4. **Download the Local LLM Model:**
   - Large `.gguf` model weights are not bundled in this repository.
   - Select the `gameManager` GameObject in the `Main Scene` hierarchy.
   - Locate the **LLM** component (configured for `DeepSeek-R1-Distill-Llama-8B-Q4_K_M.gguf` with chat template `deepseek-r1`) and use the **Download model** / **Load model** button provided by LLMUnity.

5. **Run the Game:**
   - Press **Play** in the Unity Editor.
   - Use **Settings** in the main menu to toggle the **AI Commentator** on or off and adjust volume.
   - **Note:** When running with the LLM enabled, wait until `"AI Prompt initialized"` appears in the Unity Console (prompt warmup complete) before exiting Play Mode to avoid an editor crash.

---

## Repository Structure

```text
P6AncientBoardGames/
├── README.md
└── Tafl boardgame/                             # Unity 6 (6000.0.36f1) project root
    ├── Assets/
    │   ├── Scenes/
    │   │   └── Main Scene.unity                # Primary playable scene
    │   ├── scripts/
    │   │   ├── game scripts/grid2 scripts/     # Core Hnefatafl logic (GridScript, GridCell, Movegamepieces,
    │   │   │                                   # KillScript, GameManager, SpawnPieces, UIManager, etc.)
    │   │   ├── llm scripts/
    │   │   │   └── LLMUnity.cs                 # AIBot commentary controller (warmup, persona selection, streaming)
    │   │   └── UI Scripts/                     # Menu, LLM toggle, and volume settings
    │   ├── objects/                            # Custom 3D board & piece models, textures, UI & tutorial art
    │   ├── Audio/                              # Piece movement and page-turn sound effects
    │   ├── LLMUnity/                           # LLMUnity v2.4.2 package
    │   ├── StreamingAssets/                    # Native llama.cpp runtime binaries (Git LFS)
    │   ├── Fries and Seagull/                  # Third-party tavern interior asset pack
    │   └── Fantasy Skybox FREE/                # Third-party skybox asset pack
    ├── Packages/manifest.json                  # Unity package dependencies (URP 17.0.3, Input System, etc.)
    └── ProjectSettings/                        # Unity project configuration
```

---

## Known Limitations

- **Exiting Play Mode**: There is currently no in-game pause/quit button once a match starts (exit via the Unity Editor Play button or `Alt+F4` in a standalone build).
- **Piece Deselection**: Clicking an invalid tile does not deselect a currently selected piece; select another friendly piece to switch selection.
- **Dialogue Box Scaling**: During heavy frame drops while streaming LLM tokens, Unity's layout fitter may occasionally delay resizing a dialogue bubble until the next token arrives.
- **Ambient Audio**: Only piece-movement and UI sound effects are included; ambient tavern audio is left for future work.

---

## Citation & Credits

### Paper Citation

If you use this code or build upon this work, please cite the accompanying paper *(update with final publication details once published)*:

```bibtex
@inproceedings{nikolov2026aicommentators,
  title     = {The Effect of AI Commentators on Player Engagement},
  author    = {Nikolov, Ivan A. and M{\o}ller, Frederik O. and H.-A., Mads},
  booktitle = {Proceedings of ...},
  year      = {2026},
  note      = {Code available at \url{https://github.com/IvanNik17/P6AncientBoardGames}}
}
```

### Original Student Project

This repository is forked from [Frederikmoeller/P6AncientBoardGames](https://github.com/Frederikmoeller/P6AncientBoardGames), originally developed as a 6th-semester Medialogy project (Group A_606, Feb–May 2025) at **Aalborg University**:

- **Authors:** Frederik O. Møller, Mads H.-A.
- **Supervisor:** Ivan A. Nikolov

---

## Third-Party Assets & Dependencies

- **[LLMUnity](https://github.com/undreamai/LLMUnity)** (v2.4.2) by Antonis Makropoulos — local LLM inference inside Unity.
- **DeepSeek-R1** (`DeepSeek-R1-Distill-Llama-8B-Q4_K_M.gguf`) — quantized local language model.
- **[Bar / Interior - Functional Low Poly Assets](https://assetstore.unity.com/packages/3d/props/interior/bar-interior-functional-low-poly-assets-306976)** by Fries and Seagull (Unity Asset Store) — tavern environment props.
- **Fantasy Skybox FREE** (Unity Asset Store) — skybox assets.
- **Digital Ludeme Project / [Ludii](https://ludii.games/)** — historical game preservation reference and Copenhagen Hnefatafl ruleset reference.
