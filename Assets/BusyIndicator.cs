using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class BusyIndicator : MonoBehaviour
{
    
    public AnimationCurve curve;
    public float duration = 2f;
    public float rotationSpeed = 10f;
    
    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        var t = Mathf.Repeat(Time.time / duration, 1f);
        var fill = curve.Evaluate(t);
        
        _image.fillAmount = fill;
        
        transform.Rotate(Vector3.forward * (rotationSpeed * Time.deltaTime));
    }
}
