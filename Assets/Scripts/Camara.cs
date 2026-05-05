using UnityEngine;

public class Camara : MonoBehaviour
{
    public Transform objetivo;

    public float suavizado = 0.15f;
    public Vector3 offset;

    public float lookAheadDist = 2f;
    public float lookAheadSpeed = 2f;

    private Vector3 velocidad = Vector3.zero;
    private float lookAheadActual;
    public float suavizadoY = 0.3f;

    void Update()
    {
        float input = Input.GetAxis("Horizontal");

        lookAheadActual = Mathf.Lerp(lookAheadActual, input * lookAheadDist, Time.deltaTime * lookAheadSpeed);

        float posY = Mathf.SmoothDamp(
            transform.position.y,
            objetivo.position.y,
            ref velocidad.y,
            suavizadoY
        );

        Vector3 posicionObjetivo = new Vector3(
            objetivo.position.x + lookAheadActual,
            posY,
            transform.position.z
        ) + offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicionObjetivo,
            ref velocidad,
            suavizado
        );
    }
}