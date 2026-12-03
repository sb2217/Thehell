using System; using System.Collections; using System.Collections.Generic;
using UnityEngine; using UnityEngine.UI;
public class BoardManager : MonoBehaviour
{
    [SerializeField] private RectTransform[] stops, tokens;
    [SerializeField] private GameManager game; [SerializeField] private UIManager ui;
    public void PlacePlayers()
    {
        for (int i = 0; i < tokens.Length; i++) tokens[i].gameObject.SetActive(i < game.Players.Length && game.Players[i].Alive);
        for (int i = 0; i < game.Players.Length; i++) if (game.Players[i].Alive) PlacePlayer(i);
        HighlightCurrentPlayer();
    }
    public void HighlightCurrentPlayer()
    {
        for (int i = 0; i < game.Players.Length; i++)
        {
            bool current = i == game.CurrentPlayer && game.Players[i].Alive && game.State != GameManager.GameState.Finished;
            tokens[i].Find("Token ring").GetComponent<Image>().color = current ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        }
    }
    public void PlacePlayer(int playerIndex) { tokens[playerIndex].anchoredPosition = GetTokenPosition(playerIndex, game.Players[playerIndex].Position); }
    public void MovePlayer(int playerIndex, int steps, Action onDone) { StartCoroutine(MoveGroup(playerIndex, steps, onDone)); }
    private IEnumerator MoveGroup(int index, int steps, Action onDone)
    {
        GameManager.PlayerState player = game.Players[index]; int end = player.Position + steps;
        for (int step = 0; step < steps; step++)
        {
            int next = player.Position + 1; if (next > end) break;
            Vector2 start = tokens[index].anchoredPosition; player.Position = next; PlacePlayers();
            Vector2 target = tokens[index].anchoredPosition; tokens[index].anchoredPosition = start;
            AudioManager.PlaySfx("step"); yield return SlideToken(index, target);
            if (next != end) for (int other = 0; other < game.Players.Length; other++)
                if (other != index && game.Players[other].Alive && game.Players[other].Position == next) game.StealOnPass(index, other);
            if (game.State == GameManager.GameState.Finished) break;
        }
        if (tokens[index].gameObject.activeSelf) StartCoroutine(PopToken(index)); onDone?.Invoke();
    }
    private IEnumerator SlideToken(int index, Vector2 end)
    {
        Vector2 start = tokens[index].anchoredPosition;
        for (int i = 1; i <= 8; i++) { tokens[index].anchoredPosition = Vector2.Lerp(start, end, i / 8f); yield return new WaitForSeconds(0.018f); }
    }
    private IEnumerator PopToken(int index)
    {
        tokens[index].localScale = new Vector3(1.22f, 1.22f, 1f); yield return new WaitForSeconds(0.08f); tokens[index].localScale = Vector3.one;
    }
    public void FallPlayer(int index, Action onDone)
    {
        Vector2 start = tokens[index].anchoredPosition; StartCoroutine(FallAnimation(index, start, onDone));
    }
    private IEnumerator FallAnimation(int index, Vector2 start, Action onDone)
    {
        for (int i = 1; i <= 10; i++)
        { tokens[index].anchoredPosition = start + new Vector2(0f, -i * 10f); tokens[index].localScale = Vector3.one * (1f - i / 12f); yield return new WaitForSeconds(0.025f); }
        tokens[index].gameObject.SetActive(false); tokens[index].localScale = Vector3.one; onDone?.Invoke();
    }
    public void TriggerTile(int playerIndex)
    {
        int position = game.Players[playerIndex].Position;
        if (position == 24) { StartCoroutine(PulseStop(position)); game.FallInPitfall(playerIndex); return; }
        if (IsQuestion(position)) { StartCoroutine(PulseStop(position)); game.AskQuestion(); return; }
        if (IsSoul(position)) { game.CollectSoul(playerIndex); return; }
        ui.ShowMessage("Safe stop. No Soul here."); game.FinishSafeStop();
    }
    private bool IsQuestion(int p) { return p == 2 || p == 8 || p == 14 || p == 20 || p == 26 || p == 29; }
    private bool IsSoul(int p) { return p == 1 || p == 6 || p == 9 || p == 13 || p == 16 || p == 19 || p == 22 || p == 27 || p == 28; }
    private IEnumerator PulseStop(int position)
    {
        for (int i = 1; i <= 10; i++) { stops[position].localScale = Vector3.one * (1f + Mathf.Sin(i / 10f * Mathf.PI) * 0.25f); yield return new WaitForSeconds(0.02f); }
        stops[position].localScale = Vector3.one;
    }
    private Vector2 GetTokenPosition(int index, int stopIndex)
    {
        var here = new List<int>(); for (int i = 0; i < game.Players.Length; i++) if (game.Players[i].Alive && game.Players[i].Position == stopIndex) here.Add(i);
        int order = here.IndexOf(index); float x = (order - (here.Count - 1) * 0.5f) * 38f;
        return stops[stopIndex].anchoredPosition + new Vector2(x, 24f);
    }
}
