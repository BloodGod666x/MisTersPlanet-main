using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerMovement : MonoBehaviour
{
    public InputActionAsset inputAsset;

    private InputAction leftAction;
    private InputAction rightAction;

    public float moveSpeed = 5f;

    private void Awake()
    {
        var actionMap = inputAsset.FindActionMap("PlayerInput");
        leftAction = actionMap.FindAction("Left");
        rightAction = actionMap.FindAction("Right");
    }

    private void OnEnable()
    {
        leftAction.Enable();
        rightAction.Enable();
    }

    private void OnDisable()
    {
        leftAction.Disable();
        rightAction.Disable();
    }

    private void Update()
    {
        float moveDirection = 0f;

        if (leftAction.IsPressed())
        {
            moveDirection = -1f;
        }
        else if (rightAction.IsPressed())
        {
            moveDirection = 1f;
        }

        transform.Translate(Vector3.right * moveDirection * moveSpeed * Time.deltaTime);
    }
}