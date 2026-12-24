using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
//[RequireComponent(typeof(PlayerCamera))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerController : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerCamera playerCamera;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerMovement = GetComponent<PlayerMovement>();
        playerCamera = GetComponent<PlayerCamera>();
    }

    private void OnEnable()
    {
        BindInputs();
    }

    private void OnDisable()
    {
        UnBindInputs();
    }

    protected virtual void BindInputs()
    {
        //playerInput.actions["OpenMenu"].performed += OnOpenMenu;
        //playerInput.actions["CloseMenu"].performed += OnCloseMenu;

        playerInput.actions["Move"].performed += playerMovement.OnMove;
        playerInput.actions["Move"].canceled += playerMovement.OnMove;

        playerInput.actions["Look"].performed += playerCamera.OnLook;
    }

    protected virtual void UnBindInputs()
    {
        //playerInput.actions["OpenMenu"].performed -= OnOpenMenu;
        //playerInput.actions["CloseMenu"].performed -= OnCloseMenu;

        playerInput.actions["Move"].performed -= playerMovement.OnMove;
        playerInput.actions["Move"].canceled -= playerMovement.OnMove;

        playerInput.actions["Look"].performed -= playerCamera.OnLook;
    }

    //private void OnCloseMenu(InputAction.CallbackContext obj)
    //{
    //    GameMode.Instance.HideInventory();
    //    playerInput.SwitchCurrentActionMap("Game");
    //}

    //private void OnOpenMenu(InputAction.CallbackContext obj)
    //{
    //    GameMode.Instance.ShowInventory(GetComponent<Inventory>());
    //    playerInput.SwitchCurrentActionMap("Menu");
    //}
}
