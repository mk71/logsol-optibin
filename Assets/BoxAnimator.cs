using UnityEngine;

public class BoxAnimator : MonoBehaviour
{
    [SerializeField] private float duration;
    
    [SerializeField] private float delay;
    
    [SerializeField] private float yOffset;

    private Vector3 _endPos = Vector3.negativeInfinity;

    public Vector3 EndPos
    {
        get => _endPos;
        set => _endPos = value;
    }

    public float Delay
    {
        get => delay;
        set => delay = value;
    }
    
    public float Duration
    {
        get => duration;
        set => duration = value;
    }
    
    public float YOffset
    {
        get => yOffset;
        set => yOffset = value;
    }


    private float _startTime;
    private Vector3 _startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _startTime = Time.time;
        _startPos = transform.position + new Vector3(0, yOffset, 0);
        _endPos = transform.position;
        transform.position = _startPos;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time < _startTime + delay) return;

        if (transform.position == _endPos) return;
        
        var t = (Time.time - _startTime - delay) / duration;
        if (t > 1) t = 1;

        transform.position = Vector3.Lerp(_startPos, _endPos, EaseOutQuart(t));
    }
    
    private float EaseOutSine(float t) {
        return Mathf.Sin((t * Mathf.PI) / 2);
    }
    
    private float EaseOutQuart(float t) {
        return 1 - Mathf.Pow(1 - t, 4);
    }
}
