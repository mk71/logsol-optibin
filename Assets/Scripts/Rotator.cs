using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    
    public float Speed
    {
        get => speed;
        set => speed = value;
    }

    private void Start()
    {
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * (speed * Time.deltaTime));
    }
}