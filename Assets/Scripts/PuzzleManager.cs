using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Playables;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    #region Variables

    [SerializeField] private Transform _pieceParent;
    [SerializeField] private List<SpriteArray> _puzzleSprites;
    [SerializeField] private GridLayoutGroup _gridLayoutGroup;
    [SerializeField] private PuzzleSlot _puzzleSlotPrefab;
    [SerializeField] private DragItem _puzzlePiecePrefab;
    private int _round = 0;
    private int _matches = 0;
    [SerializeField] private float _sizeMultiplier = 2f;
    [SerializeField] private Sprite[] _totalSprites;

    [SerializeField] private PlayableDirector[] _cinematics;
    [SerializeField] private DeactivateCinematicObjects[] _cinematicsParent;

    [SerializeField] private GameObject _nextRoundPanel, _gameCompletePanel;
    [SerializeField] private TMP_Text _roundTimeText, _gameTimeText, _bestTimeText;

    private float _roundStartTime, _roundTime, _gameCompleteTime; //track time values
    private List<float> _roundCompleteTimes = new List<float>();

    private float _profileFastestTime;

    private const string _savedProfile = "SavedProfile";

    private int _currentProfileID;
    private string _currentProfileName;

    private int _rank;
    [SerializeField] private TMP_Text _rankText;

    [SerializeField] AudioManager _audioManager;

    [SerializeField] private ShaderVariantCollection _dragonDropShaders;

    public static event Action onRoundComplete;

    #endregion

    #region Start, OnDisable

    // Start is called before the first frame update
    void Start()
    {
        if (_dragonDropShaders != null)
            _dragonDropShaders.WarmUp();

        if (PlayerPrefs.HasKey(_savedProfile))
        {
            _currentProfileID = PlayerPrefs.GetInt(_savedProfile);

            string nameKey = $"Profile_{_currentProfileID}_Name";

            string playerName = PlayerPrefs.GetString(nameKey);

            _currentProfileName = playerName;

            string profileFastestTimeKey = $"Profile_{_currentProfileID}_FastestTimeDragonDrop";

            if (PlayerPrefs.HasKey(profileFastestTimeKey))
            {
                _profileFastestTime = PlayerPrefs.GetFloat(profileFastestTimeKey);

                var time = TimeSpan.FromSeconds(_profileFastestTime);
                _bestTimeText.text = "Best Time " + " " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            else
            {
                _profileFastestTime = 9999;
                var time = TimeSpan.FromSeconds(_profileFastestTime);
                _bestTimeText.text = "Best Time " + " " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
        }

        Cursor.lockState = CursorLockMode.Confined; //confine the cursor so the player can't drag tiles off the screen

        DragItem.onMatchCheck += DragItem_onMatchCheck;
    }

    private void OnDisable()
    {
        DragItem.onMatchCheck -= DragItem_onMatchCheck;
    }

    #endregion

    #region Events

    private void DragItem_onMatchCheck(bool isMatched)
    {
        if (isMatched)
        {
            _matches++;
        }
        else
            _matches--;

        if (_matches == _totalSprites.Length)
        {
            onRoundComplete?.Invoke();

            _round++;

            RoundComplete();
        }
        else if (_matches < 0 | _matches > _totalSprites.Length)
        {
            print("Houston...we have a problem." + _matches);
        }
    }

    #endregion

    #region Public Methods

    public void StartGame()
    {
        _totalSprites = _puzzleSprites[_round].GetSprites();

        _nextRoundPanel.SetActive(false);

        _pieceParent.gameObject.SetActive(true);
        _gridLayoutGroup.gameObject.SetActive(true);

        _matches = 0;

        Sprite[] spritesMeasure = _puzzleSprites[_round].GetSprites();
        Sprite sprite = spritesMeasure[0];
        float sliceHeight = sprite.rect.height;
        float texHeight = sprite.texture.height;

        int rows = Mathf.RoundToInt(texHeight / sliceHeight);

        _gridLayoutGroup.cellSize = new Vector2(sprite.rect.width / _sizeMultiplier, sprite.rect.height / _sizeMultiplier);
        _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        _gridLayoutGroup.constraintCount = rows;

        

        for(int i = 0; i < _puzzleSprites[_round].GetSprites().Length; i++)
        {
            PuzzleSlot slot = Instantiate(_puzzleSlotPrefab, _gridLayoutGroup.transform);

            slot.SetID(i);
        }

        for (int i = 0; i < _puzzleSprites[_round].GetSprites().Length; i++)
        {
            Vector2 spawnRange = new Vector2(UnityEngine.Random.Range(-800, 800), UnityEngine.Random.Range(-400, 400));

            DragItem piece = Instantiate(_puzzlePiecePrefab, _pieceParent);

            Sprite[] sprites = _puzzleSprites[_round].GetSprites();

            piece.Init(i, sprites[i], _gridLayoutGroup.cellSize);

            RectTransform rect = piece.gameObject.GetComponent<RectTransform>();

            rect.localPosition = spawnRange;
        }

        if (_round > 0)
        {
            _cinematicsParent[_round - 1].Deactivate();
        }

        _roundStartTime = Time.time; //reset the start time for the round
    }

    public void NextRoundPanel() //called from Signal Emitter on cinematics
    {
        _nextRoundPanel.SetActive(true);
    }

    public void GameCompletePanel()
    {
        GameComplete();

        _gameCompletePanel.SetActive(true);
    }

    public void PlayAgain()
    {
        _gameCompletePanel.SetActive(false);

        _cinematicsParent[_round -1].Deactivate();

        _round = 0;
        _gameCompleteTime = 0f;
        _roundCompleteTimes.Clear();

        StartGame();
    }

    public void SkipCinematic()
    {
        foreach (PlayableDirector director in _cinematics)
        {
            if (director.state == PlayState.Playing)
            {
                director.time = director.duration;
                director.Evaluate();
            }
        }
    }

    #endregion

    #region PrivateMethods

    private void RoundComplete()
    {
        _roundTime = Time.time - _roundStartTime; //calculate time for round

        //add round time to the List of round times
        if (_roundCompleteTimes != null)
            _roundCompleteTimes.Add(_roundTime);

        //display time to complete round
        var time = TimeSpan.FromSeconds(_roundTime);
        _roundTimeText.text = "Round Complete " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

        _pieceParent.gameObject.SetActive(false);
        _gridLayoutGroup.gameObject.SetActive(false);
        _cinematics[_round -1].Play();

        _audioManager.FadeOutBackgroundMusic(3f);
    }

    private void GameComplete()
    {
        if (PlayerPrefs.HasKey(_savedProfile))
        {
            //assign rank ui
            string profileRankKey = $"Profile_{ _currentProfileID}_Rank";
            string profileGameCompleteKey = $"Profile_{_currentProfileID}_PuzzleGameComplete";

            _rank = PlayerPrefs.GetInt(profileRankKey);

            //check to see if the game has already been completed before increasing the profile rank
            if (!PlayerPrefs.HasKey(profileGameCompleteKey)) //game been NOT been completed previously
            {
                PlayerPrefs.SetInt(profileGameCompleteKey, 1);

                _rank++;

                if (_rank > 3)
                    _rank = 3;

                PlayerPrefs.SetInt(profileRankKey, _rank);
                PlayerPrefs.Save();
            }

            switch (_rank)
            {
                case 0:
                    _rankText.text = _currentProfileName + "\n" + "Rank: Novice";
                    break;
                case 1:
                    _rankText.text = _currentProfileName + "\n" + "Rank: Apprentice";
                    break;
                case 2:
                    _rankText.text = _currentProfileName + "\n" + "Rank: Wizard";
                    break;
                case 3:
                    _rankText.text = _currentProfileName + "\n" + "Rank: Grand Master";
                    break;
                default:
                    Debug.LogWarning("There is no case for this profile rank!");
                    break;
            }
        }
        else
        {
            _rankText.text = "Rank: Novice";
            _profileFastestTime = 9999f;
        }

        if (_roundCompleteTimes != null)
        {
            foreach (float roundTime in _roundCompleteTimes)
            {
                _gameCompleteTime += roundTime;
            }
        }
        else
        {
            Debug.LogWarning("The Round Complete Times List is NULL.");
        }

        var time = TimeSpan.FromSeconds(_gameCompleteTime);
        _gameTimeText.text = "Game Complete " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

        FastestGameTime();
    }

    private void FastestGameTime()
    {
        if (_gameCompleteTime < _profileFastestTime)
        {
            _profileFastestTime = _gameCompleteTime;

            if (PlayerPrefs.HasKey(_savedProfile))
            {
                string profileFastestTimeKey = $"Profile_{_currentProfileID}_FastestTimeDragonDrop";

                PlayerPrefs.SetFloat(profileFastestTimeKey, _profileFastestTime);

                var time = TimeSpan.FromSeconds(_profileFastestTime);
                _bestTimeText.text = "Best Time " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

                PlayerPrefs.Save();
            }
            else
            {
                var time = TimeSpan.FromSeconds(_gameCompleteTime);
                _bestTimeText.text = "Best Time " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
        }
    }

    #endregion
}
