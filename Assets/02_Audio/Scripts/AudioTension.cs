using UnityEngine;
using UnityEngine.Audio;
using TMPro;

public class AudioTension : MonoBehaviour
{
    [Header("Detección")]
    [Tooltip("El MISMO TMP_Text que usa el Timer")]
    [SerializeField] private TMP_Text _textoTiempo;

    [Tooltip("El mismo botón o panel que aparece al ganar (el de AudioTiempo)")]
    [SerializeField] private GameObject _objetoVictoria;

    [Header("Sonido")]
    [SerializeField] private AudioClip _sonidoTension;
    [SerializeField] private AudioMixerGroup _mixerGroup;
    [SerializeField, Range(0f, 1f)] private float _volumen = 0.8f;

    [Header("Cuándo empieza")]
    [Tooltip("Suena cuando queden estos segundos o menos")]
    [SerializeField] private int _segundosDeAviso = 60;

    private AudioSource _source;

    void Awake()
    {
        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = true;
        _source.spatialBlend = 0f;
        _source.clip = _sonidoTension;
        _source.volume = _volumen;
        if (_mixerGroup != null) 
        { 
            _source.outputAudioMixerGroup = _mixerGroup; 
        }
    }

    void Update()
    {
        if (_textoTiempo == null || _sonidoTension == null) 
        {
            return; 
        }

        bool ganaste = _objetoVictoria != null && _objetoVictoria.activeInHierarchy;
        int segundos = LeerSegundos(_textoTiempo.text);

        bool debeSonar = !ganaste && segundos > 0 && segundos <= _segundosDeAviso;

        if (debeSonar && !_source.isPlaying)
        {
            _source.Play();
        }
        else if (!debeSonar && _source.isPlaying)
        {
            _source.Stop(); 
        }
    }

   
    private int LeerSegundos(string texto)
    {
        string[] partes = texto.Split(':');
        if (partes.Length != 2) 
        { 
            return -1; 
        }
        if (!int.TryParse(partes[0], out int m)) 
        { 
            return -1; 
        }
        if (!int.TryParse(partes[1], out int s)) 
        { 
            return -1; 
        }
        return m * 60 + s;
    }
}
