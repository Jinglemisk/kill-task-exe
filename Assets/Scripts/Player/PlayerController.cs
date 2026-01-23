using UnityEngine;

public class PlayerController : MonoBehaviour
{
      [Header("Movement")]
      [SerializeField] float _moveSpeed = 6f;
      [SerializeField] float _jumpHeight = 1.6f;
      [SerializeField] float _gravity = -9.81f;

      [Header("Look")]
      [SerializeField] float _lookSensitivity = 0.1f;
      [SerializeField] Transform _cameraPivot;

      [Header("Camera Tilt")]
      [SerializeField] float _tiltRollAngle = 3f;      // Max roll angle for left/right strafe
      [SerializeField] float _tiltPitchAngle = 2f;     // Max pitch offset for forward/backward
      [SerializeField] float _tiltSpeed = 8f;          // How fast tilt responds to movement

      CharacterController _controller;
      InputSystem_Actions _input;
      float _yVelocity;
      float _pitch;
      float _currentRoll;       // Current roll tilt (left/right)
      float _currentTiltPitch;  // Current pitch offset (forward/backward)

      public InputSystem_Actions InputActions => _input;

      void Awake()
      {
          _controller = GetComponent<CharacterController>();
          _input = new InputSystem_Actions();
      }

      void OnEnable() => _input.Enable();
      void OnDisable() => _input.Disable();

      void Start()
      {
          Cursor.lockState = CursorLockMode.Locked;
          Cursor.visible = false;
      }

      void Update()
      {
          Vector2 move = _input.Player.Move.ReadValue<Vector2>();
          Vector3 moveWorld = transform.right * move.x + transform.forward * move.y;

          if (_controller.isGrounded && _yVelocity < 0f)
              _yVelocity = -2f;

          if (_input.Player.Jump.WasPressedThisFrame() && _controller.isGrounded)
              _yVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);

          _yVelocity += _gravity * Time.deltaTime;

          _controller.Move((moveWorld * _moveSpeed + Vector3.up * _yVelocity) * Time.deltaTime);

          // Mouse look
          Vector2 look = _input.Player.Look.ReadValue<Vector2>() * _lookSensitivity;
          transform.Rotate(Vector3.up, look.x);
          _pitch = Mathf.Clamp(_pitch - look.y, -90f, 90f);

          // Camera tilt based on movement direction
          // Roll: strafe right = tilt right (negative Z), strafe left = tilt left (positive Z)
          // Pitch offset: forward = tilt down (positive), backward = tilt up (negative)
          float targetRoll = -move.x * _tiltRollAngle;
          float targetPitch = move.y * _tiltPitchAngle;

          // Smooth interpolation for natural feel
          _currentRoll = Mathf.Lerp(_currentRoll, targetRoll, _tiltSpeed * Time.deltaTime);
          _currentTiltPitch = Mathf.Lerp(_currentTiltPitch, targetPitch, _tiltSpeed * Time.deltaTime);

          // Apply combined rotation: base pitch + tilt offset, no yaw, roll for strafe
          _cameraPivot.localRotation = Quaternion.Euler(_pitch + _currentTiltPitch, 0f, _currentRoll);
      }
}
