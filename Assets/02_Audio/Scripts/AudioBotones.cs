using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioBotones : MonoBehaviour
{
    [SerializeField] private AudioClip _sonidoClick;
    [SerializeField] private AudioMixerGroup _sfxMixerGroup;
    [SerializeField, Range(0f, 1f)] private float _volumen = 0.8f;

    public void Sonar()
    {
        if (_sonidoClick == null) 
        { 
            return; 
        }

        GameObject go = new GameObject("SfxClick");
        DontDestroyOnLoad(go); // sobrevive si el botón carga otra escena

        AudioSource src = go.AddComponent<AudioSource>();
        src.clip = _sonidoClick;
        src.volume = _volumen;
        src.spatialBlend = 0f;
        if (_sfxMixerGroup != null) 
        { 
            src.outputAudioMixerGroup = _sfxMixerGroup; 
        }
        src.Play();

        Destroy(go, _sonidoClick.length + 0.1f);
    }
}
