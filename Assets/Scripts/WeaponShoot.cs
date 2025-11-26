using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] Lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 100f;

    bool isFiring = false;

    void Start() 
    {
        Cursor.visible = false;
    }

    private void Update() 
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();
        AimLaser();
    }

    public void OnWeapon(InputValue value) 
    {
        isFiring = value.isPressed;
    }

    void ProcessFiring() 
    {
        foreach (GameObject Laser in Lasers)
        {
            var emmissionModule = Laser.GetComponent<ParticleSystem>().emission;
            emmissionModule.enabled = isFiring;
        }
    }

    void MoveCrosshair() 
    {
        crosshair.position = Input.mousePosition;
    }

    void MoveTargetPoint() 
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimLaser() 
    {
        foreach (GameObject Laser in Lasers)
        {
            Vector3 fireDirection = targetPoint.position - this.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            Laser.transform.rotation = rotationToTarget;
        }
    }
}
