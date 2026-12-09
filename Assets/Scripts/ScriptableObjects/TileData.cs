using UnityEngine;

[CreateAssetMenu(fileName = "newTileData.asset", menuName = "MatchData/Tile")]
public class TileData : ScriptableObject
{
    [SerializeField] private int _id;
    [SerializeField] private string _tileName;
    [SerializeField] private Sprite _tileImage;
    [SerializeField] private GameObject _ingredientObj;

    public (int id, string name, Sprite sprite, GameObject ingredientPrefab) GetTileData() => (_id, _tileName, _tileImage, _ingredientObj);
}
