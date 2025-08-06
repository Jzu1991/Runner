using UnityEngine;

// Este script controla el movimiento del jugador, incluyendo el cambio de carril y el salto.
public class PlayerController : MonoBehaviour
{
    // --- VARIABLES DE MOVIMIENTO ---
    private CharacterController controller;
    private Vector3 moveDirection;
    public float forwardSpeed = 10f; // Velocidad de avance constante
    public float laneChangeSpeed = 15f; // Velocidad para cambiar de carril
    public float jumpForce = 8f; // Fuerza del salto
    public float gravity = 20f; // Gravedad que afecta al jugador

    // --- VARIABLES DE CARRILES ---
    private int desiredLane = 1; // 0 = Izquierda, 1 = Centro, 2 = Derecha
    public float laneDistance = 4f; // Distancia entre los carriles


    void Start()
    {
        // Obtenemos los componentes necesarios al iniciar el juego
        controller = GetComponent<CharacterController>();
  
    }

    void Update()
    {
        // --- MANEJO DE INPUT ---

        // Si el jugador presiona la tecla 'D' o la flecha derecha, se mueve al carril de la derecha.
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            desiredLane++;
            if (desiredLane == 3) // Si ya está en el carril derecho, no se mueve más.
            {
                desiredLane = 2;
            }
        }

        // Si el jugador presiona la tecla 'A' o la flecha izquierda, se mueve al carril de la izquierda.
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            desiredLane--;
            if (desiredLane == -1) // Si ya está en el carril izquierdo, no se mueve más.
            {
                desiredLane = 0;
            }
        }

        // --- CÁLCULO DE MOVIMIENTO ---

        // Calculamos la posición objetivo en el eje X según el carril deseado.
        Vector3 targetPosition = transform.position.z * transform.forward + transform.position.y * transform.up;
        if (desiredLane == 0)
        {
            targetPosition += Vector3.left * laneDistance;
        }
        else if (desiredLane == 2)
        {
            targetPosition += Vector3.right * laneDistance;
        }

        // --- MOVIMIENTO DEL JUGADOR ---

        // Movemos al jugador hacia adelante
        moveDirection.z = forwardSpeed;

        // Aplicamos el movimiento de cambio de carril de forma suave (interpolación)
        if (transform.position != targetPosition)
        {
            Vector3 diff = targetPosition - transform.position;
            Vector3 moveDir = diff.normalized * laneChangeSpeed * Time.deltaTime;
            if (moveDir.sqrMagnitude < diff.sqrMagnitude)
                controller.Move(moveDir);
            else
                controller.Move(diff);
        }

        // --- MANEJO DEL SALTO ---
        // Verificamos si el jugador está en el suelo para poder saltar.
        if (controller.isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                moveDirection.y = jumpForce;
            }
        }

        // Aplicamos la gravedad constantemente
        moveDirection.y -= gravity * Time.deltaTime;

        // Movemos el CharacterController con todos los cálculos aplicados.
        controller.Move(moveDirection * Time.deltaTime);
    }

    // --- MANEJO DE COLISIONES ---
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            // Detenemos el movimiento del jugador y llamamos al GameManager.
            forwardSpeed = 0;
            // Desactivamos este script para que el jugador no pueda seguir moviéndose.
            this.enabled = false;

            GameManager.instance.GameOver();
        }
    }
}
