using UnityEngine;

using UnityEngine.InputSystem;



public class PlayerMove3D : MonoBehaviour

{

    public float moveSpeed = 5f;



    private Vector2 moveInput;

    private Rigidbody rb;



    void Awake()

    {

        rb = GetComponent<Rigidbody>();

    }



    public void OnMove(InputAction.CallbackContext context)

    {

        moveInput = context.ReadValue<Vector2>();
        Debug.Log("“ü—Í" + moveInput);

    }



    void FixedUpdate()

    {

        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);



        rb.linearVelocity = new Vector3(

        move.x * moveSpeed,

        rb.linearVelocity.y,

        move.z * moveSpeed

        );

    }

}
