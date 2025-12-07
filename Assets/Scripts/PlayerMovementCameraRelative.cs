using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementCameraRelative : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("References")]
    public Camera cam; 

    private Rigidbody rb;
    private Vector3 moveInput = Vector3.zero;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    void Update()
    {
  
        float h = Input.GetAxis("Horizontal"); 
        float v = Input.GetAxis("Vertical"); 
        if (cam != null)
        {

            Vector3 camForward = cam.transform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = cam.transform.right;
            camRight.y = 0f;
            camRight.Normalize();

            moveInput = camForward * v + camRight * h;
        }
        else
        {
         
            moveInput = new Vector3(h, 0f, v);
        }

        if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();
    }

    void FixedUpdate()
    {
   
        Vector3 velocity = moveInput * moveSpeed;
        Vector3 newPos = rb.position + velocity * Time.fixedDeltaTime;
        rb.MovePosition(newPos);


        if (moveInput.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveInput, Vector3.up);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
        }
    }
}
