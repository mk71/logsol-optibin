using System;
using System.Collections.Generic;
using UnityEngine;

public struct VertData
{
    public int vertIndex;
    public Color vertColor;
    public Vector3 orgPos;
}

public class BoxResizer : MonoBehaviour
{
    [SerializeField, Range(0.05f, 0.2f)] private float width = 0.1f;

    [SerializeField, Range(0.05f, 0.2f)] private float _height = 0.1f;

    [SerializeField, Range(0.05f, 0.2f)] private float _depth = 0.1f;

    [SerializeField] private GameObject _sticker;

    private bool _meshRead = false;

    [SerializeField] private MeshFilter _meshFilter;

    public List<VertData> _topLeftBack = new();
    public List<VertData> _topRightBack = new();
    public List<VertData> _topLeftFront = new();
    public List<VertData> _topRightFront = new();
    public List<VertData> _bottomLeftBack = new();
    public List<VertData> _bottomRightBack = new();
    public List<VertData> _bottomLeftFront = new();
    public List<VertData> _bottomRightFront = new();
    public List<VertData> _topRightCenter = new();
    public List<VertData> _topLeftCenter = new();
    private Bounds _orgBounds;

    private bool _updateNeeded = false;
    private Vector3 _orgStickerPos;


    public float Width
    {
        get => width;
        set
        {
            width = value;
            Debug.Log($"width: {width}");
            _updateNeeded = true;
        }
    }

    [SerializeField, Range(0.05f, 0.2f)]
    public float Height
    {
        get => _height;
        set
        {
            _height = value;
            _updateNeeded = true;
        }
    }

    [SerializeField, Range(0.05f, 0.2f)]
    public float Depth
    {
        get => _depth;
        set
        {
            _depth = value;
            _updateNeeded = true;
        }
    }

    private void ReadMesh()
    {
        if (_meshRead || _meshFilter == null) return;
        _meshRead = true;

        _topLeftBack.Clear();
        _topRightBack.Clear();
        _topLeftFront.Clear();
        _topRightFront.Clear();
        _bottomLeftBack.Clear();
        _bottomRightBack.Clear();
        _bottomLeftFront.Clear();
        _bottomRightFront.Clear();
        _topRightCenter.Clear();
        _topLeftCenter.Clear();


        var mesh = _meshFilter.mesh;

        for (var i = 0; i < mesh.vertexCount; i++)
        {
            var vert = mesh.vertices[i];
            Color color = mesh.colors[i];
            var data = new VertData { vertIndex = i, vertColor = color, orgPos = vert };

            Debug.Log($"index: {i} color: {color}");

            if (color.Equals(new Color(0.498039216f, 0, 0, 1)))
            {
                _topLeftBack.Add(data);
            }
            else if (color.Equals(Color.red))
            {
                _topRightBack.Add(data);
            }
            else if (color.Equals(Color.green))
            {
                _topRightFront.Add(data);
            }
            else if (color.Equals(Color.blue))
            {
                _topLeftFront.Add(data);
            }
            else if (color.Equals(new Color(1, 1, 0, 1)))
            {
                _bottomLeftBack.Add(data);
            }
            else if (color.Equals(Color.magenta))
            {
                _bottomRightBack.Add(data);
            }
            else if (color.Equals(Color.cyan))
            {
                _bottomRightFront.Add(data);
            }
            else if (color.Equals(new Color(0, 0.498039216f, 0, 1)))
            {
                _bottomLeftFront.Add(data);
            }
            else if (color.Equals(new Color(0.498039216f, 0.498039216f, 0, 1)))
            {
                _topLeftCenter.Add(data);
            }
            else if (color.Equals(new Color(0, 0.498039216f, 0.498039216f, 1)))
            {
                _topRightCenter.Add(data);
            }
        }

        _orgStickerPos = _sticker.transform.localPosition;
        _orgBounds = mesh.bounds;
    }


    private void UpdateMesh()
    {
        if (!_meshRead) return;

        var deltaWidth = width - (_orgBounds.max.x - _orgBounds.min.x);

        var deltaHeight = _height - (_orgBounds.max.y - _orgBounds.min.y);

        var deltaDepth = _depth - (_orgBounds.max.z - _orgBounds.min.z);

        Debug.Log($"width: {deltaWidth} height: {deltaHeight} depth: {deltaDepth}");

        var verts = _meshFilter.sharedMesh.vertices;

        foreach (var vertData in _topRightFront)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x - deltaWidth / 2,
                vertData.orgPos.y + deltaHeight / 2,
                vertData.orgPos.z + deltaDepth / 2);
        }

        foreach (var vertData in _topRightCenter)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x - deltaWidth / 2,
                vertData.orgPos.y + deltaHeight / 2,
                vertData.orgPos.z);
        }

        foreach (var vertData in _topRightBack)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x - deltaWidth / 2,
                vertData.orgPos.y + deltaHeight / 2,
                vertData.orgPos.z - deltaDepth / 2);
        }


        foreach (var vertData in _topLeftFront)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x + deltaWidth / 2,
                vertData.orgPos.y + deltaHeight / 2,
                vertData.orgPos.z + deltaDepth / 2);
        }

        foreach (var vertData in _topLeftCenter)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x + deltaWidth / 2,
                vertData.orgPos.y + deltaHeight / 2,
                vertData.orgPos.z);
        }

        foreach (var vertData in _topLeftBack)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x + deltaWidth / 2,
                vertData.orgPos.y + deltaHeight / 2,
                vertData.orgPos.z - deltaDepth / 2);
        }


        foreach (var vertData in _bottomRightFront)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x - deltaWidth / 2,
                vertData.orgPos.y - deltaHeight / 2,
                vertData.orgPos.z + deltaDepth / 2);
        }

        foreach (var vertData in _bottomRightBack)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x - deltaWidth / 2,
                vertData.orgPos.y - deltaHeight / 2,
                vertData.orgPos.z - deltaDepth / 2);
        }

        foreach (var vertData in _bottomLeftFront)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x + deltaWidth / 2,
                vertData.orgPos.y - deltaHeight / 2,
                vertData.orgPos.z + deltaDepth / 2);
        }

        foreach (var vertData in _bottomLeftBack)
        {
            verts[vertData.vertIndex] = new Vector3(vertData.orgPos.x + deltaWidth / 2,
                vertData.orgPos.y - deltaHeight / 2,
                vertData.orgPos.z - deltaDepth / 2);
        }

        _meshFilter.sharedMesh.vertices = verts;

        _sticker.transform.localPosition = new Vector3(_sticker.transform.localPosition.x,
            _orgStickerPos.y + deltaHeight/2, _sticker.transform.localPosition.z);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ReadMesh();
        _updateNeeded = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (_updateNeeded)
        {
            _updateNeeded = false;
            UpdateMesh();
        }
    }

    private void OnValidate()
    {
        _updateNeeded = true;
    }
}