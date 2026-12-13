
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public int moveSpeed = 5;
    public float fixedY = 5f;
    private Vector2 moveInput;
    public CharacterController player;
    public void Start()
    {
        player = GetComponent<CharacterController>();
    }
    public void OnMove(InputValue inputValue)
    {
        moveInput = inputValue.Get<Vector2>();
    }
    public void Update()
    {
        player.Move(new Vector3(moveInput.x, 0, 0) * moveSpeed * Time.deltaTime);
        Vector3 position = transform.position;
        position.y = fixedY;
        position.z = 0;
        transform.position = position; //fire goated overide! <3
    }
}