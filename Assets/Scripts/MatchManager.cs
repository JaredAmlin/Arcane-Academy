using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System;
using TMPro;
using System.Globalization;

public class MatchManager : MonoBehaviour
{
    #region Variables

    [SerializeField] private List<TileData> _tileDataList; //list of each tile data scriptable object
    private List<TileData> _pairedList = new List<TileData>(); //duplicate list of tile data list for making matches
    private List<TileData> _shuffledList = new List<TileData>(); //list for shuffling all tiles before instantiating
    [SerializeField] private GameObject _tilePrefab; //tile prefab to spawn and assign tile data to
    [SerializeField] private GridLayoutGroup _layoutGroup; //spawn tiles to grid layout group and adjust columns for match count
    [SerializeField] private List<RoundConfig> _rounds; //tile count and grid constraint class at bottom of THIS class
    private int _matchesFound = 0; //count how many matches are found to end the round
    private bool _firstSelected = false; //bool for first or second tile selected
    private Tile _firstTile, _secondTile; //store Tile data to compare selected tiles for a match
    private int _a, _b; //use to compare two ID's from selected tiles
    [SerializeField] private int _round; //increment rounds as game progresses. Used for increased tile count
    private bool _isProcessing = false; //lock out button smashing while checking for a match

    private int _score;
    private int _timeMultiplier, _roundTimeMultiplier; //bonus points for finishing the round quickly
    private int _totalPairsInRound;
    private bool _isGameOver = false;

    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _roundTimeText;
    [SerializeField] private TMP_Text _gameTimeText;
    private float _startTime, _elapsedTime, _roundStartTime, _roundTime, _gameCompleteTime; //track time values
    private List<float> _roundCompleteTimes = new List<float>();

    [SerializeField] GameObject _nextRoundPanel;
    [SerializeField] GameObject _gameCompletePanel;

    public static event Action onRoundStart;
    public static event Action onLockTiles;
    public static event Action onUnlockTiles;

    private const string _savedProfile = "SavedProfile";

    private int _currentProfileID;
    private string _currentProfileName;

    private float _profileFastestTime;
    private int _profileHighScore;
    [SerializeField] private TMP_Text _profileHighScoreText, _profileFastestTimeText;

    [SerializeField] private Image[] _ingredientsImages;
    [SerializeField] private Sprite _ingredientSpriteDefault;
    private List<GameObject> _ingredientPrefabs = new List<GameObject>();
    [SerializeField] private Transform[] _spawnPositions;
    [SerializeField] private ParticleSystem _cauldronParticles, _magicDustParticles;
    [SerializeField] private GameObject _potionParticles;
    [SerializeField] private GameObject[] _potionPrefabs;
    [SerializeField] private Animator _caulronLightAnim;
    [SerializeField] private TMP_Text _potionsText;
    [SerializeField] private GameObject _gameVcam;

    [SerializeField] private Animator _wizardAnim;

    [SerializeField] private GameObject _exitButton;

    private WaitForSeconds _mismatchDelaySeconds = new WaitForSeconds(2f); //the tile delay for a mismatch is hard coded here.

    private int _rank;
    [SerializeField] private TMP_Text _rankText;

    [SerializeField] private ShaderVariantCollection _magicMatchShaders;

    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _matchClip;
    [SerializeField] private AudioClip _potionClip;
    [SerializeField] private AudioClip _magicClip;

    #endregion

    #region Init

    private void Start()
    {
        if (_magicMatchShaders != null)
            _magicMatchShaders.WarmUp();

        if (PlayerPrefs.HasKey(_savedProfile))
        {
            _currentProfileID = PlayerPrefs.GetInt(_savedProfile);

            string nameKey = $"Profile_{_currentProfileID}_Name";

            string playerName = PlayerPrefs.GetString(nameKey);

            _currentProfileName = playerName;

            string profileHighScoreKey = $"Profile_{_currentProfileID}_HighScoreMatch";
            string profileFastestTimeKey = $"Profile_{_currentProfileID}_FastestTimeMatch";

            if (PlayerPrefs.HasKey(profileHighScoreKey)) //Profile High Score
            {
                _profileHighScore = PlayerPrefs.GetInt(profileHighScoreKey);
                _profileHighScoreText.text = "High Score " + _profileHighScore.ToString("N0", CultureInfo.InvariantCulture);
            }
            else
                _profileHighScoreText.text = "High Score " + 0;

            if (PlayerPrefs.HasKey(profileFastestTimeKey))
            {
                _profileFastestTime = PlayerPrefs.GetFloat(profileFastestTimeKey);

                var time = TimeSpan.FromSeconds(_profileFastestTime);
                _profileFastestTimeText.text = "Best Time " + " " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            else
            {
                _profileFastestTime = 9999;
                var time = TimeSpan.FromSeconds(_profileFastestTime);
                _profileFastestTimeText.text = "Best Time " + " " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
        }

        Tile.onTileSelect += Tile_onTileSelect; //subscribe to tile clicks

        _gameCompletePanel.SetActive(false);
    }

    private void OnDisable()
    {
        Tile.onTileSelect -= Tile_onTileSelect;
    }

    #endregion

    #region Event Listener On Tile Select

    private void Tile_onTileSelect(int id, Tile selectedTile)
    {
        if (_isProcessing) return; //coroutine is checking for match. buttons all should be disabled...

        //check if first or second selected tile
        if (!_firstSelected)
        {
            //store first tile data
            _firstTile = selectedTile;
            _a = id;
            _firstSelected = true;
        }
        else
        {
            if (selectedTile == _firstTile) return; //kick out if selected tile is the same as the first

            _secondTile = selectedTile; //store second tile data and compare
            _b = id;

            CheckMatch();
        }
    }

    #endregion

    #region Check Match

    private void CheckMatch()
    {
        if (_a == _b) //check if both tiles match
        {
            _matchesFound++; //increment match count

            _firstTile.OnMatchCheck(true); //let both tiles know they have been matched
            _secondTile.OnMatchCheck(true);

            _audioManager.PlayButtonFX(_matchClip);

            _totalPairsInRound = _rounds[_round - 1].TileCount / 2; //calculate total pairs in round for points multiplication

            _elapsedTime = Time.time - _startTime; //calculate elapsed time for match
            _startTime = Time.time; //reset start time

            _timeMultiplier -= (int)_elapsedTime; //reduce time multiplier based on elapsed time

            if (_timeMultiplier < 1) //have 1 be the lowest multiplier so no point loss
                _timeMultiplier = 1;

            _score += (50 * _totalPairsInRound) * _timeMultiplier; //add multiplied points
            _scoreText.text = "Score: " + _score.ToString("N0", CultureInfo.InvariantCulture); //update score UI

            //update ingredietns UI to show image for the match
            _ingredientsImages[_matchesFound -1].sprite = _firstTile.GetSprite();

            //add 3D prefab to the ingredient list
            _ingredientPrefabs.Add(_firstTile.GetIngredientObj());
            

            HighScore();

            _timeMultiplier = 10; //reset time multiplier for next match

            ResetMatchValues(); 

            if (_matchesFound >= _totalPairsInRound) //check if all matches in the round are complete
            {
                _roundTime = Time.time - _roundStartTime; //calculate time for round
                _roundTimeMultiplier -= (int)_roundTime; //reduce multiplier for time spent

                if (_roundTimeMultiplier < 1)
                {
                    _roundTimeMultiplier = 1;
                }

                if (_round == 5) //check if final round Game Win!!!
                {
                    _isGameOver = true;
                }

                //ingredient routine
                StartCoroutine(IngredientRoutine());
            }
        }
        else //not a match
        {
            onLockTiles?.Invoke(); //tiles will disable their click for time so player can see the mismatched tiles. 

            StartCoroutine(MismatchRoutine());
        }
    }

    private void RoundComplete()
    {
        _exitButton.SetActive(false);
        _nextRoundPanel.SetActive(true);

        //add round time to the List of round times
        if (_roundCompleteTimes != null)
            _roundCompleteTimes.Add(_roundTime);

        //display time to complete round
        var time = TimeSpan.FromSeconds(_roundTime);
        _roundTimeText.text = "Round Complete " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

        _score += (100 * _totalPairsInRound) * _roundTimeMultiplier; //round score
        _scoreText.text = "Score: " + _score.ToString("N0", CultureInfo.InvariantCulture);

        HighScore();
    }

    private void GameComplete()
    {
        if (PlayerPrefs.HasKey(_savedProfile))
        {
            //assign rank ui
            string profileRankKey = $"Profile_{ _currentProfileID}_Rank";
            string profileGameCompleteKey = $"Profile_{_currentProfileID}_MatchGameComplete";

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
            _rankText.text = "Rank: Novice";

        _exitButton.SetActive(false);
        _gameCompletePanel.SetActive(true);

        if (_roundCompleteTimes != null)
            _roundCompleteTimes.Add(_roundTime);

        GameCompleteTime(); //calculate time to complete all rounds

        FastestGameTime(); //compare game time to fastest profile and overall times

        _gameTimeText.gameObject.SetActive(true); //display the current time to beat the game

        var time = TimeSpan.FromSeconds(_gameCompleteTime);
        _gameTimeText.text = "Game Complete " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

        _score += (500 * _totalPairsInRound) * _roundTimeMultiplier; //final score 
        _scoreText.text = "Score: " + _score.ToString("N0", CultureInfo.InvariantCulture);

        HighScore();
    }

    private void ResetMatchValues()
    {
        _firstSelected = false;
        _firstTile = null;
        _secondTile = null;
        _isProcessing = false;
    }

    #endregion

    #region Start New Round

    public void StartNewRound()
    {
        if (_round >= _rounds.Count) //check if the current round is valid
        {
            Debug.LogWarning("The rounds have exceeded the max count!!!");
            return;
        }

        foreach(Image image in _ingredientsImages) //reset ingredient sprites to default
        {
            if (image != null)
            {
                image.sprite = _ingredientSpriteDefault;
                image.gameObject.SetActive(false);
            }
        }

        foreach(GameObject potion in _potionPrefabs)
        {
            potion.SetActive(false);
        }

        RoundConfig config = _rounds[_round]; //set the round configration for tile count and grid layout

        _layoutGroup.constraintCount = config.GridConstraint; //set layout group to contsraint count config for round

        //Reset match data
        ResetMatchValues();

        _matchesFound = 0; //reset total matches for round

        _pairedList.Clear(); //clear paired list for new round

        int pairsNeeded = config.TileCount / 2; //use config to calculate pairs for round

        for (int i = 0; i < pairsNeeded; i++) //add all tile matches to the paired list
        {
            _pairedList.Add(_tileDataList[i]); //first copy
            _pairedList.Add(_tileDataList[i]); //second copy
        }

        _shuffledList = _pairedList.OrderBy(x => UnityEngine.Random.value).ToList(); //shuffle the paired list

        foreach (TileData data in _shuffledList) //instantiate and set the data on tiles for the round
        {
            Tile tile = Instantiate(_tilePrefab, _layoutGroup.transform).GetComponent<Tile>();

            tile.SetData(data);
        }

        //activate an ingredient UI for each pair in the round
        for(int i = 0; i < pairsNeeded; i++)
        {
            if (_ingredientsImages[i] != null)
                _ingredientsImages[i].gameObject.SetActive(true);
        }


        _round++;
        //update current round UI

        _startTime = Time.time; //reset the match start time
        _roundStartTime = Time.time; //reset the start time for the round
        _timeMultiplier = 10; //reset time multipliers
        _roundTimeMultiplier = 60;

        _exitButton.SetActive(true); //enable exit game button during match making

        //turn game cam back on
        _gameVcam.SetActive(true);
    }

    #endregion

    #region High Score

    private void HighScore()
    {
        if (_score > _profileHighScore)
        {
            _profileHighScore = _score;

            if (PlayerPrefs.HasKey(_savedProfile))
            {
                string profileHighScoreKey = $"Profile_{_currentProfileID}_HighScoreMatch";

                PlayerPrefs.SetInt(profileHighScoreKey, _profileHighScore);

                _profileHighScoreText.text = "High Score " + _profileHighScore.ToString("N0", CultureInfo.InvariantCulture);

                PlayerPrefs.Save();
            }
            else
                _profileHighScoreText.text = "High Score " + _score.ToString("N0", CultureInfo.InvariantCulture);
        }
    }

    #endregion

    #region GameComplete

    private void GameCompleteTime()
    {
        if (_roundCompleteTimes != null)
        {
            foreach(float time in _roundCompleteTimes)
            {
                _gameCompleteTime += time;
            }
        }
        else
        {
            Debug.LogWarning("The Round Complete Times List is NULL.");
        } 
    }

    private void FastestGameTime()
    {
        if (_gameCompleteTime < _profileFastestTime)
        {
            _profileFastestTime = _gameCompleteTime;

            if (PlayerPrefs.HasKey(_savedProfile))
            {
                string profileFastestTimeKey = $"Profile_{_currentProfileID}_FastestTimeMatch";

                PlayerPrefs.SetFloat(profileFastestTimeKey, _profileFastestTime);

                var time = TimeSpan.FromSeconds(_profileFastestTime);
                _profileFastestTimeText.text = "Best Time " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

                PlayerPrefs.Save();
            }
            else
            {
                var time = TimeSpan.FromSeconds(_gameCompleteTime);
                _profileFastestTimeText.text = "Best Time " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
                _gameTimeText.text = "Game Complete " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            
        }
    }

    public void PlayAgain() //reset game to beginning state. called from Play Again Button
    {
        ResetMatchValues();

        _round = 0;
        _gameCompleteTime = 0f;
        _score = 0;
        _scoreText.text = "Points: " + _score.ToString();
        _potionsText.text = "Potions: " + _round + "/" + _rounds.Count();

        _isGameOver = false;

        _gameCompletePanel.SetActive(false);

        StartNewRound();
    }

    #endregion

    #region Coroutines

    private IEnumerator MismatchRoutine()
    {
        _isProcessing = true; //lock out coroutine while checking match

        //Short delay so the player can see the second tile. I should only do this if there is NOT a match
        yield return _mismatchDelaySeconds;

        _firstTile.OnMatchCheck(false); //let both tiles know they have been matched
        _secondTile.OnMatchCheck(false);

        _firstSelected = false;
        _firstTile = null;
        _secondTile = null;
        _isProcessing = false;

        onUnlockTiles?.Invoke();
    }

    private IEnumerator IngredientRoutine()
    {
        //pause for a sec to let the player see all matched tiles in the ingredients panel
        yield return new WaitForSeconds(1f);

        for (int i = 0; i < _ingredientPrefabs.Count; i++)
        {
            _ingredientsImages[i].sprite = _ingredientSpriteDefault; //reset ingredient sprite to default when used. 

            Instantiate(_ingredientPrefabs[i], _spawnPositions[i].position, Quaternion.identity);

            yield return new WaitForSeconds(1.5f);
        }

        _ingredientPrefabs.Clear();

        yield return new WaitForSeconds(2f);

        //postion animation, delay, continue
        onRoundStart?.Invoke(); //destroy previous or existing tiles
        _gameVcam.SetActive(false);
        _wizardAnim.SetBool("isMagic", true);
        _cauldronParticles.Play();
        _caulronLightAnim.SetTrigger("PotionLight");
        _potionParticles.SetActive(true);
        _audioManager.PlayButtonFX(_magicClip);

        yield return new WaitForSeconds(3f);

        _audioManager.PlayButtonFX(_potionClip);
        _potionPrefabs[_round - 1].SetActive(true);
        _magicDustParticles.Play();
        _potionParticles.SetActive(false);
        _potionsText.text = "Potions: " + _round + "/" + _rounds.Count();
        _wizardAnim.SetBool("isMagic", false);

        yield return new WaitForSeconds(4f);

        if (_isGameOver)
        {
            GameComplete();
        }
        else
            RoundComplete();
    }
}

#endregion

[System.Serializable]
public class RoundConfig //increase tile count and Grid Layout Group as rounds increase
{
    public int TileCount; //total tiles for current round. 
    public int GridConstraint; //Row count for GridLayoutGroup
}
