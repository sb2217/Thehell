# THE HELL - Trial of Souls

A 2–4 player hot-seat multiplayer survival board game with mini-game clashes, soul stealing, traps, and humorous Devil Q&A encounters, built with **Unity 6000.3.21f1**.

## Gameplay & Mechanics
- **2–4 Players & Souls (`MainMenu`, `GameManager`):** Choose `2`, `3`, or `4` players. Every player begins with `3` Souls (maximum `5`) and `60` seconds on the match clock.
- **Fate Spinner & 30-Stop Board (`BoardManager`):** Spin the Fate Spinner (`1–3` steps per turn) to advance along the 30-stop path:
  - **Steal on Pass:** Passing another player steals `1` Soul from them (eliminating them if their Souls hit `0`).
  - **Soul Pickups:** Stops `1, 6, 9, 13, 16, 19, 22, 27, 28` grant `+1` one-time Soul pickup.
  - **Devil Q&A Tiles:** Stops `2, 8, 14, 20, 26, 29` trigger humorous multiple-choice questions (`UIManager`) with a Devil quip.
  - **Pitfall Trap:** Stop `24` drops the player into the pitfall and eliminates them.
- **Clash Mini-Games (`MiniGames`):** Landing on the same stop as another player starts a battle mini-game—cycling **Rock-Paper-Scissors**, **Tic-Tac-Toe**, and **Hand Cricket** (or RPS for 3+ players). The winner gains `+2` Souls and losers lose `1` Soul.
- **Win Conditions:**
  1. Reach **the Gate (stop `30`)** on an exact spin with at least `4` Souls (arriving with fewer sends you back to stop `29`).
  2. Be the **last player standing**.
  3. Lead in board distance (tie-broken by Souls, then a final clash) when the `60`-second timer expires.

## Project Structure
- `Assets/Scenes/` — `MainMenu.unity`, `TheHell.unity`
- `Assets/Scripts/` — `MainMenu.cs`, `GameManager.cs`, `BoardManager.cs`, `MiniGames.cs`, `UIManager.cs`, `AudioManager.cs`

## Running in Unity
1. Clone this repository and open the folder in **Unity Hub** using **Unity 6000.3.21f1** (or compatible Unity 6 editor).
2. Open `Assets/Scenes/MainMenu.unity` and press **Play**.
