using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController characterController;
    public Vector3 Velocity { get { return characterController.velocity; } }

    private Vector2 movementInput;
    private Vector3 movementVelocity;
    private Vector3 movement;

    [SerializeField] private float Gravity = 2.81f;
    [SerializeField] private float Speed = 5f;
    private void Awake()
    {
    characterController = GetComponent<CharacterController>();    
    }

    public void OnMove(InputAction.CallbackContext obj)
    {
        movementInput = obj.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void Update()
    {
        movement = transform.right * movementInput.x + transform.forward * movementInput.y;
        movementVelocity.y -= Gravity * Time.deltaTime;

        characterController.Move(((movement * Speed) + movementVelocity) * Time.deltaTime);
    }
}
