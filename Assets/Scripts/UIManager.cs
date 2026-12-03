using System; using System.Collections; using System.Collections.Generic;
using UnityEngine; using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    private static readonly string[] Questions =
    {
        "Are you single?|A. Yes, because even my mirror looks away.|B. Yes, my crush calls me brother.|C. No, my imaginary girlfriend is very loyal.|D. I'm not single. I'm on permanent free trial.|DEVIL: Even Cupid blocked your number.",
        "What's your biggest achievement?|A. Surviving Monday.|B. Getting a reply without double texting.|C. Opening a textbook before the exam.|D. Making my parents proud... in their dreams.|DEVIL: Your resume is a blank page with confidence issues.",
        "Why does your crush ignore you?|A. I'm their emergency backup's backup.|B. They think I'm customer support.|C. My face activated their airplane mode.|D. They replied once. It was 'Who is this?'|DEVIL: Even spam calls get more attention.",
        "What happens when you look in the mirror?|A. The mirror requests an update.|B. I apologize to my reflection.|C. Face recognition says 'Unknown object'.|D. I turn the lights off out of respect.|DEVIL: The mirror has filed a complaint.",
        "How's your college life?|A. My attendance is a missing person.|B. Assignments are my only committed relationship.|C. My CGPA needs CPR.|D. I'm paying fees to unlock depression DLC.|DEVIL: Your degree is downloading at 1%.",
        "How many real friends do you have?|A. My Wi-Fi router counts, right?|B. My group chat is silent when I speak.|C. Even NPCs avoid my side quests.|D. I have 200 contacts and zero plans.|DEVIL: Your contact list is a museum.",
        "What's your love language?|A. Getting left on read.|B. Overthinking a single emoji.|C. Sending memes instead of feelings.|D. Pretending I don't care for 6 hours.|DEVIL: Your love story is a typing indicator that disappeared.",
        "Why are you always tired?|A. My dreams work overtime.|B. My brain runs 47 background processes.|C. I rest from doing absolutely nothing.|D. Existing has terrible battery optimization.|DEVIL: Even your energy-saving mode needs energy-saving mode.",
        "What's your financial status?|A. My wallet contains historical dust.|B. I check prices for entertainment.|C. My bank balance is a horror story.|D. I split a ₹10 snack into installments.|DEVIL: Even Monopoly money looks down on you.",
        "What's your biggest fear?|A. Someone opening my search history.|B. The teacher saying 'Surprise test'.|C. My crush saying 'You're like family'.|D. My parents asking about my future.|DEVIL: Your future is scarier than this dungeon.",
        "How do you handle rejection?|A. I say 'their loss' and cry later.|B. I become a motivational quote account.|C. I pretend it was a social experiment.|D. I reject myself first to save time.|DEVIL: You got rejected before applying.",
        "What do you do at 3 AM?|A. Replay conversations from 2019.|B. Plan a future I won't start.|C. Stare at the ceiling like it's Netflix.|D. Google whether penguins have knees.|DEVIL: Even your sleep schedule abandoned you.",
        "What's your hidden talent?|A. Making every conversation awkward.|B. Turning easy tasks into disasters.|C. Remembering insults from six years ago.|D. Being online without being available.|DEVIL: Your talent is being the tutorial boss.",
        "How's your coding journey?|A. My code works until someone watches.|B. I create bugs professionally.|C. Stack Overflow raised me.|D. My compiler has trust issues.|DEVIL: Even Hello World refuses to greet you.",
        "What's your relationship with your parents?|A. I'm the family tech support.|B. My marks are their favorite topic.|C. They compare me with every cousin.|D. They think restarting fixes my career.|DEVIL: Your cousin is the final boss.",
        "Why don't you go outside?|A. The sun and I have unresolved issues.|B. My bed has emotional custody.|C. Outside has too many multiplayer interactions.|D. My social battery ships at 0%.|DEVIL: Grass has forgotten your existence.",
        "What do you bring to a relationship?|A. Unresolved character development.|B. A playlist and trust issues.|C. 24/7 emotional tech support.|D. Absolutely elite overthinking skills.|DEVIL: Your red flags have their own parade.",
        "What does your phone say about you?|A. Screen time: please seek sunlight.|B. No notifications, just app updates.|C. Battery health is better than mental health.|D. Storage full of screenshots I'll never open.|DEVIL: Your phone gets more attention than you.",
        "What's your plan after graduation?|A. Become rich somehow.|B. Ask ChatGPT for a career.|C. Pretend LinkedIn is a dating app.|D. Unlock the unemployment achievement.|DEVIL: Your career roadmap says 'Recalculating...'.",
        "What happens when you try flirting?|A. I accidentally say 'Thanks, you too'.|B. My pickup line becomes a police report.|C. I start explaining computer specifications.|D. They ask if I'm feeling okay.|DEVIL: Your rizz has a syntax error.",
        "What's your greatest weakness?|A. I trust 'five more minutes'.|B. I fall for basic human kindness.|C. I procrastinate my procrastination.|D. I believe every new semester will be different.|DEVIL: Even your excuses need excuses.",
        "What is your dream date?|A. Someone voluntarily showing up.|B. A conversation without awkward silence.|C. Sharing fries without financial damage.|D. A date that isn't in my imagination.|DEVIL: Your reservation is for one. Again.",
        "How do you prepare for exams?|A. Pray to every available deity.|B. Watch a 12-hour lecture at 2x speed.|C. Learn the syllabus after entering the hall.|D. Trust the power of last-minute panic.|DEVIL: Your answer sheet needs a miracle, not ink.",
        "What's your biggest flex?|A. I can survive on 2% battery.|B. I know 17 ways to avoid eye contact.|C. I once got a genuine compliment.|D. I have never finished a side project.|DEVIL: Your achievements are still in beta.",
        "What would your ex say about you?|A. Who?|B. Nice person, wrong planet.|C. Thanks for the character development.|D. We never dated. That's the problem.|DEVIL: Your breakup happened before the relationship.",
        "Why are you still awake?|A. Tomorrow's problems arrived early.|B. My pillow is my unpaid therapist.|C. I remembered an embarrassing moment.|D. My brain started a surprise podcast.|DEVIL: Sleep left you on read too.",
        "What's your role in your friend group?|A. The unpaid photographer.|B. The one nobody tells the plan to.|C. The emergency wallet with no money.|D. The comedian whose jokes get ignored.|DEVIL: You're the loading screen of the group.",
        "What do you see in your future?|A. A successful loading animation.|B. More passwords I'll forget.|C. An internship that pays in exposure.|D. A plot twist written by a tired intern.|DEVIL: Even the fortune teller requested a refund.",
        "If life were a game, what would you be?|A. The NPC nobody talks to.|B. The character stuck in the tutorial.|C. The boss defeated by one hit.|D. The player who skipped the instructions.|DEVIL: Your difficulty is set to Hell, but your stats are set to potato.",
        "Why should Hell let you escape?|A. I've already suffered through group projects.|B. My attendance is punishment enough.|C. My crush already sent me here.|D. Even the Devil deserves a break from me.|DEVIL: APPLICATION REJECTED. Hell has decided to keep you for entertainment."
    };
    [SerializeField] private Text[] playerTexts;
    [SerializeField] private Text timerText, turnText, messageText, spinText, questionText, devilText, battleTitleText, battleInstructionText, gameOverText;
    [SerializeField] private Button spinButton, restartButton, menuButton, playAgainButton, gameOverMenuButton;
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private GameObject questionPanel, battlePanel, gameOverPanel;
    [SerializeField] private GameManager game;
    public int CurrentQuestion { get; private set; }
    private readonly List<int> questionOrder = new List<int>();
    private string[] question;
    private void Start()
    {
        spinButton.onClick.AddListener(game.SpinFate); restartButton.onClick.AddListener(game.RestartGame); menuButton.onClick.AddListener(game.GoToMenu);
        playAgainButton.onClick.AddListener(game.RestartGame); gameOverMenuButton.onClick.AddListener(game.GoToMenu);
        for (int i = 0; i < answerButtons.Length; i++) { int choice = i; answerButtons[i].onClick.AddListener(() => AnswerQuestion(choice)); }
        ShuffleQuestions();
    }
    private void ShuffleQuestions()
    {
        questionOrder.Clear(); for (int i = 0; i < Questions.Length; i++) questionOrder.Add(i);
        for (int i = 0; i < questionOrder.Count; i++)
        {
            int j = UnityEngine.Random.Range(i, questionOrder.Count); int value = questionOrder[i];
            questionOrder[i] = questionOrder[j]; questionOrder[j] = value;
        }
    }
    private void Update()
    {
        if (game.Players == null) return;
        int seconds = Mathf.CeilToInt(game.TimeLeft); timerText.text = $"{seconds / 60}:{seconds % 60:00}";
    }
    public void UpdateHUD(GameManager manager)
    {
        for (int i = 0; i < playerTexts.Length; i++)
        {
            playerTexts[i].transform.parent.gameObject.SetActive(i < manager.Players.Length);
            playerTexts[i].text = i < manager.Players.Length ? manager.Players[i].Alive ? $"P{i + 1}  Souls {manager.Players[i].Souls}/5" : $"P{i + 1}  ELIMINATED" : "";
        }
        turnText.text = manager.State == GameManager.GameState.Finished ? "Match Complete" : $"Player {manager.CurrentPlayer + 1}'s turn";
        spinButton.interactable = manager.State == GameManager.GameState.WaitingForSpin;
    }
    public void ShowMessage(string message) { messageText.text = message; }
    public void ShowSpinResult(int steps) { spinText.text = $"Fate Spinner: {steps}"; StartCoroutine(SpinAnimation()); }
    private IEnumerator SpinAnimation()
    {
        for (int i = 0; i < 26; i++) { spinButton.transform.localRotation = Quaternion.Euler(0f, 0f, i * 28f); yield return new WaitForSeconds(0.025f); }
        spinButton.transform.localRotation = Quaternion.identity;
    }
    public void ShowQuestion()
    {
        if (questionOrder.Count == 0) ShuffleQuestions();
        CurrentQuestion = questionOrder[0]; questionOrder.RemoveAt(0);
        question = Questions[CurrentQuestion].Split('|'); questionPanel.SetActive(true); questionText.text = question[0]; devilText.text = "Choose your answer.";
        for (int i = 0; i < answerButtons.Length; i++) { answerButtons[i].interactable = true; answerButtons[i].GetComponentInChildren<Text>().text = question[i + 1]; }
    }
    private void AnswerQuestion(int choice)
    {
        if (!questionPanel.activeSelf || question == null || !answerButtons[choice].interactable) return;
        devilText.text = question[5]; for (int i = 0; i < answerButtons.Length; i++) answerButtons[i].interactable = false;
        StartCoroutine(CloseQuestion());
    }
    private IEnumerator CloseQuestion()
    {
        yield return new WaitForSeconds(1.4f); questionPanel.SetActive(false); game.AnswerQuestion();
    }
    public void ShowBattle(string title, string instruction) { battlePanel.SetActive(true); battleTitleText.text = title; battleInstructionText.text = instruction; }
    public void SetBattleInstruction(string instruction) { battleInstructionText.text = instruction; }
    public void HideBattle() { battlePanel.SetActive(false); }
    public void ShowGameOver(int winner, string reason)
    {
        questionPanel.SetActive(false); battlePanel.SetActive(false); gameOverPanel.SetActive(true);
        gameOverText.text = $"PLAYER {winner + 1} WINS!\n{char.ToUpperInvariant(reason[0]) + reason.Substring(1)}.";
    }
}
