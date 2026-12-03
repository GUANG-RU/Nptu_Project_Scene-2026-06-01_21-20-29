using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("此場景要播放的 BGM（若留空則代表靜音）")]
    public AudioClip sceneBGM;

    [Range(0f, 1f)]
    public float volume = 0.4f;

    private AudioSource audioSource;

    private void Awake()
    {
        // 如果場上還沒有 BGMManager，就由自己擔任常駐管理者
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = GetComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.spatialBlend = 0f; // 強制 2D 音效
            audioSource.volume = volume;

            PlayMusic(sceneBGM);
            return;
        }

        // 如果已經有常駐管理者，檢查新場景的曲目是否不同
        if (Instance != this)
        {
            Instance.SetVolume(volume);
            Instance.PlayMusic(sceneBGM);
            Destroy(gameObject); // 銷毀重複的物件，避免聲音疊加
        }
    }

    public void PlayMusic(AudioClip newClip)
    {
        if (newClip == null)
        {
            audioSource.Stop();
            audioSource.clip = null;
            return;
        }

        // 如果是同一首歌且正在播放，就不重頭播，保持無縫延續
        if (audioSource.clip == newClip && audioSource.isPlaying)
        {
            return;
        }

        audioSource.clip = newClip;
        audioSource.Play();
    }

    public void SetVolume(float newVolume)
    {
        volume = newVolume;
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }
}