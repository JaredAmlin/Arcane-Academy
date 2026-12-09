using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioSource _buttonSource;
    [SerializeField] private AudioSource _backgroundMusicSource;
    [SerializeField] private AudioSource _secondaryBGMusic;
    [SerializeField] private Slider _musicSlider, _soundFXslider;
    private float _elapsedTime;
    private float _elapsedSecondary;
    [SerializeField] private bool _isPlaying = false;
    private float _maxVolume;
    private const string _swapBGMusicRoutine = "SwapBGMusicRoutine";
    private const string _soundTrack = "Soundtrack", _sfx = "SFX";

    private void Start()
    {
        //load saved data from Player Prefs
        AdjustSoundtrackVolume(PlayerPrefs.GetFloat(_soundTrack));
        AdjustSFXVolume(PlayerPrefs.GetFloat(_sfx));

        _maxVolume = _backgroundMusicSource.volume;

        FadeInBackgroundMusic(3f);
    }

    #region Public Methods

    public void AdjustSoundtrackVolume(float volume)
    {
        if (_audioMixer != null)
            _audioMixer.SetFloat(_soundTrack, volume);
    }

    public void AdjustSFXVolume(float volume)
    {
        if (_audioMixer != null)
            _audioMixer.SetFloat(_sfx, volume);
    }

    public void PlayButtonFX(AudioClip clip)
    {
        _buttonSource.PlayOneShot(clip);
    }

    public void ResetAudioLevels()
    {
        _audioMixer.SetFloat(_soundTrack, -4f);
        _audioMixer.SetFloat(_sfx, -2f);
        _musicSlider.value = 0f;
        _soundFXslider.value = 0f;
    }

    public void FadeOutBackgroundMusic(float duration)
    {
        StartCoroutine(FadeOutBGMusic(duration));
    }

    public void FadeInBackgroundMusic(float duration)
    {
        StartCoroutine(FadeInBGMusic(duration));
    }

    public void SwapBGMusic(float duration)
    {
        StopCoroutine(_swapBGMusicRoutine);

        _isPlaying = !_isPlaying;

        StartCoroutine(_swapBGMusicRoutine);
    }

    #endregion

    #region Coroutines

    private IEnumerator FadeOutBGMusic(float duration)
    {
        _elapsedTime = 0f;

        while (_elapsedTime < duration)
        {
            _elapsedTime += Time.deltaTime;
            _backgroundMusicSource.volume = Mathf.Lerp(1f, 0f, _elapsedTime / duration);
            yield return null;
        }

        _backgroundMusicSource.volume = 0f;
        _backgroundMusicSource.Stop();
    }

    private IEnumerator FadeInBGMusic(float duration)
    {
        _elapsedTime = 0f;

        _backgroundMusicSource.volume = 0f;
        _backgroundMusicSource.Play();

        while (_elapsedTime < duration)
        {
            _elapsedTime += Time.deltaTime;
            _backgroundMusicSource.volume = Mathf.Lerp(0f, 1f, _elapsedTime / duration); ;
            yield return null;
        }

        _backgroundMusicSource.volume = 1f;
    }

    private IEnumerator SwapBGMusicRoutine()
    {
        if (_isPlaying)
        {
            _elapsedTime = 0f;

            _secondaryBGMusic.volume = 0f;
            _secondaryBGMusic.Play();

            while (_elapsedTime < 3f)
            {
                _elapsedTime += Time.deltaTime;
                _backgroundMusicSource.volume = Mathf.Lerp(_maxVolume, 0f, _elapsedTime / 3f);
                _secondaryBGMusic.volume = Mathf.Lerp(0f, 1f, _elapsedTime / 3f);
                yield return null;
            }

            _backgroundMusicSource.volume = 0f;
            _backgroundMusicSource.Pause();
            _secondaryBGMusic.volume = 1f;
        }
        else
        {
            _elapsedSecondary = 0f;

            _backgroundMusicSource.volume = 0f;
            _backgroundMusicSource.UnPause();

            while (_elapsedSecondary < 3f)
            {
                _elapsedSecondary += Time.deltaTime;
                _backgroundMusicSource.volume = Mathf.Lerp(0f, _maxVolume, _elapsedSecondary / 3f);
                _secondaryBGMusic.volume = Mathf.Lerp(1f, 0f, _elapsedSecondary / 3f);
                yield return null;
            }

            _secondaryBGMusic.volume = 0f;
            _secondaryBGMusic.Stop();
            _backgroundMusicSource.volume = _maxVolume;
        }
    }

    #endregion
}