using UnityEngine;
using UnityEngine.Playables;

public class CinematicsManager : MonoBehaviour
{
    [SerializeField] private PlayableDirector _introCinematic;
    [SerializeField] private GameObject _blueWizard;
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _mainMenuCam;
    [SerializeField] private ParticleSystem[] _dragonFire;

    public void PlayIntro()
    {
        _introCinematic.Play();
    }

    public void HideMainMenu()
    {
        _blueWizard.SetActive(true);
        _mainMenuPanel.SetActive(false);
        _mainMenuCam.SetActive(false);
    }

    public void StopDragonVFX()
    {
        foreach(ParticleSystem particle in _dragonFire)
        {
            var main = particle.main;
            main.loop = false;
        }
    }
}
