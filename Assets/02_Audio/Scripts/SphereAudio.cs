using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(Rigidbody))]
public class SphereAudio : MonoBehaviour
{
    [Header("Mixer")]
    [SerializeField] private AudioMixerGroup _sfxMixerGroup;

    [Header("4 efectos distintos")]
    [SerializeField] private AudioClip[] _sfx = new AudioClip[4];

    [Header("Modo")]
    [SerializeField] private bool _segunDireccion = false;

    [Header("Ajustes")]
    [SerializeField] private float _velocidadMinima = 0.3f; 
    [SerializeField] private float _velocidadMaxima = 5f;  
    [SerializeField] private float _cooldown = 0.08f;   
    [SerializeField, Range(0f, 1f)] private float _volumenBase = 1f;

    private AudioSource _source;
    private float _ultimoSonido;
    private int _ultimoIndice = -1;

    void Awake()
    {
        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.spatialBlend = 0f;
        if (_sfxMixerGroup != null) _source.outputAudioMixerGroup = _sfxMixerGroup;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Solo si choca con una celda del laberinto
        if (collision.collider.GetComponentInParent<MazeCell>() == null) return;

        float velocidad = collision.relativeVelocity.magnitude;
        if (velocidad < _velocidadMinima) return;
        if (Time.time - _ultimoSonido < _cooldown) return;

        int indice = _segunDireccion
            ? IndiceSegunNormal(collision.GetContact(0).normal)
            : IndiceAleatorio();

        AudioClip clip = _sfx[indice];
        if (clip == null) return;

        float volumen = _volumenBase * Mathf.Clamp01(velocidad / _velocidadMaxima);
        _source.PlayOneShot(clip, volumen);
        _ultimoSonido = Time.time;
    }
    private int IndiceAleatorio()
    {
        int i;
        do { i = Random.Range(0, _sfx.Length); }
        while (i == _ultimoIndice && _sfx.Length > 1);

        _ultimoIndice = i;
        return i;
    }
    public void Configurar(AudioClip[] clips, AudioMixerGroup grupo)
{
    _sfx = clips;
    _sfxMixerGroup = grupo;
    if (_source != null && grupo != null) _source.outputAudioMixerGroup = grupo;
}

    // 0 = derecha, 1 = izquierda, 2 = frente, 3 = atrás
    private int IndiceSegunNormal(Vector3 n)
    {
        if (Mathf.Abs(n.x) > Mathf.Abs(n.z))
            return n.x > 0 ? 1 : 0; // la normal apunta hacia la esfera
        return n.z > 0 ? 3 : 2;
    }
}