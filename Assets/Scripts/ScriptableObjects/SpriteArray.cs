using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newSpriteArray.asset", menuName = "SpriteArray/Sprite")]
public class SpriteArray : ScriptableObject
{
    [SerializeField] private Sprite[] _sprites;

    public Sprite[] GetSprites()
    {
        return _sprites;
    }
}
