using System;
using System.Collections.Generic;
using UnityEngine;

public class BeeMotion : MonoBehaviour
{
    private const int RightMouseButton = 1;

    [SerializeField] private float movementSpeed = 8f;
    [SerializeField] private float movementSmoothTime = 0.25f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float movementJitterAmount = 0.06f;
    [SerializeField] private float movementJitterFrequency = 18f;
    [SerializeField] private Transform movementReference;
    [SerializeField] private Transform visualModel;
    [SerializeField] private Transform visualWings;
    [SerializeField] private HealthBar healthBar;

    private readonly HashSet<int> collectedFlowerIds = new HashSet<int>();
    private Vector3 smoothedMovement;
    private Vector3 movementVelocity;
    private Vector3 previousJitterOffset;
    private Quaternion visualStartingLocalRotation;
    private Quaternion wingsStartingLocalRotation;

    private void Awake()
    {
        if (healthBar == null)
        {
            healthBar = GetComponent<HealthBar>();
        }

        if (healthBar == null)
        {
            Debug.LogError($"BeeMotion on {name} requires a HealthBar reference.", this);
        }

        if (visualModel == null)
        {
            Transform body = transform.Find("BeeBody");
            visualModel = body != null ? body : transform;
        }

        visualStartingLocalRotation = visualModel.localRotation;

        if (visualWings == null)
        {
            visualWings = transform.Find("Wings");
        }

        if (visualWings != null)
        {
            wingsStartingLocalRotation = visualWings.localRotation;
        }
    }

    private void Update()
    {
        UpdateMovement();
        UpdateFacing();
        UpdateVisualFlip();
    }

    private void OnCollisionEnter(Collision collision)
    {
        Transform flower = collision.transform;
        while (flower != null && !IsFlowerName(flower.name))
        {
            flower = flower.parent;
        }

        if (flower != null)
        {
            if (!collectedFlowerIds.Add(flower.GetInstanceID()))
            {
                return;
            }

            if (healthBar != null)
            {
                healthBar.CollectFlower();
            }

            Destroy(flower.gameObject);
        }
    }

    private static bool IsFlowerName(string objectName)
    {
        return string.Equals(objectName, "Flower", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("Flower(Clone)", StringComparison.OrdinalIgnoreCase);
    }

    private void UpdateMovement()
    {
        Vector3 input = Vector3.zero;
        Transform directionReference = movementReference != null ? movementReference : transform;

        if (Input.GetKey(KeyCode.W))
        {
            input -= directionReference.forward;
        }

        if (Input.GetKey(KeyCode.S))
        {
            input += directionReference.forward;
        }

        if (Input.GetKey(KeyCode.A))
        {
            input += directionReference.right;
        }

        if (Input.GetKey(KeyCode.D))
        {
            input -= directionReference.right;
        }

       /* if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            input += Vector3.down;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            input += Vector3.up;
        }*/

        input = Vector3.ClampMagnitude(input, 1f) * movementSpeed;
        smoothedMovement = Vector3.SmoothDamp(
            smoothedMovement,
            input,
            ref movementVelocity,
            Mathf.Max(0.01f, movementSmoothTime));

        Vector3 jitterOffset = Vector3.zero;
        if (input.sqrMagnitude > 0f)
        {
            float time = Time.time * movementJitterFrequency;
            jitterOffset = new Vector3(
                Mathf.PerlinNoise(time, 0f) - 0.5f,
                Mathf.PerlinNoise(0f, time) - 0.5f,
                Mathf.PerlinNoise(time, time) - 0.5f) * (movementJitterAmount * 2f);
        }

        transform.position += smoothedMovement * Time.deltaTime + jitterOffset - previousJitterOffset;
        previousJitterOffset = jitterOffset;
    }

    private void UpdateFacing()
    {
        if (!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.S))
        {
            return;
        }

        float turnDirection = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            turnDirection -= 1f;
        }

        if (Input.GetKey(KeyCode.D))
        {
            turnDirection += 1f;
        }

        if (turnDirection == 0f)
        {
            return;
        }

        transform.Rotate(Vector3.up, turnDirection * turnSpeed * Time.deltaTime, Space.World);
    }

    private void UpdateVisualFlip()
    {
        float flipAngle = Input.GetMouseButton(RightMouseButton) ? 180f : 0f;
        Quaternion flipRotation = Quaternion.Euler(0f, flipAngle, 0f);
        visualModel.localRotation = visualStartingLocalRotation * flipRotation;

        if (visualWings != null)
        {
            visualWings.localRotation = wingsStartingLocalRotation * flipRotation;
        }
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0f, movementSpeed);
        movementSmoothTime = Mathf.Max(0.01f, movementSmoothTime);
        turnSpeed = Mathf.Max(0f, turnSpeed);
        movementJitterAmount = Mathf.Max(0f, movementJitterAmount);
        movementJitterFrequency = Mathf.Max(0f, movementJitterFrequency);
    }
}
