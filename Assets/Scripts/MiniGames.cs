using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniGames : MonoBehaviour
{
    [SerializeField] private GameObject rpsPanel;
    [SerializeField] private GameObject ticPanel;
    [SerializeField] private GameObject cricketPanel;
    [SerializeField] private Button[] rpsButtons;
    [SerializeField] private Button[] ticButtons;
    [SerializeField] private Button[] cricketButtons;
    [SerializeField] private UIManager ui;
    private int[] participants;
    private int[] choices;
    private Action<int> finish;
    private int rpsStep;
    private int ticTurn;
    private int[] ticBoard;
    private int cricketFirst;
    private int cricketSecond;
    private int cricketStep; private static int battleCount;
    public int CurrentGame { get; private set; }
    private void Start() { battleCount = 0; ConnectButtons(); }
    public void ConnectButtons()
    {
        for (int i = 0; i < rpsButtons.Length; i++) { int choice = i; rpsButtons[i].onClick.AddListener(() => ChooseRPS(choice)); }
        for (int i = 0; i < ticButtons.Length; i++) { int square = i; ticButtons[i].onClick.AddListener(() => PlayTic(square)); }
        for (int i = 0; i < cricketButtons.Length; i++) { int number = i + 1; cricketButtons[i].onClick.AddListener(() => ChooseCricket(number)); }
    }
    public void StartBattle(int[] players, Action<int> onResult, int type = -1)
    {
        participants = players; finish = onResult;
        CurrentGame = players.Length > 2 ? 0 : (type >= 0 ? type : battleCount++ % 3);
        if (CurrentGame == 0) PlayRPS(); else if (CurrentGame == 1) PlayTicTacToe(); else PlayHandCricket();
    }
    private void PlayRPS()
    {
        choices = new int[participants.Length]; rpsStep = 0;
        Show("Rock Paper Scissors", $"Player {participants[0] + 1}: choose."); rpsPanel.SetActive(true);
    }
    public void ChooseRPS(int choice)
    {
        if (!rpsPanel.activeSelf || participants == null || choices == null || rpsStep >= choices.Length) return;
        choices[rpsStep++] = choice;
        if (rpsStep < participants.Length) { ui.SetBattleInstruction($"Player {participants[rpsStep] + 1}: choose."); return; }
        ResolveRPS();
    }
    private void ResolveRPS()
    {
        int[] count = new int[3];
        foreach (int choice in choices) count[choice]++;
        int winning = -1;
        if (count[0] > 0 && count[1] > 0 && count[2] == 0) winning = 1;
        else if (count[1] > 0 && count[2] > 0 && count[0] == 0) winning = 2;
        else if (count[2] > 0 && count[0] > 0 && count[1] == 0) winning = 0;
        if (winning < 0) { choices = new int[participants.Length]; rpsStep = 0; ui.SetBattleInstruction("Draw! Replay."); return; }
        var winners = new List<int>();
        for (int i = 0; i < participants.Length; i++) if (choices[i] == winning) winners.Add(participants[i]);
        if (winners.Count == 1) { FinishBattle(winners[0]); return; }
        participants = winners.ToArray(); choices = new int[participants.Length]; rpsStep = 0;
        ui.SetBattleInstruction("Tied winners replay!");
    }
    private void PlayTicTacToe()
    {
        ticBoard = new int[9]; ticTurn = 0;
        for (int i = 0; i < ticButtons.Length; i++) { ticButtons[i].interactable = true; ticButtons[i].GetComponentInChildren<Text>().text = ""; }
        Show("Tic-Tac-Toe", $"Player {participants[0] + 1} is X. Player {participants[1] + 1} is O."); ticPanel.SetActive(true);
    }
    public void PlayTic(int index)
    {
        if (!ticPanel.activeSelf || participants == null || ticBoard == null || index < 0 || index >= ticBoard.Length || ticBoard[index] != 0) return;
        ticBoard[index] = ticTurn + 1;
        ticButtons[index].GetComponentInChildren<Text>().text = ticTurn == 0 ? "X" : "O";
        ticButtons[index].interactable = false;
        int winner = CheckTicWinner();
        if (winner >= 0) { FinishBattle(participants[winner]); return; }
        if (Array.TrueForAll(ticBoard, value => value != 0)) { PlayTicTacToe(); ui.SetBattleInstruction("Draw! Replay."); return; }
        ticTurn = 1 - ticTurn;
        ui.SetBattleInstruction($"Player {participants[ticTurn] + 1}, choose a square.");
    }
    private int CheckTicWinner()
    {
        int[,] lines = { { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 }, { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 }, { 0, 4, 8 }, { 2, 4, 6 } };
        for (int i = 0; i < 8; i++)
        {
            int a = lines[i, 0], b = lines[i, 1], c = lines[i, 2];
            if (ticBoard[a] != 0 && ticBoard[a] == ticBoard[b] && ticBoard[a] == ticBoard[c]) return ticBoard[a] - 1;
        }
        return -1;
    }
    private void PlayHandCricket()
    {
        cricketStep = 0;
        Show("Hand Cricket", $"Player {participants[0] + 1}: pick runs secretly."); cricketPanel.SetActive(true);
    }
    public void ChooseCricket(int number)
    {
        if (!cricketPanel.activeSelf || participants == null || cricketStep >= 2) return;
        if (cricketStep == 0) { cricketFirst = number; cricketStep = 1; ui.SetBattleInstruction($"Player {participants[1] + 1}: pick a number."); return; }
        cricketSecond = number; cricketStep = 2;
        bool wicket = cricketFirst == cricketSecond;
        ui.SetBattleInstruction($"P{cricketFirst} vs P{cricketSecond}: " + (wicket ? "Wicket! Player 2 wins." : "Run! Player 1 wins."));
        Invoke(nameof(ResolveCricket), 0.8f);
    }
    private void ResolveCricket() { FinishBattle(participants[cricketFirst == cricketSecond ? 1 : 0]); }
    private void FinishBattle(int winner)
    {
        ui.SetBattleInstruction($"Player {winner + 1} wins!"); Action<int> result = finish; finish = null; result?.Invoke(winner); Invoke(nameof(CloseBattle), 1f);
    }
    private void CloseBattle() { ui.HideBattle(); }
    private void Show(string title, string instruction)
    {
        rpsPanel.SetActive(false); ticPanel.SetActive(false); cricketPanel.SetActive(false);
        ui.ShowBattle(title, instruction);
    }
}
