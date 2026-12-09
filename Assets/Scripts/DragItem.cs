using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class DragItem : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler, IPointerDownHandler
{
    [SerializeField] private int _id;
    private Image _image;
    private bool _isMatched = false;
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _clickClip;
    [SerializeField] private AudioClip _dropClip;

    public static event Action<bool> onMatchCheck;

    #region Start, OnDisable

    private void Start()
    {
        if (_audioManager == null)
            _audioManager = FindFirstObjectByType<AudioManager>();

        PuzzleManager.onRoundComplete += PuzzleManager_onRoundComplete;
    }

    private void OnDisable()
    {
        PuzzleManager.onRoundComplete -= PuzzleManager_onRoundComplete;
    }

    #endregion

    #region Public Variables

    public void OnBeginDrag(PointerEventData eventData)
    {
        _image.color = Color.gray;
        _image.raycastTarget = false;

        if (_isMatched)
        {
            _isMatched = false;
            onMatchCheck?.Invoke(_isMatched);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _image.color = Color.white;
        _image.raycastTarget = true;

        _audioManager.PlayButtonFX(_dropClip);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _image.transform.SetAsLastSibling();

        _audioManager.PlayButtonFX(_clickClip);
    }

    public int ID()
    {
        return _id;
    }

    public void Init(int id, Sprite sprite, Vector2 size)
    {
        _image = GetComponent<Image>();
        _id = id;
        _image.sprite = sprite;
        _image.rectTransform.sizeDelta = size;
    }

    public void Match()
    {
        _isMatched = true;

        onMatchCheck?.Invoke(_isMatched);
    }

    #endregion

    private void PuzzleManager_onRoundComplete()
    {
        Destroy(this.gameObject);
    }
}
