using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Tile : MonoBehaviour
{
    #region Variables

    [SerializeField] private int _id;
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private GameObject _cover;
    [SerializeField] private Button _button;
    [SerializeField] private TileData _tileData;
    private bool _isComplete = false;

    [SerializeField] GameObject _ingredientPrefab;

    private Animator _anim;
    [SerializeField] private AnimationClip _clip;
    private float _clipLength;

    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _flipClip;

    public static event Action<int, Tile> onTileSelect;

    #endregion

    #region Init

    private void Start()
    {
        MatchManager.onRoundStart += MatchManager_onRoundStart;
        MatchManager.onLockTiles += MatchManager_onLockTiles;
        MatchManager.onUnlockTiles += MatchManager_onUnlockTiles;

        _anim = GetComponentInChildren<Animator>();

        if (_audioManager == null)
            _audioManager = FindFirstObjectByType<AudioManager>();

        if (_anim == null)
            Debug.LogWarning("The Animator on the Tile prefab is NULL");

        if (_clip != null)
            _clipLength = _clip.length/2; //divide by two so the cover hides mid-flip
    }

    private void OnDisable()
    {
        MatchManager.onRoundStart -= MatchManager_onRoundStart;
        MatchManager.onLockTiles -= MatchManager_onLockTiles;
        MatchManager.onUnlockTiles -= MatchManager_onUnlockTiles;
    }

    public void SetData(TileData data)
    {
        _tileData = data;

        if (_tileData != null)
        {
            var (id, tileName, sprite, ingredientPrefab) = _tileData.GetTileData();

            _id = id;
            _text.text = tileName;
            _image.sprite = sprite;
            _ingredientPrefab = ingredientPrefab;
        }
    }

    #endregion

    #region Events

    private void MatchManager_onUnlockTiles()
    {
        if (!_isComplete)
            _button.enabled = true;
    }

    private void MatchManager_onLockTiles()
    {
        _button.enabled = false;
    }

    private void MatchManager_onRoundStart()
    {
        Destroy(this.gameObject);
    }

    #endregion

    #region Public Functions

    public void OnClick()
    {
        _button.enabled = false;
        
        _anim.SetBool("Flip", true);

        _audioManager.PlayButtonFX(_flipClip);

        onTileSelect?.Invoke(_id, this);

        Invoke("TileFlip", _clipLength);
    }

    public void OnMatchCheck(bool isMatched)
    {
        if (this == null) return; //check if Match Manager is still throwing an error here

        if (!_isComplete)
        {
            if (isMatched)
            {
                _isComplete = true;
            }
            else
            {
                _anim.SetBool("Flip", false);

                Invoke("TileFlip", _clipLength);

                _button.enabled = true;
            }
        }
    }

    public Sprite GetSprite()
    {
        return _image.sprite;
    }

    public GameObject GetIngredientObj()
    {
        return _ingredientPrefab;
    }

    private void TileFlip() //invoked. Do not delete
    {
        if (_cover.activeInHierarchy)
        {
            _cover.SetActive(false);
        }
        else
            _cover.SetActive(true);
    }

    #endregion
}
