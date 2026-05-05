using UnityEngine;

public class ControladorPersonaje : MonoBehaviour
{
    public float velocidad = 8f;
    public float fuerzaSalto = 12f;

    private Rigidbody2D rb;
    private float movimiento;

    public Transform sueloCheck;
    public float radioSuelo = 0.2f;
    public LayerMask capaSuelo;
    private bool enSuelo;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Movimiento horizontal
        movimiento = Input.GetAxis("Horizontal");

        // Detectar suelo
        enSuelo = Physics2D.OverlapCircle(sueloCheck.position, radioSuelo, capaSuelo);

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * 2f * Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movimiento * velocidad, rb.linearVelocity.y);
    }
}