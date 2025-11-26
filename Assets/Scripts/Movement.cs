using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] float controlSpeed = 10f;
    [SerializeField] float xClampRange = 5f;
    [SerializeField] float yClampRange = 4f;

    [SerializeField] float controlRollFactor = 20f;
    [SerializeField] float controlPitchFactor = 18f;
    [SerializeField] float rotationSpeed = 10f;


    Vector2 movement;


    void Update()
    {
        ProcessMovement();
        ProcessRotation();
    }

    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    void ProcessMovement()
    {
        float xOffset = movement.x * controlSpeed * Time.deltaTime;
        float RawXPos = transform.localPosition.x + xOffset;
        float ClampedXPos = Mathf.Clamp(RawXPos, -xClampRange, xClampRange);
        
        float yOffset = movement.y * controlSpeed * Time.deltaTime;
        float RawYPos = transform.localPosition.y + yOffset;
        float ClampedYPos = Mathf.Clamp(RawYPos, -yClampRange, yClampRange);

        transform.localPosition = new Vector3(ClampedXPos, ClampedYPos, 0f);
    }

    void ProcessRotation()
    {
        float roll = -controlRollFactor * movement.x;
        float pitch = -controlPitchFactor * movement.y;
        Quaternion targetRotation = Quaternion.Euler(0f, pitch, roll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}

