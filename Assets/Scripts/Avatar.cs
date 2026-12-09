using UnityEngine;
using TMPro;

public class Avatar : MonoBehaviour
{
    [SerializeField] private string _name;
    [SerializeField] private int _ID;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private TMP_Text _text;

    private void Start()
    {
        _text.text = _name;
    }

    public string GetAvatarName()
    {
        return _name;
    }

    public int GetAvatarID()
    {
        return _ID;
    }

    public Sprite GetAvatarSprite()
    {
        return _sprite;
    }
}
