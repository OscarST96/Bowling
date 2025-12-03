using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    [SerializeField] private float force;
    [SerializeField] private float speed = 1;
    [SerializeField] private Color color;

    private Vector3 direction;
    private Rigidbody myRb;
    private bool shot;//Indicador de si e disparado o no

    public float Speed => speed;
    public bool Shot => shot;
    void Start()
    {
        myRb = GetComponent<Rigidbody>();
        direction = Vector3.forward;
        shot = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!shot)
            transform.position = new Vector3(transform.position.x + Time.deltaTime * speed, transform.position.y, transform.position.z);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Derecha"))
            speed = -Mathf.Abs(speed);
        if (other.CompareTag("Izquierda"))
            speed = Mathf.Abs(speed);

    }
    public void ThrowBall(InputAction.CallbackContext context)
    {
        if(context.performed && !shot)
        {
            myRb.AddForce(direction * force, ForceMode.Impulse);
            shot = true;
        }
    }
}
