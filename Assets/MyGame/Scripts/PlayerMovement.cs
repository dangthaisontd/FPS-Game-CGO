using UnityEngine;

[AddComponentMenu("DangSon/PlayerMovement")]
public class PlayerMovement : MonoBehaviour
{
    [Header("Character Setting")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float gravity = -9.81f * 2;
    [SerializeField] private float jumHeight = 3f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundDistance = 0.4f;
    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 lastPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       controller = GetComponent<CharacterController>();
    }
    // Update is called once per frame
    void Update()
    {
        if(IsCheckGround()&&velocity.y<0)
        {
            velocity.y = -2f;
        }
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = (transform.right * x+transform.forward*z);
        controller.Move(move * speed * Time.deltaTime);
        if (Input.GetButtonDown("Jump") && IsCheckGround())
        {
            velocity.y = Mathf.Sqrt(jumHeight - gravity * 2f);
        }
        velocity.y += gravity* Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    bool IsCheckGround()
    {
        bool ground = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        return ground;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}
