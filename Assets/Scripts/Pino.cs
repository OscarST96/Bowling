using UnityEngine;

public class Pino : MonoBehaviour
{
    public Transform referenceUp;          // déjalo vacío si tu pista es plana
    public float angleThreshold = 30f;     // grados para considerar caído
    public float confirmTime = 0.4f;       // cuánto tiempo mantener esa inclinación

    public bool isDown;                    // léelo desde otros scripts

    float t;

    void Update()
    {
        if (isDown) return;

        Vector3 upRef = referenceUp ? referenceUp.up : Vector3.up;
        float tilt = Vector3.Angle(transform.up, upRef);

        t = (tilt >= angleThreshold) ? t + Time.deltaTime : 0f;
        if (t >= confirmTime) isDown = true;
    }


}
