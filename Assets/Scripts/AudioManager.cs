using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip spin;
    [SerializeField] private AudioClip step;
    [SerializeField] private AudioClip soul;
    [SerializeField] private AudioClip trap;
    [SerializeField] private AudioClip battle;
    [SerializeField] private AudioClip win;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        PlayMusic("menu");
    }

    public static void PlayMusic(string name)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.GetClip(name);
        if (clip == null || clip == Instance.musicSource.clip) return;
        Instance.musicSource.clip = clip;
        Instance.musicSource.loop = true;
        Instance.musicSource.Play();
    }

    public static void PlaySfx(string name)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.GetClip(name);
        if (clip != null) Instance.sfxSource.PlayOneShot(clip);
    }

    private AudioClip GetClip(string name)
    {
        switch (name)
        {
            case "menu": return menuMusic;
            case "game": return gameMusic;
            case "click": return click;
            case "spin": return spin;
            case "step": return step;
            case "soul": return soul;
            case "trap": return trap;
            case "battle": return battle;
            case "win": return win;
            default: return null;
        }
    }
}
