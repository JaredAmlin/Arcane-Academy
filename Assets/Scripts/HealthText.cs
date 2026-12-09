using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    private const string _disableText = "DisableText";

    private void OnEnable()
    {
        Invoke(_disableText, 2f);
    }

    private void DisableText()
    {
        this.gameObject.SetActive(false);
    }
}
