using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ชนิดของเสียงประกอบทั้งหมดในเกม
public enum Sfx
{
    Shoot, Nova, Hit, EnemyDie, TankDie, Gem, LevelUp, Select, Click, Hurt, GameOver, Win
}

// จัดการเสียงประกอบและเพลง: เรียกใช้ได้จากทุกที่ด้วย SoundManager.Play(Sfx.Shoot)
public class SoundManager : MonoBehaviour
{
    [System.Serializable]
    private class SoundEntry
    {
        public Sfx id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0f, 0.5f)] public float pitchVariance = 0.05f;
        [Tooltip("เวลาขั้นต่ำระหว่างการเล่นเสียงเดียวกัน กันเสียงซ้อนกันจนแตก")]
        public float minInterval = 0.03f;
    }

    public static SoundManager Instance { get; private set; }

    [SerializeField] private List<SoundEntry> sounds = new List<SoundEntry>();
    [SerializeField] private AudioClip music;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
    [SerializeField] private int voiceCount = 12;

    // ค้นหาเสียงจากชนิดได้เร็ว (Data Structure: Dictionary)
    private readonly Dictionary<Sfx, SoundEntry> lookup = new Dictionary<Sfx, SoundEntry>();
    private readonly Dictionary<Sfx, float> lastPlayed = new Dictionary<Sfx, float>();
    private AudioSource[] voices;
    private AudioSource musicSource;
    private int nextVoice;
    private bool muted;

    private void Awake()
    {
        Instance = this;

        foreach (SoundEntry s in sounds)
            if (s.clip != null) lookup[s.id] = s;

        voices = new AudioSource[voiceCount];
        for (int i = 0; i < voiceCount; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;
    }

    private void Start()
    {
        if (music != null) musicSource.Play();
    }

    private void Update()
    {
        // กด M เพื่อปิด/เปิดเสียงทั้งหมด
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            muted = !muted;
            AudioListener.volume = muted ? 0f : 1f;
        }
    }

    public static void Play(Sfx id)
    {
        if (Instance != null) Instance.PlayInternal(id);
    }

    public static void StopMusic()
    {
        if (Instance != null) Instance.musicSource.Stop();
    }

    private void PlayInternal(Sfx id)
    {
        if (!lookup.TryGetValue(id, out SoundEntry s)) return;

        // ใช้ unscaledTime เพราะเสียงบางอันเล่นตอนเกมหยุด (timeScale = 0)
        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(id, out float last) && now - last < s.minInterval) return;
        lastPlayed[id] = now;

        AudioSource source = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;

        source.pitch = 1f + Random.Range(-s.pitchVariance, s.pitchVariance);
        source.PlayOneShot(s.clip, s.volume * sfxVolume);
    }
}
