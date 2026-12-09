using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SliderEvents : MonoBehaviour, IPointerUpHandler
{
    [SerializeField] private string _key;
    private Slider _slider;

    private void Start()
    {
        _slider = GetComponent<Slider>();

        if (_slider != null)
            _slider.value = PlayerPrefs.GetFloat(_key);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        PlayerPrefs.SetFloat(_key, _slider.value);
    }
}
