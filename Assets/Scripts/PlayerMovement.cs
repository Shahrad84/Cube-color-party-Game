using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    CharacterController controller;
    public int speed;

    public int mouseSensitivity;
    private float x, z, mouseX, yRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        transform.position += (move * Time.deltaTime * speed);

        //Rotating in x and y axis
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(0, mouseX, 0);
    }
}
