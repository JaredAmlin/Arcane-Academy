using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Slider _loadSceneSlider;
    [SerializeField] private GameObject _loadingPanel;
    private float _progress;
    private float _targetProgress = 0f;
    private AsyncOperation _asyncLoadScene;

    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(LoadSceneAsync(sceneIndex));
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private IEnumerator LoadSceneAsync(int sceneIndex)
    {
        if (_loadingPanel != null)
            _loadingPanel.SetActive(true);

        if (_loadSceneSlider != null)
            _loadSceneSlider.value = 0f;

        _asyncLoadScene = SceneManager.LoadSceneAsync(sceneIndex);

        _asyncLoadScene.allowSceneActivation = false;

        while (!_asyncLoadScene.isDone)
        {
            _progress = Mathf.Clamp01(_asyncLoadScene.progress / 0.9f);

            _targetProgress = Mathf.MoveTowards(_targetProgress, _progress, Time.deltaTime * 2f);

            if (_loadSceneSlider != null)
                _loadSceneSlider.value = _targetProgress;

            if (_asyncLoadScene.progress >= 0.9f && Mathf.Approximately(_targetProgress, 1f))
            {
                _asyncLoadScene.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
