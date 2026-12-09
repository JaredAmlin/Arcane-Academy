using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newWave.asset", menuName = "SpawnWave/Wave")]
public class SpawnWave : ScriptableObject
{
    public List<GameObject> spawnSequence;
}
