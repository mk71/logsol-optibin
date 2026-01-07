using System;
using System.Collections;
using System.Collections.Generic;
using BinPackers;
using UnityEngine;

public class BoxCreator : MonoBehaviour
{
    private static BoxCreator _instance;
    
    [SerializeField] private GameObject _boxPrefab;

    [SerializeField] private GameObject _container;

    private List<GameObject> _boxes = new();

    private Vector3 _binSize = new Vector3(0.603f, 0.198f, 0.403f);
    
    private Vector3 _itemSize = Vector3.zero;

    private Bounds? bounds = null;

    private bool _animate = false;
    private GameObject _previewBox;

    public Action<PackingResult> OnPackingFinished;
    public Action<Vector3> OnItemSizeSet;

    public static BoxCreator Instance => _instance;

    private void Awake()
    {
        _instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    public Vector3 ItemSize
    {
        get => _itemSize;
        set
        {
            _itemSize = value;
            OnItemSizeSet?.Invoke(_itemSize);
        } 
    }

    private IBinPackingService GetPacker()
    {
        return new CromulentBisgettiPacker();
    }

    public void CreateBoxes(int quantity = -1)
    {   
        StartCoroutine(CalcLayoutAndPlaceBoxes(quantity));
    }

    private IEnumerator CalcLayoutAndPlaceBoxes(int quantity)
    {
        ClearBoxes();
        
        yield return null;
        
        var packingResult = quantity > 0 ? GetPacker().Pack(_binSize, _itemSize, quantity) : GetPacker().Pack(_binSize, _itemSize);

        bounds = packingResult.Bounds;

        var offset = bounds.Value.center -
                     new Vector3(_container.transform.position.x, _binSize.y / 2 + 0.02f, _container.transform.position.z);
        offset -= _container.transform.position;

        var animationDelay = 0f;

        var delay = 1f / packingResult.Items.Count;

        foreach (var binItem in packingResult.Items)
        {
            var box = CreateBox(binItem.Id, binItem.Dimensions);

            var boxAnimator = box.AddComponent<BoxAnimator>();
            boxAnimator.Duration = 0.5f;
            boxAnimator.YOffset = 0.82f;
            boxAnimator.Delay = animationDelay;
            animationDelay += delay;

            box.transform.position = binItem.Position - offset;
            box.transform.rotation = Quaternion.Euler(binItem.Rotation.x, binItem.Rotation.y, binItem.Rotation.z);

            _boxes.Add(box);

            Debug.Log($"Packed item: {binItem.Id}");
        }
        
        OnPackingFinished?.Invoke(packingResult);
        
        yield return null;
    }

    private GameObject CreateBox(string id, Vector3 dimensions)
    {
        var box = Instantiate(_boxPrefab, transform);
        box.SetActive(true);
        box.name = $"Box_{id}";

        var boxResizer = box.GetComponent<BoxResizer>();
        boxResizer.Width = dimensions.x;
        boxResizer.Height = dimensions.y;
        boxResizer.Depth = dimensions.z;
        return box;
    }

    public void ClearBoxes()
    {
        if (_previewBox) Destroy(_previewBox);

        foreach (var boxGO in _boxes)
        {
            Destroy(boxGO);
        }

        _boxes.Clear();
    }

    public void ShowContainer(bool show)
    {
        _container.SetActive(show);
    }

    /*private void OnDrawGizmos()
    {
        if (bounds == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(bounds.Value.center, bounds.Value.size);
    }*/

    public void Animate(bool animate)
    {
        _animate = animate;
    }

    public void ResizeBox()
    {
        ClearBoxes();
        _previewBox = CreateBox("box_preview", _itemSize);
        _previewBox.transform.position = new Vector3(0, 1f, 0);
        _previewBox.AddComponent<Rotator>();
    }
}