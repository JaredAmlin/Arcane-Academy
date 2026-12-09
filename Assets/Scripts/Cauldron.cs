using UnityEngine;

public class Cauldron : MonoBehaviour
{
    [SerializeField] private ParticleSystem[] _particles;
    [SerializeField] private Animator _lightAnim;
    [SerializeField] private Light _light;
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _splashClip;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DropItem"))
        {
            Destroy(other.gameObject);

            _audioManager.PlayButtonFX(_splashClip);

            _lightAnim.SetTrigger("Light");

            foreach(ParticleSystem particles in _particles)
            {
                particles.Play();
            }
        }
    }
}
