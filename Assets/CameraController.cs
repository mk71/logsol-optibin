using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private Transform _lookAt;
    
    public InputActionAsset InputActions;
    
    private InputAction _moveAction;
    private InputAction _zoomAction; 
    
    public float OrbitSpeed = 90f;
    public float HeightSpeed = 50f;
    public float ZoomSpeed = 0.2f;
    
    private Vector2 _moveAmount;
    private float _zoomAmount;

    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _zoomAction = InputSystem.actions.FindAction("Zoom");
    }
    
    bool IsUIFocused()
    {
        return EventSystem.current != null &&
               EventSystem.current.currentSelectedGameObject != null;
    }

    private void FixedUpdate()
    {
        if (IsUIFocused()) return;
        
        _camera.transform.RotateAround( _lookAt.position, Vector3.down, _moveAmount.x * OrbitSpeed * Time.deltaTime);

        var camRot = _camera.transform.localEulerAngles.x;
        if (camRot > 180f) camRot -= 360f;
        
        if ( (camRot < 70f && _moveAmount.y > 0) 
             || (camRot > 5f && _moveAmount.y < 0))
        {
            _camera.transform.RotateAround( _lookAt.position, _camera.transform.right, _moveAmount.y * HeightSpeed * Time.deltaTime);
        }

        _camera.transform.LookAt(_lookAt);
        
        if ( _zoomAmount != 0)
        {
            var camOffset = _camera.transform.forward * (ZoomSpeed * _zoomAmount * Time.deltaTime);
            _camera.transform.position += camOffset;
        }
        
       
        
    }

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _moveAmount = _moveAction.ReadValue<Vector2>();
        _zoomAmount = _zoomAction.ReadValue<float>();
    }
}
