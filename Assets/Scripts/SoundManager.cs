using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("References (Auto-found if empty)")]
    public GameManager gameManager;
    public PlayerMeleeAttack playerAttack;
    public PlayerHealth playerHealth;

    [Header("Music Clips")]
    public AudioClip bgmClip;          // Plays during StartMenu and Playing
    public AudioClip victoryClip;      // Overrides BGM on Victory
    public AudioClip defeatClip;       // Overrides BGM on Defeat

    [Header("Sound Effect Clips")]
    public AudioClip attackSwingClip;  // Plays when player swings
    public AudioClip enemyHitClip;     // Plays when swing connects with enemy
    public AudioClip playerHurtClip;   // Plays when player takes damag

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 0.85f;
    public bool loopEndScreenMusic = true;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private float lastHitSfxTime = -1f;

    void Awake()
    {
        // Auto-create two dedicated AudioSources so no manual component setup is needed
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f; // 2D global audio

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    void Start()
    {
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (playerAttack == null) playerAttack = FindFirstObjectByType<PlayerMeleeAttack>();
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (gameManager != null)
        {
            gameManager.OnGameStateChanged += HandleGameStateChanged;
            // Sync music immediately on frame 1
            HandleGameStateChanged(gameManager.CurrentState);
        }

        if (playerAttack != null)
        {
            playerAttack.OnAttackFired += PlayAttackSwing;
        }
        EnemyHealth.OnAnyEnemyDamaged += PlayEnemyHit;

        if (playerHealth != null)
        {
            playerHealth.OnDamaged += PlayPlayerHurt;
        }
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        musicSource.volume = musicVolume;

        switch (state)
        {
            case GameManager.GameState.StartMenu:
            case GameManager.GameState.Playing:
                // Keep BGM playing seamlessly from StartMenu into Playing; restart only if returning from Victory/Defeat
                PlayMusic(bgmClip, true);
                break;

            case GameManager.GameState.Victory:
                PlayMusic(victoryClip, loopEndScreenMusic);
                break;

            case GameManager.GameState.Defeat:
                PlayMusic(defeatClip, loopEndScreenMusic);
                break;
        }
    }

    private void PlayMusic(AudioClip clip, bool loop)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    private void PlayAttackSwing()
    {
        if (attackSwingClip != null)
        {
            sfxSource.PlayOneShot(attackSwingClip, sfxVolume);
        }
    }

    private void PlayEnemyHit()
    {
        // Tiny cooldown prevents loud audio stacking if one cleave hits multiple enemies at once
        if (enemyHitClip != null && Time.time - lastHitSfxTime >= 0.05f)
        {
            lastHitSfxTime = Time.time;
            sfxSource.PlayOneShot(enemyHitClip, sfxVolume);
        }
    }

    private void PlayPlayerHurt()
    {
        if (playerHurtClip != null)
        {
            sfxSource.PlayOneShot(playerHurtClip, sfxVolume);
        }
    }

    void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnGameStateChanged -= HandleGameStateChanged;
        }

        if (playerAttack != null)
        {
            playerAttack.OnAttackFired -= PlayAttackSwing;
        }
        EnemyHealth.OnAnyEnemyDamaged -= PlayEnemyHit;

        if (playerHealth != null)
        {
            playerHealth.OnDamaged -= PlayPlayerHurt;
        }
    }
}