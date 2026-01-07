using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMenu : MonoBehaviour
{
    [SerializeField] private TMP_InputField _widthInput;
    [SerializeField] private TMP_InputField _heightInput;
    [SerializeField] private TMP_InputField _depthInput;
    [SerializeField] private TMP_InputField _amountInput;
    [SerializeField] private Toggle _showContainerToggle;
    [SerializeField] private Button _fillButton;

    [SerializeField] private BoxCreator _boxCreator;

    private Vector3 _boxSize = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OnCreateBoxes()
    {
        var amount = int.Parse(_amountInput.text);

        _boxCreator.CreateBoxes(amount);
    }

    public void OnReadSize()
    {
        var width = float.Parse(_widthInput.text);
        var height = float.Parse(_heightInput.text);
        var depth = float.Parse(_depthInput.text);

        _boxSize = new Vector3(width, height, depth);
        _boxCreator.ItemSize = _boxSize;

        _fillButton.interactable = !(_boxSize.x == 0 || _boxSize.y == 0 || _boxSize.z == 0);
        _amountInput.interactable = _fillButton.interactable;

        _boxCreator.ResizeBox();
    }

    public void ShowContainer(bool show)
    {
        _boxCreator.ShowContainer(show);
    }

    public void Animate(bool animate)
    {
        _boxCreator.ShowContainer(animate);
    }
}