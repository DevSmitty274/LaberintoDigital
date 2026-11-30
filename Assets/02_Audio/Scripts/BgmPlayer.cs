using UnityEngine;
using UnityEngine.Audio;

public class BgmPlayer : MonoBehaviour
{
    [Header("Mixer")]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerGroup _musicMixerGroup;

    [Header("Parámetros expuestos en el Mixer")]
    [SerializeField] private string _masterVolumeParam = "Master";
    [SerializeField] private string _musicVolumeParam = "Bgm";
    [SerializeField] private string _sfxVolumeParam = "Sfx";

    [Header("Clips de música")]
    [SerializeField] private AudioClip _musica1;
    [SerializeField] private AudioClip _musica2;
    [SerializeField] private AudioClip _track1;

    [Header("Reproducción automática")]
    [SerializeField] private bool _playOnStart = true;
    [SerializeField] private bool _loop = true;

    [Header("Fuente")]
    [SerializeField] private AudioSource _source;

    private void Awake()
    {
        if (_source == null) _source = gameObject.AddComponent<AudioSource>();

        _source.playOnAwake = false;
        _source.loop = _loop;
        _source.spatialBlend = 0f; 
        _source.volume = 1f;    

        if (_musicMixerGroup != null)
            _source.outputAudioMixerGroup = _musicMixerGroup;
    }

    private void Start()
    {
        if (_playOnStart) PlayMusica1();
    }

    public void PlayMusica1(float volume = 1f) => PlayUnico(_musica1, volume);
    public void PlayMusica2(float volume = 1f) => PlayUnico(_musica2, volume);
    public void PlayTrack1(float volume = 1f) => PlayUnico(_track1, volume);

    public void StopMusic()
    {
        _source.Stop();
    }
    private void PlayUnico(AudioClip clip, float volume)
    {
        if (clip == null)
        {
            Debug.LogWarning("El clip es null", this);
            return;
        }

        _source.Stop();
        _source.clip = clip;
        _source.loop = _loop;
        _source.volume = volume;
        _source.Play();

        Debug.Log($"BgmPlayer: reproduciendo '{clip.name}' (isPlaying: {_source.isPlaying}, mute: {_source.mute})", this);
    }
    public void SetMasterVolume(float linear01) => SetMixerVolume(_masterVolumeParam, linear01);
    public void SetMusicVolume(float linear01) => SetMixerVolume(_musicVolumeParam, linear01);
    public void SetSfxVolume(float linear01) => SetMixerVolume(_sfxVolumeParam, linear01);

    private void SetMixerVolume(string param, float linear01)
    {
        if (_audioMixer == null || string.IsNullOrEmpty(param)) return;

        float dB = linear01 <= 0.0001f ? -80f : Mathf.Log10(linear01) * 20f;

        if (!_audioMixer.SetFloat(param, dB))
            Debug.LogWarning($"BgmPlayer: el parámetro '{param}' no está expuesto en el Mixer.", this);
    }
    public float GetMasterVolume() => GetMixerVolume(_masterVolumeParam);
    public float GetMusicVolume() => GetMixerVolume(_musicVolumeParam);
    public float GetSfxVolume() => GetMixerVolume(_sfxVolumeParam);

    private float GetMixerVolume(string param)
    {
        if (_audioMixer == null || string.IsNullOrEmpty(param)) return 1f;

        if (_audioMixer.GetFloat(param, out float dB))
            return dB <= -80f ? 0f : Mathf.Pow(10f, dB / 20f);

        return 1f;
    }
}