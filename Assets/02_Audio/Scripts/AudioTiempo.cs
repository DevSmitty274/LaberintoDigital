using UnityEngine;
using UnityEngine.Audio;
using TMPro;

public class AudioTiempo : MonoBehaviour
{
    [Header("Detección")]
    [Tooltip("El MISMO TMP_Text que usa el Timer")]
    [SerializeField] private TMP_Text _textoTiempo;

    [Tooltip("El botón (o el panel) que aparece al ganar")]
    [SerializeField] private GameObject _objetoVictoria;

    [Header("Sonido")]
    [SerializeField] private AudioClip _musicaDerrota;
    [SerializeField] private AudioMixerGroup _mixerGroup;
    [SerializeField, Range(0f, 1f)] private float _volumen = 1f;

    [Header("Opcional")]
    [SerializeField] private BgmPlayer _bgmPlayer;

    private AudioSource _source;
    private bool _yaSono;

    void Awake()
    {
        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = false;
        _source.spatialBlend = 0f;
        if (_mixerGroup != null) 
        { 
            _source.outputAudioMixerGroup = _mixerGroup; 
        }
    }

    void Update()
    {
        if (_textoTiempo == null) 
        { 
            return; 
        }

        bool tiempoAgotado = _textoTiempo.text == "00:00";
        bool ganaste = _objetoVictoria != null && _objetoVictoria.activeInHierarchy;

        // Si el botón de victoria está visible y aún no sonó la derrota, no hacemos nada
        if (ganaste && !_yaSono) 
        { 
            return; 
        }

        if (tiempoAgotado && !_yaSono)
        {
            _yaSono = true;
            if (_bgmPlayer != null) 
            { 
                _bgmPlayer.StopMusic(); 
            }
            if (_musicaDerrota != null)
            { 
                _source.PlayOneShot(_musicaDerrota, _volumen); 
            }
        }
        else if (!tiempoAgotado && _yaSono)
        {
            _yaSono = false;
            _source.Stop();
        }
    }
}
