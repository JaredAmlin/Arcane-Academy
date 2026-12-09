using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class OperatorSettings
{
    public string operatorSymbol; // "+", "-", "x"
    public int minValue;
    public int maxValue;
}

[CreateAssetMenu(fileName = "RoundData", menuName = "MathGame/RoundData")]
public class RoundData : ScriptableObject
{
    public List<OperatorSettings> settings;

    public OperatorSettings GetSettingsFor(string symbol)
    {
        return settings.Find(s => s.operatorSymbol == symbol);
    }
}
