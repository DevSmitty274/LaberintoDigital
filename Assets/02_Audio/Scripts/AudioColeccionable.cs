using UnityEngine;
using UnityEngine.Audio;

public class AudioColeccionable : MonoBehaviour
{
    [Header("Sonido")]
    [SerializeField] private AudioClip _sonidoRecoger;
    [SerializeField] private AudioMixerGroup _sfxMixerGroup;
    [SerializeField, Range(0f, 1f)] private float _volumen = 0.8f;
    [SerializeField] private Vector2 _rangoPitch = new Vector2(0.95f, 1.1f);

    private AudioSource _source;

    void Awake()
    {
        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.spatialBlend = 0f;
        if (_sfxMixerGroup != null) 
        { 
            _source.outputAudioMixerGroup = _sfxMixerGroup; 
        }
    }

    void OnEnable()
    {
        Coleccionable.OnRecogido += AlRecoger;
    }

    void OnDisable()
    {
        Coleccionable.OnRecogido -= AlRecoger;
    }

    private void AlRecoger(int puntos)
    {
        if (_sonidoRecoger == null) 
        {
            return; 
        }

        _source.pitch = Random.Range(_rangoPitch.x, _rangoPitch.y);
        _source.PlayOneShot(_sonidoRecoger, _volumen);
    }
}
