using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Globalization;
using UnityEngine.UI;
using TMPro;
using System;

public class MathManager : MonoBehaviour
{
    #region Variables

    private int _profileHighScore;
    private int _score;
    private float _profileBestTime;
    [SerializeField] private int _basePoints, _points; //inspector is using base points
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private GameObject _scoreBG;
    [SerializeField] private TMP_Text _problemText;
    [SerializeField] private int _numberA, _numberB, _answer;
    [SerializeField] private MathsInputField _mathsInputField;
    [SerializeField] private GameObject _answerPanel;
    [SerializeField] private TMP_Text _resultsText;
    [SerializeField] private GameObject _startNextRoundButton;
    [SerializeField] private GameObject _gameCompletePanel;
    [SerializeField] private Slider _timerSlider;
    [SerializeField] private GameObject _resultsPanel;
    [SerializeField] private GameObject _gameWinText, _gameOverText;
    private float _timerDuration = 10f;
    private float _timeRemaining;
    private float _timerProgress;
    private RectTransform _resultsPanelRect;
    private bool _isOutOfTime = false;

    private float _gameCompleteTime; //track time values

    [SerializeField] private RoundData[] _rounds;
    [SerializeField] private RoundData[] _easy;
    [SerializeField] private RoundData[] _normal;
    [SerializeField] private RoundData[] _hard;
    [SerializeField] private RoundData[] _expert;

    [SerializeField] private string[] _operators = { "+", "-", "x" };

    [SerializeField] private List<Player> _players = new List<Player>();
    [SerializeField] private List<Enemy> _enemies = new List<Enemy>();
    [SerializeField] private List<Player> _activePlayers = new List<Player>();

    [SerializeField] private List<SpawnWave> _waves = new List<SpawnWave>();
    [SerializeField] private Vector3[] _enemyPositions;
    private int _currentWave;
    private int _enemyCount;
    private float _animationWaitTime = 2f;

    private int _timeBonus;

    [SerializeField] private Quaternion[] _rotations;

    private int _currentProfileID;

    private int _rank;
    [SerializeField] private TMP_Text _rankText;
    [SerializeField] private TMP_Text _profileHighScoreText;
    [SerializeField] private TMP_Text _profileBestTimeText;

    private string _playerName;
    private const string _playerAttack = "PlayerAttackRoutine";
    private const string _enemyAttack = "EnemyAttackRoutine";
    private const string _timerRoutine = "TimerRoutine";
    private const string _savedProfile = "SavedProfile";

    private bool _isEnemyAttacking = false;

    private WaitForSeconds _attackWait, _delay;

    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _correctClip, _incorrectClip;

    [SerializeField] private ShaderVariantCollection _mathMageShaders;

    public static Func<int> OnGetEnemyDamage;

    public static event Action<int, int> OnEnemyDamage;
    public static event Action<int, int> OnPlayerDamage;
    public static event Action OnRoundClear;
    public static event Action OnGameWin;
    public static event Action OnRoundStart;
    public static event Action OnGenerateProblem;

    #endregion

    #region Init

    // Start is called before the first frame update
    void Start()
    {
        if (_mathMageShaders != null)
            _mathMageShaders.WarmUp();

        _startNextRoundButton.gameObject.SetActive(false);
        _gameOverText.SetActive(false);
        _gameWinText.SetActive(false);
        _gameCompletePanel.SetActive(false);

        _resultsPanelRect = _resultsPanel.GetComponent<RectTransform>();

        _attackWait = new WaitForSeconds(2f);
        _delay = new WaitForSeconds(1f);

        _rounds = _easy;

        if (PlayerPrefs.HasKey(_savedProfile)) //check for active profile
        {
            _currentProfileID = PlayerPrefs.GetInt(_savedProfile);

            string nameKey = $"Profile_{_currentProfileID}_Name";

            _playerName = PlayerPrefs.GetString(nameKey);

            _nameText.text = _playerName;

            string profileHighScoreKey = $"Profile_{_currentProfileID}_HighScoreMathBattle";
            string profileBestTimeKey = $"Profile_{_currentProfileID}_BestTimeMathBattle";

            if (PlayerPrefs.HasKey(profileHighScoreKey))
            {
                //profile high score
                _profileHighScore = PlayerPrefs.GetInt(profileHighScoreKey);
                _profileHighScoreText.text = _profileHighScore.ToString("N0", CultureInfo.InvariantCulture);
            }
            else
            {
                _profileHighScoreText.text = "No High Score Data.";
            }

            if (PlayerPrefs.HasKey(profileBestTimeKey))
            {
                //profile best time
                _profileBestTime = PlayerPrefs.GetInt(profileHighScoreKey);

                var time = TimeSpan.FromSeconds(_profileBestTime);
                _profileBestTimeText.text = string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            else
            {
                _profileBestTime = 9999;
                var time = TimeSpan.FromSeconds(_profileBestTime);
                _profileBestTimeText.text = string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
        }
        else
        {
            _nameText.text = "New Player";
            _profileBestTimeText.text = "No Best Time Data";
            _profileHighScoreText.text = "No High Score Data.";
        }

        Player.OnGameOver += Player_OnGameOver;
        Player.OnPlayerDeath += Player_OnPlayerDeath;
        Enemy.OnEnemyDeath += Enemy_OnEnemyDeath;
    }

    private void OnDisable()
    {
        Player.OnGameOver -= Player_OnGameOver;
        Enemy.OnEnemyDeath -= Enemy_OnEnemyDeath;
    }

    #endregion

    #region High Score, Best Time

    private void HighScore()
    {
        if (_score > _profileHighScore)
        {
            _profileHighScore = _score;
            
            if (PlayerPrefs.HasKey(_savedProfile))
            {
                string profileHighScoreKey = $"Profile_{_currentProfileID}_HighScoreMathBattle";

                PlayerPrefs.SetInt(profileHighScoreKey, _profileHighScore);

                _profileHighScoreText.text = _playerName + " " + _profileHighScore.ToString("N0", CultureInfo.InvariantCulture);

                PlayerPrefs.Save();
            }
            else
                _profileHighScoreText.text = _score.ToString("N0", CultureInfo.InvariantCulture);
        }
    }

    private void FastestGameTime()
    {
        if (_gameCompleteTime < _profileBestTime)
        {
            _profileBestTime = _gameCompleteTime;

            string profileBestTimeKey = $"Profile_{_currentProfileID}_BestTimeMathBattle";

            PlayerPrefs.SetFloat(profileBestTimeKey, _profileBestTime);

            var time = TimeSpan.FromSeconds(_profileBestTime);
            _profileBestTimeText.text = string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);

            PlayerPrefs.Save();
        }
    }

    #endregion

    #region Enemy Death, CompanionDeath, Round Check

    private void Player_OnPlayerDeath(Player player)
    {
        if(_activePlayers.Contains(player))
            _activePlayers.Remove(player);
    }

    private void Enemy_OnEnemyDeath(Enemy enemy, int points)
    {
        _enemyCount--;

        _enemies.Remove(enemy);

        if (_currentWave >= 5) //check if the final round of the game is complete
        {
            StopCoroutine(_playerAttack);
            OnGameWin?.Invoke();

            Invoke("GameComplete", 3f);

            _score += _points * _currentWave;
            _scoreText.text = "Score: " + _score.ToString("N0", CultureInfo.InvariantCulture);

            HighScore();

            if (PlayerPrefs.HasKey(_savedProfile))
            {
                string nameKey = $"Profile_{_currentProfileID}_MathBattleLevelsComplete";

                PlayerPrefs.SetInt(nameKey, _currentWave);
                PlayerPrefs.Save();
            }

            _audioManager.SwapBGMusic(3f);

            return; //do not continue if game is complete
        }


        if (_enemyCount <= 0) //game is not complete. check if the round is clear
        {
            StopCoroutine(_playerAttack);

            _enemies.Clear();

            OnRoundClear?.Invoke();

            _enemyCount = 0;

            _startNextRoundButton.gameObject.SetActive(true);

            _score += _points * _currentWave;
            _scoreText.text = "Score: " + _score.ToString("N0", CultureInfo.InvariantCulture);

            HighScore();

            if (PlayerPrefs.HasKey(_savedProfile))
            {
                string nameKey = $"Profile_{_currentProfileID}_MathBattleLevelsComplete";

                PlayerPrefs.SetInt(nameKey, _currentWave);
                PlayerPrefs.Save();
            }

            _audioManager.SwapBGMusic(3f);
        }
    }

    #endregion

    #region Start Round, Spawn Enemies, Generate Problem

    private void StartRound()
    {
        _scoreBG.SetActive(true);

        _activePlayers.Clear();

        _activePlayers.Add(_players[0]);

        if (_currentWave == 2) //activate the Cactus companion
        {
            _activePlayers.Add(_players[1]);
            _players[1].gameObject.SetActive(true);
        }

        if (_currentWave > 2) //activate the Mushroom companion
        {
            _activePlayers.Add(_players[1]);
            _activePlayers.Add(_players[2]);
            _players[2].gameObject.SetActive(true);
        }

        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        List<GameObject> spawnSequence = _waves[_currentWave].spawnSequence; //get enemies to spawn for this round

        int pos = 0;

        foreach(GameObject enemy in spawnSequence) //spawn enemies into the correct position
        {
            GameObject enemyInstance = Instantiate(enemy, _enemyPositions[pos], _rotations[pos]);
            _enemyCount++;
            pos++;

            Enemy enemyTemp = enemyInstance.GetComponent<Enemy>();

            if (enemyTemp != null)
                _enemies.Add(enemyTemp);
        }

        _currentWave++;
    }

    private void GenerateProblem()
    {
        _answerPanel.SetActive(true);
        _resultsPanel.gameObject.SetActive(false);

        _isOutOfTime = false;
       
        _mathsInputField.EnableInputField();

        _timeRemaining = _timerDuration;
        _timerSlider.value = _timerSlider.maxValue; //round timer
        StartCoroutine(_timerRoutine);

        string currentOp = _operators[UnityEngine.Random.Range(0, _operators.Length)]; // Get a random operator symbol
        
        OperatorSettings opSettings = _rounds[_currentWave - 1].GetSettingsFor(currentOp); // Get settings for current round and operator

        _numberA = UnityEngine.Random.Range(opSettings.minValue, opSettings.maxValue + 1); // Generate numbers based on operator setings
        _numberB = UnityEngine.Random.Range(opSettings.minValue, opSettings.maxValue + 1);

        if (currentOp == "-" && _numberA < _numberB) // Tuple Swap if subtraction so result is never negative
        {
            (_numberA, _numberB) = (_numberB, _numberA);
        }

        _answer = Calculate(_numberA, _numberB, currentOp); // calculate answer

        _problemText.text = $"{_numberA} {currentOp} {_numberB} =";

        OnGenerateProblem?.Invoke();
    }

    #endregion

    #region Solve and Calculate

    private int Calculate(int a, int b, string op)
    {
        return op switch //change calculation based on operator
        {
            "+" => a + b,
            "-" => a - b,
            "x" => a * b,
            _ => 0
        };
    }

    public void Solve(string userAnswer) // called from Input Field
    {
        _isOutOfTime = false;

        StopCoroutine(_timerRoutine); //Stop the timer when an answer is entered

        if (_answerPanel.activeInHierarchy == false) //kick out if the Input Field is inactive
            return;

        if (userAnswer == "") // don't let the user enter an empty answer. Default to zero. 
        {
            userAnswer = 0.ToString();
        }

        if (int.TryParse(userAnswer, out int playerAnswer)) //Try Parse to get the input
        {
            if (playerAnswer == _answer)
            {
                CorrectAnswer();
            }
            else
            {
                IncorrectAnswer(); //the player did not run out of time, just answered incorrectly
            }
        }
        else
        {
            Debug.LogWarning("Invalid input! Please enter a number.");
            ParseFailedAnswer(); //this should already be limited to numbers only in the Input Field.
        }
    }

    #endregion

    #region Correct, Incorrect

    private void CorrectAnswer()
    {
        _audioManager.PlayButtonFX(_correctClip);

        _gameCompleteTime += _timerDuration - _timeRemaining;

        _resultsPanelRect.sizeDelta = new Vector2(_resultsPanelRect.sizeDelta.x, 200f);
        _resultsPanel.gameObject.SetActive(true);
        _resultsText.text = "Correct!";

        _score += CalculatePoints();

        _scoreText.text = "Score: " + _score.ToString("N0", CultureInfo.InvariantCulture);

        HighScore();

        StartCoroutine(_playerAttack);
    }

    private void IncorrectAnswer()
    {
        _audioManager.PlayButtonFX(_incorrectClip);

        StopCoroutine(_timerRoutine);

        _gameCompleteTime += _timerDuration - _timeRemaining;

        _resultsPanelRect.sizeDelta = new Vector2(_resultsPanelRect.sizeDelta.x, 500f);
        _resultsPanel.gameObject.SetActive(true);

        if (_isOutOfTime)
        {
            _resultsText.text = "Out of Time. The Answer is " + _answer;
        }
        else
            _resultsText.text = "Incorrect. The Answer is " + _answer;

        if (_isEnemyAttacking == false)
            StartCoroutine(_enemyAttack);
    }

    #endregion

    #region Points, Game Over, Game Complete, Restart Game, Parse Fail

    private int CalculatePoints()
    {
        int multiplier = (int)_timerSlider.value + 1; // add one so you can get the max of 10 if answered in first second. 

        if (multiplier < 1) // make sure multiplier never goes below 1
        {
            multiplier = 1;
        }

        _points = _basePoints * multiplier;

        return _points;
    }

    private void Player_OnGameOver()
    {
        //game over behavior
        StopCoroutine(_playerAttack);
        StopCoroutine(_enemyAttack);

        Invoke("GameOver", 2f);
    }

    private void GameComplete()
    {
        if (PlayerPrefs.HasKey(_savedProfile))
        {
            FastestGameTime();

            //assign rank ui
            string profileRankKey = $"Profile_{ _currentProfileID}_Rank";
            string profileGameCompleteKey = $"Profile_{_currentProfileID}_MathGameComplete";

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
                    _rankText.text = _playerName + "\n" + "Rank: Novice";
                    break;
                case 1:
                    _rankText.text = _playerName + "\n" + "Rank: Apprentice";
                    break;
                case 2:
                    _rankText.text = _playerName + "\n" + "Rank: Wizard";
                    break;
                case 3:
                    _rankText.text = _playerName + "\n" + "Rank: Grand Master";
                    break;
                default:
                    Debug.LogWarning("There is no case for this profile rank!");
                    break;
            }
        }
        else
        {
            _rankText.text = "Rank: Novice";

            var time = TimeSpan.FromSeconds(_gameCompleteTime);
            _profileBestTimeText.text = string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
        } 

        _gameCompletePanel.SetActive(true);

        _gameWinText.SetActive(true);
    }

    private void GameOver()
    {
        _gameCompletePanel.SetActive(true);

        _gameOverText.SetActive(true);

        _audioManager.SwapBGMusic(3f);
    }

    private void ParseFailedAnswer()
    {
        //display UI telling the player they need to enter a number.
        _resultsPanelRect.sizeDelta = new Vector2(_resultsPanelRect.sizeDelta.x, 500f);
        _resultsPanel.gameObject.SetActive(true);
        _resultsText.text = "You need to enter a number.";
    }

    #endregion

    #region Public Button Methods

    public void StartNextRound() //called from UI button
    {
        StartRound();

        GenerateProblem();

        OnRoundStart?.Invoke();
    }

    public void Replay()
    {
        //reset
        _gameCompletePanel.SetActive(false);
        _players[1].gameObject.SetActive(false);
        _players[2].gameObject.SetActive(false);
        _score = 0;
        _scoreText.text = "Score: 0";
        _currentWave = 0;
        _enemyCount = 0;
        _gameCompleteTime = 0f;
        _isEnemyAttacking = false;
        _gameOverText.SetActive(false);
        _gameWinText.SetActive(false);
        _enemies.Clear();
        _activePlayers.Clear();

        StartNextRound();
    }

    public void Difficulty(int difficulty)
    {
        switch(difficulty)
        {
            case 0:
                //easy
                _rounds = _easy;
                break;
            case 1:
                //normal
                _rounds = _normal;
                break;
            case 2:
                //hard
                _rounds = _hard;
                break;
            case 3:
                //expert
                _rounds = _expert;
                break;
            default:
                Debug.LogWarning("There is no difficulty for this case.");
                break;
        }
    }

    #endregion

    #region Coroutines

    private IEnumerator PlayerAttackRoutine() //called with const string value.
    {
        yield return _attackWait;

        _answerPanel.SetActive(false);
        _resultsPanel.gameObject.SetActive(false);

        foreach (Player player in _activePlayers)
        {
            if (player.gameObject.activeInHierarchy)
            {
                var (damage, id) = player.DamageAmount();

                _timeBonus = (int)_timeRemaining +1;

                damage = damage * _timeBonus * UnityEngine.Random.Range(3, 6) + UnityEngine.Random.Range(1, 100);

                yield return _delay;

                OnEnemyDamage?.Invoke(damage, id);

                yield return _delay;
            }
            
        }

        GenerateProblem();
    }

    private IEnumerator EnemyAttackRoutine() //called with const string value
    {
        _isEnemyAttacking = true;

        if (_currentWave >= 5)
        {
            _animationWaitTime = 2f;
        }
        else
            _animationWaitTime = 1f;

        yield return _attackWait;

        _answerPanel.SetActive(false);
        _resultsPanel.gameObject.SetActive(false);

        foreach (Enemy enemy in _enemies)
        {
            var (damage, id) = enemy.GetDamage();

            damage = damage + UnityEngine.Random.Range(1, 100);

            yield return new WaitForSeconds(_animationWaitTime);

            OnPlayerDamage?.Invoke(damage, id);

            yield return _delay;
        }

        _isEnemyAttacking = false;

        GenerateProblem();
    }

    private IEnumerator TimerRoutine() //called with const string value
    {
        while(_timeRemaining > 0f)
        {
            _timeRemaining -= Time.deltaTime;
            _timerProgress = _timeRemaining / _timerDuration;
            _timerSlider.value = Mathf.Lerp(0f, _timerSlider.maxValue, _timerProgress);
            
            yield return null;
        }

        _isOutOfTime = true;

        _mathsInputField.DisableInputField();

        IncorrectAnswer();
    }

    #endregion
}
