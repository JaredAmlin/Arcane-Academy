using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProfileDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Image _avatarImage;
    [SerializeField] private Image _backgroundImage;
    [SerializeField] private int _id;
    [SerializeField] private Color _defaultColor;

    private int _currentAvatarID;

    public void SetProfile(string playerName, Sprite avatarSprite, int avatarID)
    {
        _nameText.text = playerName;
        _avatarImage.sprite = avatarSprite;
        _currentAvatarID = avatarID;
    }

    public void SetSelected(bool isSelected)
    {
        if (_backgroundImage == null)
            _backgroundImage = GetComponent<Image>();

        if (_backgroundImage != null)
        {
            _backgroundImage.color = isSelected ? Color.yellow : _defaultColor;
        }
    }

    //Expose currentAvatarID
    public int GetAvatarID() => _currentAvatarID;
}
