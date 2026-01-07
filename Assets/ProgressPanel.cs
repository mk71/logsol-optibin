using System;
using BinPackers;
using TMPro;
using UnityEngine;

public class ProgressPanel : MonoBehaviour
{
    [SerializeField] private BoxCreator _boxCreator;
    
    [SerializeField] private RectTransform _itemSizePanel;
    [SerializeField] private RectTransform _guessPanel;
    [SerializeField] private RectTransform _calculatingPanel;
    [SerializeField] private RectTransform _resultPanel;
    [SerializeField] private RectTransform _readingPanel;
    
    [SerializeField] private TMP_InputField _guessInput;
    [SerializeField] private TMP_Text _resultMessage;
    [SerializeField] private TMP_Text _guessMessage;
    private int _guessCount = 0;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _itemSizePanel.gameObject.SetActive(true);
        _readingPanel.gameObject.SetActive(false);
        _guessPanel.gameObject.SetActive(false);
        _calculatingPanel.gameObject.SetActive(false);
        _resultPanel.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        _boxCreator.OnPackingFinished += OnPackingFinished;
        _boxCreator.OnItemSizeSet += OnItemSizeSet;
    }

    private void OnDisable()
    {
        _boxCreator.OnPackingFinished -= OnPackingFinished;
        _boxCreator.OnItemSizeSet -= OnItemSizeSet;
    }
    
    private void OnItemSizeSet(Vector3 itemSize)
    {
        Debug.Log($"1 Item size set to {itemSize}");
        _itemSizePanel.gameObject.SetActive(false);
        Debug.Log($"2 Item size set to {itemSize}");
        _readingPanel.gameObject.SetActive(false);
        Debug.Log($"3 Item size set to {itemSize}");
        _guessPanel.gameObject.SetActive(true);
        Debug.Log($"4 Item size set to {itemSize}");
        _calculatingPanel.gameObject.SetActive(false);
        Debug.Log($"5 Item size set to {itemSize}");
        _resultPanel.gameObject.SetActive(false);
        Debug.Log($"Show guess panel");
    }

    private void OnPackingFinished(PackingResult packingResult)
    {
        _itemSizePanel.gameObject.SetActive(false);
        _readingPanel.gameObject.SetActive(false);
        _guessPanel.gameObject.SetActive(false);
        _calculatingPanel.gameObject.SetActive(false);
        _resultPanel.gameObject.SetActive(true);

        _guessMessage.text = $"Your guess was {_guessCount} items.";
        _resultMessage.text = $"Packed items count is {packingResult.Items.Count}.";
    }

    public void OnCalculate()
    {
        _boxCreator.CreateBoxes();
        
        _guessCount = int.Parse(_guessInput.text);
        
        _itemSizePanel.gameObject.SetActive(false);
        _readingPanel.gameObject.SetActive(false);
        _guessPanel.gameObject.SetActive(false);
        _calculatingPanel.gameObject.SetActive(true);
        _resultPanel.gameObject.SetActive(false);
    }
    
    public void OnReadItemSize()
    {
        _itemSizePanel.gameObject.SetActive(false);
        _readingPanel.gameObject.SetActive(true);
        _guessPanel.gameObject.SetActive(false);
        _calculatingPanel.gameObject.SetActive(false);
        _resultPanel.gameObject.SetActive(false);
    }
    
    public void OnFinish()
    {
        _itemSizePanel.gameObject.SetActive(true);
        _readingPanel.gameObject.SetActive(false);
        _guessPanel.gameObject.SetActive(false);
        _calculatingPanel.gameObject.SetActive(false);
        _resultPanel.gameObject.SetActive(false);
        
        _boxCreator.ClearBoxes();
    }
}
