using System; using System.Collections.Generic;
using UnityEngine; using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [System.Serializable] public class PlayerState
    {
        public int Souls = 3, Position; public bool Alive = true;
        public void Reset() { Souls = 3; Position = 0; Alive = true; }
    }
    public enum GameState { WaitingForSpin, Moving, Question, Battle, Finished }
    public PlayerState[] Players; public int CurrentPlayer; public GameState State;
    public float TimeLeft = 60f; public bool[] CollectedSouls = new bool[31];
    [SerializeField] private BoardManager board; [SerializeField] private UIManager ui; [SerializeField] private MiniGames miniGames;
    private int[] battlePlayers;
    private void Start()
    {
        Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
        Players = new PlayerState[Mathf.Clamp(MainMenu.SelectedPlayers, 2, 4)];
        for (int i = 0; i < Players.Length; i++) Players[i] = new PlayerState();
        Array.Clear(CollectedSouls, 0, CollectedSouls.Length);
        CurrentPlayer = 0; State = GameState.WaitingForSpin; AudioManager.PlayMusic("game");
        board.PlacePlayers(); UpdateUI(); ui.ShowMessage("60 seconds! Collect Souls, steal when passing, clash on the same stop, and reach the Gate with 4 Souls on an exact spin.");
    }
    private void Update()
    {
        if (State == GameState.Finished) return;
        TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
        if (TimeLeft <= 0f && State == GameState.WaitingForSpin) FinishByDistance();
    }
    public void SpinFate()
    {
        if (State != GameState.WaitingForSpin || TimeLeft <= 0f) return;
        TakeTurn(UnityEngine.Random.Range(1, 4));
    }
    private void TakeTurn(int steps)
    {
        State = GameState.Moving; AudioManager.PlaySfx("spin"); ui.ShowSpinResult(steps); UpdateUI();
        if (Players[CurrentPlayer].Position + steps > 30)
        { ui.ShowMessage("Exact spin needed to reach the Gate. Stay here and try next turn."); EndTurn(); return; }
        ui.ShowMessage($"Player {CurrentPlayer + 1} moves {steps} stop(s).");
        board.MovePlayer(CurrentPlayer, steps, () => ResolveLanding());
    }
    public void ResolveLanding()
    {
        if (State == GameState.Finished) return;
        var tied = new List<int>();
        for (int i = 0; i < Players.Length; i++) if (Players[i].Alive && Players[i].Position == Players[CurrentPlayer].Position && Players[CurrentPlayer].Position > 0) tied.Add(i);
        if (tied.Count > 1) { battlePlayers = tied.ToArray(); State = GameState.Battle; AudioManager.PlaySfx("battle"); ui.ShowMessage("Same stop! A clash begins."); miniGames.StartBattle(battlePlayers, OnBattleFinished); UpdateUI(); return; }
        if (Players[CurrentPlayer].Position == 30) { TryGate(); return; }
        board.TriggerTile(CurrentPlayer);
    }
    public void AskQuestion()
    {
        State = GameState.Question; ui.ShowQuestion(); UpdateUI();
    }
    public void AnswerQuestion()
    {
        if (State != GameState.Question) return; EndTurn();
    }
    public void FinishSafeStop() { if (State == GameState.Moving) EndTurn(); }
    public void CollectSoul(int index)
    {
        int position = Players[index].Position;
        if (CollectedSouls[position]) { EndTurn(); return; }
        CollectedSouls[position] = true; AddSouls(index, 1); AudioManager.PlaySfx("soul");
        ui.ShowMessage($"Player {index + 1} collected a Soul. Fixed pickups never return."); UpdateUI(); EndTurn();
    }
    public void AddSouls(int index, int amount) { Players[index].Souls = Mathf.Min(5, Players[index].Souls + amount); }
    public void StealOnPass(int thief, int victim)
    {
        if (State == GameState.Finished || !Players[thief].Alive || !Players[victim].Alive) return;
        int stolen = Mathf.Min(1, Mathf.Min(5 - Players[thief].Souls, Players[victim].Souls));
        if (stolen <= 0) return;
        Players[thief].Souls += stolen; Players[victim].Souls -= stolen; AudioManager.PlaySfx("soul");
        ui.ShowMessage($"Player {thief + 1} passed Player {victim + 1} and stole 1 Soul.");
        if (Players[victim].Souls == 0) Eliminate(victim, $"lost all Souls to Player {thief + 1}");
        UpdateUI(); FinishIfOneRemains();
    }
    public void FallInPitfall(int index)
    {
        State = GameState.Moving; Players[index].Alive = false; AudioManager.PlaySfx("trap");
        ui.ShowMessage($"Player {index + 1} fell into the pitfall and is eliminated!"); UpdateUI();
        board.FallPlayer(index, () => { if (CountAlive() == 1) FinishLastStanding(); else EndTurn(); });
    }
    private void OnBattleFinished(int winner)
    {
        AddSouls(winner, 2); AudioManager.PlaySfx("win");
        foreach (int index in battlePlayers) if (index != winner && Players[index].Alive)
        {
            Players[index].Souls = Mathf.Max(0, Players[index].Souls - 1);
            if (Players[index].Souls == 0) Eliminate(index, $"lost the clash to Player {winner + 1}");
        }
        ui.ShowMessage($"Player {winner + 1} wins the clash and gains 2 Souls!"); UpdateUI();
        if (State != GameState.Finished) { FinishIfOneRemains(); if (State != GameState.Finished) EndTurn(); }
    }
    private void Eliminate(int index, string reason)
    {
        Players[index].Alive = false; board.PlacePlayers(); ui.ShowMessage($"Player {index + 1} is eliminated: {reason}.");
    }
    private int CountAlive()
    {
        int count = 0; foreach (GameManager.PlayerState player in Players) if (player.Alive) count++; return count;
    }
    private void FinishIfOneRemains()
    {
        if (CountAlive() == 1) FinishLastStanding();
    }
    private void FinishLastStanding()
    {
        for (int i = 0; i < Players.Length; i++) if (Players[i].Alive) { FinishGame(i, "is the last player standing"); return; }
    }
    private void TryGate()
    {
        GameManager.PlayerState player = Players[CurrentPlayer];
        if (player.Souls < 4)
        { player.Position = 29; board.PlacePlayers(); AudioManager.PlaySfx("trap"); ui.ShowMessage("The Gate needs 4 Souls. Return stronger."); UpdateUI(); EndTurn(); return; }
        FinishGame(CurrentPlayer, $"reached the Gate with {player.Souls} Souls");
    }
    private void EndTurn()
    {
        if (State == GameState.Finished) return;
        if (TimeLeft <= 0f) { FinishByDistance(); return; }
        do { CurrentPlayer = (CurrentPlayer + 1) % Players.Length; } while (!Players[CurrentPlayer].Alive);
        State = GameState.WaitingForSpin; UpdateUI();
    }
    private void FinishByDistance()
    {
        var tied = new List<int>(); int farthest = -1;
        for (int i = 0; i < Players.Length; i++) if (Players[i].Alive)
        {
            if (Players[i].Position > farthest) { farthest = Players[i].Position; tied.Clear(); tied.Add(i); }
            else if (Players[i].Position == farthest) tied.Add(i);
        }
        if (tied.Count == 1) { FinishGame(tied[0], "was farthest ahead when time ran out"); return; }
        int souls = 0; foreach (int i in tied) souls = Mathf.Max(souls, Players[i].Souls);
        tied.RemoveAll(i => Players[i].Souls < souls);
        if (tied.Count == 1) { FinishGame(tied[0], "won the time-up Soul tie"); return; }
        State = GameState.Battle; miniGames.StartBattle(tied.ToArray(), winner => FinishGame(winner, "won the final time-up clash"), 0); UpdateUI();
    }
    private void FinishGame(int winner, string reason) { State = GameState.Finished; AudioManager.PlaySfx("win"); ui.ShowGameOver(winner, reason); UpdateUI(); }
    public void RestartGame() { SceneManager.LoadScene("TheHell"); }
    public void GoToMenu() { SceneManager.LoadScene("MainMenu"); }
    private void UpdateUI() { ui.UpdateHUD(this); board.HighlightCurrentPlayer(); }
}
