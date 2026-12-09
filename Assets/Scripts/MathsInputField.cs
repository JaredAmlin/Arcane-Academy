using UnityEngine;
using TMPro;

public class MathsInputField : MonoBehaviour
{
    private TMP_InputField _inputField;
    [SerializeField] private MathManager _mathManager;

    private void Awake()
    {
        _inputField = GetComponent<TMP_InputField>();

        _inputField.onSubmit.AddListener(OnInputSubmit);
    }

    private void OnInputSubmit(string text)
    {
        _inputField.interactable = false;

        _inputField.DeactivateInputField();

        _mathManager.Solve(text);
    }

    public void EnableInputField()
    {
        _inputField.interactable = true;
        _inputField.text = "";
        _inputField.ActivateInputField();
    }

    public void DisableInputField()
    {
        _inputField.text = "";

        _inputField.DeactivateInputField();
        _inputField.interactable = false;
    }
}
