using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Globalization;
using System;

public class ProfileManager : MonoBehaviour
{
    #region Variables

    //Maximum Profiles that can be saved to disk
    private const int MaxProfiles = 8;

    //Profile Displays for max profiles
    [SerializeField] private ProfileDisplay[] _profileDisplays;

    //Profile UI and loading data
    [SerializeField] private TMP_InputField _profileNameInputField;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Image _avatarImage;
    private int _currentProfileID;
    private int _currentAvatarID;
    private int _profileCount; //used to check current profiles
    
    //Profile Data
    private string _playerName;
    private int _avatarID;
    private Sprite _avatarSprite;
    private const string _savedProfile = "SavedProfile";
    private const string _noHighScore = "High Score: 0";
    private const string _noBestTime = "Best Time: None";

    //New Profile Button
    [SerializeField] private GameObject _newProfileButton;

    //Avatar Sprites for Profiles
    [SerializeField] private List<Sprite> _avatarSpritesList; //All Avatar Sprites in Game
    private Dictionary<int, Sprite> _avatarDictionary; //Use Dictionary to get sprite from ID

    //Game stats for Profiles
    [SerializeField] private TMP_Text _mathBattleHighScoreText; //Math Battle High Score between all Profiles
    [SerializeField] private TMP_Text _mathBattleBestTimeText;
    [SerializeField] private TMP_Text _matchHighScoreText;
    [SerializeField] private TMP_Text _matchBestTimeText;
    [SerializeField] private TMP_Text _dragonDropBestTimeText;
    [SerializeField] private TMP_Text _rankText;

    [SerializeField] private GameObject _profilePanel;

    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private PostProcessManager _postProcessManager;

    #endregion

    #region Initialization

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        //Initialize avatar dictionary from list
        _avatarDictionary = new Dictionary<int, Sprite>();

        if (_avatarSpritesList != null)
        {
            //Assign Sprites to Dictionary from Sprite List
            for (int i = 0; i < _avatarSpritesList.Count; i++)
            {
                _avatarDictionary[i] = _avatarSpritesList[i];
            }
        }
        else
            Debug.LogWarning("You Probably need to assign some Avatar Sprites in the Inspector.");

        //Load saved from PlayerPrefs and Initialize UI
        LoadAllProfiles();
    }

    //Load all profiles from PlayerPrefs
    private void LoadAllProfiles()
    {
        //Default to Zero as this will increment to check for existing profiles
        _profileCount = 0;

        //Check Player Prefs for existing profile using appended name and ID
        for (int i = 0; i < MaxProfiles; i++)
        {
            string nameKey = $"Profile_{i}_Name";
            string avatarKey = $"Profile_{i}_AvatarID";

            //check if the name and avatar keys exist for saved profile data
            if (PlayerPrefs.HasKey(nameKey))
            {
                _profileCount++;

                //store data for existing Profile Name and Avatar. Add in High Score and Best times for games here. 
                _playerName = PlayerPrefs.GetString(nameKey);

                //check for saved avatar or assign default
                if (PlayerPrefs.HasKey(avatarKey))
                {
                    _avatarID = PlayerPrefs.GetInt(avatarKey);

                    //Check if avatarID exists in dictionary or set to default if not
                    _avatarSprite = _avatarDictionary.ContainsKey(_avatarID) ? _avatarDictionary[_avatarID] : null;
                }

                if (_profileDisplays != null)
                {
                    //Activate profile displays and set data per saved profile
                    _profileDisplays[i].gameObject.SetActive(true);
                    _profileDisplays[i].SetProfile(_playerName, _avatarSprite, _avatarID);
                }
                else
                    Debug.LogWarning("You Probably need to assign the Profile Displays in the Inspector.");
            }
            else
            {
                //No saved profile, deactivate display for this save ID
                _profileDisplays[i].gameObject.SetActive(false);
            }
        }

        //Deactivate New Profile Button if the Maximum amount of profiles has been reached 
        if (_profileCount >= MaxProfiles)
        {
            _newProfileButton.gameObject.SetActive(false);
        }

        //Check Player Prefs for most recently used profile
        if (_profileCount > 0 && PlayerPrefs.HasKey(_savedProfile))
        {
            _currentProfileID = PlayerPrefs.GetInt(_savedProfile);
            
            HighlightActiveProfile();
        }
        else
        {
            //assign first available profile as active
            //AssignActiveProfile();
            Debug.Log("Commented out active profile here if needed.");
        }

        _profilePanel.SetActive(false);
    }

    #endregion

    #region Save

    public void SaveData() //called from Back Button on Edit Profile Menu
    {
        //assign default profile name if the input field was left blank
        if (_profileNameInputField.text == "") 
        {
            _profileNameInputField.text = $"New Player {_currentProfileID}";
        }

        SaveProfile(_currentProfileID, _profileNameInputField.text, _currentAvatarID);
    }

    //Save a Profile by index, name and avatarID
    private void SaveProfile(int profileIndex, string playerName, int avatarID)
    {
        //check if profile index is within the given range of profiles
        if (profileIndex < 0 || profileIndex >= MaxProfiles)
        {
            Debug.LogWarning($"The Profile Index of {profileIndex} is out of range for saving.");
            return;
        }

        PlayerPrefs.SetString($"Profile_{profileIndex}_Name", playerName);
        PlayerPrefs.SetInt($"Profile_{profileIndex}_AvatarID", avatarID);
        PlayerPrefs.SetInt(_savedProfile, profileIndex);
        PlayerPrefs.Save();

        //Update UI
        if (_profileDisplays != null)
        {
            if (_profileDisplays[profileIndex] != null)
            {
                _profileDisplays[profileIndex].gameObject.SetActive(true);
                _profileDisplays[profileIndex].SetProfile(playerName, _avatarDictionary[avatarID], avatarID);
            }
        }

        CheckProfiles();

        HighlightActiveProfile();
    }

    #endregion

    #region Profile Display Visibility

    private void CheckProfiles() //handle Profile Display visibility if a saved profile is found or not. 
    {
        _profileCount = 0;

        for (int i = 0; i < MaxProfiles; i++)
        {
            string nameKey = $"Profile_{i}_Name";

            if (PlayerPrefs.HasKey(nameKey))
            {
                _profileCount++;

                if (_profileDisplays[i] != null)
                    _profileDisplays[i].gameObject.SetActive(true);
            }
            else
            {
                if (_profileDisplays[i] != null)
                    _profileDisplays[i].gameObject.SetActive(false);
            }
        }

        SetNewProfileButton();
    }

    private void SetNewProfileButton() //Enable or Disable the New Profile Button based on Max Profiles
    {
        if (_newProfileButton != null)
        {
            _newProfileButton.SetActive(_profileCount < MaxProfiles);
        }
    }

    #endregion

    #region Delete Profile

    public void RemoveProfile() //called from UI button after checking with user they are certain to delete
    {
        DeleteProfile(_currentProfileID);
    }

    //Delete a profile by index
    private void DeleteProfile(int profileIndex)
    {
        //check if profile index is within the given range of profiles
        if (profileIndex < 0 || profileIndex >= MaxProfiles)
        {
            Debug.LogWarning($"The Profile Index of {profileIndex} is out of range for deletion.");
            return;
        }

        PlayerPrefs.DeleteKey($"Profile_{profileIndex}_Name");
        PlayerPrefs.DeleteKey($"Profile_{profileIndex}_AvatarID");

        //delete rank
        PlayerPrefs.DeleteKey($"Profile_{ _currentProfileID}_Rank");

        //delete profile match high score
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_HighScoreMatch");

        //delete profile match fastest time
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_FastestTimeMatch");

        //delete profile math battle high score
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_HighScoreMathBattle");

        //delete profile math battle best time
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_BestTimeMathBattle");

        //delete profile dragon drop fastest time
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_FastestTimeDragonDrop");

        //delete game complere keys
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_MatchGameComplete");
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_MathGameComplete");
        PlayerPrefs.DeleteKey($"Profile_{_currentProfileID}_PuzzleGameComplete");

        PlayerPrefs.Save();

        if (_profileDisplays != null)
        {
            if (_profileDisplays[profileIndex] != null)
            {
                // Deactivate profile display
                _profileDisplays[profileIndex].gameObject.SetActive(false);
            }
        }

        CheckProfiles();
        
        AssignActiveProfile();
    }

    #endregion

    #region Active Profile

    private void AssignActiveProfile()
    {
        //assign first found profile id as active
        for (int i = 0; i < MaxProfiles; i++)
        {
            string nameKey = $"Profile_{i}_Name";

            if (PlayerPrefs.HasKey(nameKey))
            {
                _currentProfileID = i;
                PlayerPrefs.SetInt(_savedProfile, _currentProfileID);
                HighlightActiveProfile();
                return;
            }
        }

        //No Profiles Found
        _currentProfileID = 0;
        PlayerPrefs.SetInt(_savedProfile, _currentProfileID);
    }

    public void HighlightActiveProfile()
    {
        for (int i = 0; i < _profileDisplays.Length; i++)
        {
            if (_profileDisplays[i] == null) continue;

            //Let the active profile display know to highlight color
            bool isSelected = (i == _currentProfileID && PlayerPrefs.HasKey($"Profile_{i}_Name"));
            _profileDisplays[i].SetSelected(isSelected);
        }
    }

    #endregion

    #region Load and Edit Profile

    public void LoadProfile(int profileID) //called from Profile Button in Profile Menu
    {
        _currentProfileID = profileID;

        PlayerPrefs.SetInt(_savedProfile, profileID);

        HighlightActiveProfile();
    }

    public void EditProfile(int profileID) //called from Edit Button on Profile Display
    {
        _currentProfileID = profileID;

        string nameKey = $"Profile_{profileID}_Name";
        string avatarKey = $"Profile_{profileID}_AvatarID";

        if (PlayerPrefs.HasKey(nameKey))
        {
            _profileNameInputField.text = PlayerPrefs.GetString(nameKey);
            _nameText.text = _profileNameInputField.text;

            if (PlayerPrefs.HasKey(avatarKey))
            {
                _avatarID = PlayerPrefs.GetInt(avatarKey);

                //Check if avatarID exists in dictionary, else fallback
                _avatarSprite = _avatarDictionary.ContainsKey(_avatarID) ? _avatarDictionary[_avatarID] : null;

                _avatarImage.sprite = _avatarSprite;
                _currentAvatarID = _avatarID;
            }

            //check player prefs for profile math battle high score key
            string mathBattleHighScoreKey = $"Profile_{_currentProfileID}_HighScoreMathBattle";

            if (PlayerPrefs.HasKey(mathBattleHighScoreKey))
            {
                int mathsHighScore = PlayerPrefs.GetInt(mathBattleHighScoreKey);

                _mathBattleHighScoreText.text = "High Score: " + mathsHighScore.ToString("N0", CultureInfo.InvariantCulture);
            }
            else
                _mathBattleHighScoreText.text = _noHighScore;

            //check player prefs for Math Battle Best Time key
            string profileBestTimeKey = $"Profile_{_currentProfileID}_BestTimeMathBattle";

            if (PlayerPrefs.HasKey(profileBestTimeKey))
            {
                //profile best time
                float bestTime = PlayerPrefs.GetFloat(profileBestTimeKey);

                var time = TimeSpan.FromSeconds(bestTime);
                _mathBattleBestTimeText.text = "Best Time " + " " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            else
                _mathBattleBestTimeText.text = _noBestTime;

            //check player prefs for Match High Score
            string matchHighScoreKey = $"Profile_{_currentProfileID}_HighScoreMatch";

            if (PlayerPrefs.HasKey(matchHighScoreKey))
            {
                int matchHighScore = PlayerPrefs.GetInt(matchHighScoreKey);

                _matchHighScoreText.text = "High Score: " + matchHighScore.ToString("N0", CultureInfo.InvariantCulture);
            }
            else
                _matchHighScoreText.text = _noHighScore;

            //check player prefs for Match Best Time
            string matchBestTime = $"Profile_{_currentProfileID}_FastestTimeMatch";

            if (PlayerPrefs.HasKey(matchBestTime))
            {
                float bestTime = PlayerPrefs.GetFloat(matchBestTime);

                var time = TimeSpan.FromSeconds(bestTime);

                _matchBestTimeText.text = "Best Time: " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            else
                _matchBestTimeText.text = _noBestTime;

            //check player prefs for dragon drop best time
            string dragonDropBestTime = $"Profile_{_currentProfileID}_FastestTimeDragonDrop";

            if (PlayerPrefs.HasKey(dragonDropBestTime))
            {
                float bestTime = PlayerPrefs.GetFloat(dragonDropBestTime);

                var time = TimeSpan.FromSeconds(bestTime);

                _dragonDropBestTimeText.text = "Best Time: " + string.Format("{0:00}:{1:00}", time.Minutes, time.Seconds);
            }
            else
                _dragonDropBestTimeText.text = _noBestTime;
 
            //assign rank ui
            string profileRankKey = $"Profile_{ _currentProfileID}_Rank";

            if (PlayerPrefs.HasKey(profileRankKey))
            {
                int rank = PlayerPrefs.GetInt(profileRankKey);

                switch (rank)
                {
                    case 0:
                        _rankText.text = "Rank: Novice";
                        break;
                    case 1:
                        _rankText.text = "Rank: Apprentice";
                        break;
                    case 2:
                        _rankText.text = "Rank: Wizard";
                        break;
                    case 3:
                        _rankText.text = "Rank: Grand Master";
                        break;
                    default:
                        Debug.LogWarning("There is no case for this profile rank!");
                        break;
                }
            }
        }
        else
            Debug.LogWarning("There is no name key saved for this profile!!!");
    }

    #endregion

    #region New Profile

    public void NewProfile() //called from New Profile Button
    {
        _nameText.text = "New Player";

        _profileNameInputField.text = "";

        _avatarImage.sprite = _avatarDictionary[0];
        _currentAvatarID = 0;

        _rankText.text = "Rank: Novice";

        _matchHighScoreText.text = _noHighScore;
        _matchBestTimeText.text = _noBestTime;
        _mathBattleHighScoreText.text = _noHighScore;
        _mathBattleBestTimeText.text = _noBestTime;
        _dragonDropBestTimeText.text = _noBestTime;

        //check for first available profile when creating a new one
        for (int i = 0; i < MaxProfiles; i++)
        {
            string nameKey = $"Profile_{i}_Name";

            //check current name keys to find one that doesn't already exist.
            if (!PlayerPrefs.HasKey(nameKey))
            {
                _currentProfileID = i;

                //exit the loop once an available profile is found. 
                break;
            }
        }

        CheckProfiles();

        HighlightActiveProfile();
    }

    #endregion

    #region Set Profile Name and Avatar

    public void SetPlayerName() //called from Input Field on Edit Profile Panel
    {
        if (_profileNameInputField.text == "")
        {
            _profileNameInputField.text = "New Player";
        }

        _nameText.text = _profileNameInputField.text;
    }

    public void SetAvatar(int avatarID) //called from Set Avatar Button on Avatar Image on Avatar Select Panel
    {
        _currentAvatarID = avatarID;

        if (_avatarDictionary.ContainsKey(avatarID))
        {
            _avatarImage.sprite = _avatarDictionary[avatarID];
        }
        else
            Debug.LogWarning("No Avatar ID found in the Dictionary.");
    }

    #endregion

    #region Clear Player Prefs

    public void ClearAll() //called from warning button after Clear All button is pressed
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        if (_profileDisplays != null)
        {
            foreach (ProfileDisplay display in _profileDisplays)
            {
                display.gameObject.SetActive(false);
            }
        }

        _newProfileButton.SetActive(true);

        _audioManager.ResetAudioLevels();
        _postProcessManager.ResetPostProcessing();
    }

    #endregion
}
