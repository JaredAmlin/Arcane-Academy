using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAudio : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _clickClip;

    private void Start()
    {
        if (_audioManager == null)
            _audioManager = FindFirstObjectByType<AudioManager>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _audioManager.PlayButtonFX(_clickClip);
    }
}
