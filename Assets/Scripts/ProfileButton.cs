using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using TMPro;
using UnityEngine.UI;

public class ProfileButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Image _avatarImage;
    [SerializeField] private int _id;

    public static event Action<int, string, Image> onProfileLoad;

    public void OnPointerClick(PointerEventData eventData)
    {
        //event for profile manager to set profile data
        onProfileLoad?.Invoke(_id, _nameText.text, _avatarImage);
    }

    public void Init(int id, string name, Sprite sprite)
    {
        _id = id;
        _nameText.text = name;
        _avatarImage.sprite = sprite;
    }

    public void Init2(string name, Sprite sprite)
    {
        print("Changing Name Text on Profile Button");
        //_id = id;
        _nameText.text = name;
        _avatarImage.sprite = sprite;
        //_avatarImage.sprite = sprite;
    }
}
