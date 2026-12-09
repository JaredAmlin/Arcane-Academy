using UnityEngine;

public class DeactivateCinematicObjects : MonoBehaviour
{
    [SerializeField] private GameObject[] _cinematicObjects;

    public void Deactivate()
    {
        foreach(GameObject obj in _cinematicObjects)
        {
            obj.SetActive(false);
        }
    }
 }
