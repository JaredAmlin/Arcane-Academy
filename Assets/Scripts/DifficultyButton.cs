using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifficultyButton : MonoBehaviour
{
    [SerializeField] private GameObject _difficultyToggle;

    public void DifficultyToggle()
    {
        if (_difficultyToggle.activeInHierarchy)
        {
            _difficultyToggle.SetActive(false);
        }
        else
            _difficultyToggle.SetActive(true);
    }
}
