using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicVolumeController : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioClip musicClip; // 🎵 Drag your music file here in Inspector
    [Range(0f, 1f)] public float volume = 0.5f; // 🔊 Volume control
    public bool loop = true;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        SetupAudio();
    }

    private void SetupAudio()
    {
        if (musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.loop = loop;
            audioSource.volume = volume;
            audioSource.playOnAwake = true;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("🎵 No music clip assigned to MusicVolumeController!");
        }
    }

    private void Update()
    {
        // Update volume live (so you can change it during play mode)
        if (audioSource != null)
            audioSource.volume = volume;
    }

    // Optional helper methods:
    public void PlayMusic() => audioSource?.Play();
    public void StopMusic() => audioSource?.Stop();
    public void PauseMusic() => audioSource?.Pause();
    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
            audioSource.volume = volume;
    }
}
