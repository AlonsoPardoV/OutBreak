using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float gravedad = -9.81f;

    [Header("Camara")]
    public Transform camara;
    public float sensibilidadMouse = 200f;

    private CharacterController controller;
    private float velocidadVertical;
    private float rotacionX;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Movimiento();
        Mirar();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Cursor.lockState == CursorLockMode.None &&
            Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Movimiento()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direccion =
            transform.right * horizontal +
            transform.forward * vertical;

        direccion = Vector3.ClampMagnitude(direccion, 1f);

        if (controller.isGrounded && velocidadVertical < 0)
        {
            velocidadVertical = -2f;
        }

        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento =
            direccion * velocidad +
            Vector3.up * velocidadVertical;

        controller.Move(movimiento * Time.deltaTime);
    }

    void Mirar()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") *
                       sensibilidadMouse * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y") *
                       sensibilidadMouse * Time.deltaTime;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -80f, 80f);

        camara.localRotation = Quaternion.Euler(rotacionX, 0, 0);
        transform.Rotate(Vector3.up * mouseX);
    }
}
