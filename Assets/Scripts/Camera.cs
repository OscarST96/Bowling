using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform target;        // A quién seguir
    public Vector3 offset = new Vector3(0, 5, -10);
    public float speed = 5f;        // Qué tan rápido sigue

    void LateUpdate()
    {
        if (!target) return;
        TargetObject();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "CameraStop")
            speed = 0;
    }
    private void TargetObject()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + offset, speed * Time.deltaTime
        );
    }
}
