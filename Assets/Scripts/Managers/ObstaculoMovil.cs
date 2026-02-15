using UnityEngine;

public class ObstaculoMovil : MonoBehaviour
{
    [Header("Configuración General")]
    public float velocidad = 2f;
    public bool esCircular = false; 

    [Header("Ajustes PingPong (Lineal)")]
    public float distancia = 5f;
    private Vector3 posicionInicial;

    [Header("Ajustes Circulares")]
    public Transform centro; 

    private Rigidbody rb;

    void Start()
    {
        posicionInicial = transform.position;
        rb = GetComponent<Rigidbody>();
        
        
        if (rb != null) {
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }
    }

    void FixedUpdate()
    {
        if (esCircular && centro != null)
        {
            
            transform.RotateAround(centro.position, Vector3.up, velocidad * 10 * Time.fixedDeltaTime);
        }
        else
        {
            
            float movimiento = Mathf.PingPong(Time.time * velocidad, distancia);
            Vector3 nuevaPosicion = posicionInicial + transform.right * movimiento;
            
            
            rb.MovePosition(nuevaPosicion);
        }
    }
}