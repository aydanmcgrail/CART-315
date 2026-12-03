using System;
using UnityEngine;

public enum KidMotionState
{
    BasicMotion,
    GatheringFlower
}

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class KidMotion : MonoBehaviour
{
    [SerializeField] private KidMotionState currentState = KidMotionState.BasicMotion;
    [SerializeField] private float movementSpeed = 2f;
    [SerializeField] private float horizontalRange = 4f;
    [SerializeField] private float spinDuration = 0.5f;
    [SerializeField] private float flowerDetectionDistance = 8f;

    private Rigidbody body;
    private Vector3 centerPosition;
    private Quaternion startingRotation;
    private Transform targetFlower;
    private int direction = 1;
    private bool isSpinning;
    private bool returningToOrigin;
    private float spinElapsed;
    private Quaternion spinStartingRotation;

    public KidMotionState CurrentState => currentState;
    public bool IsMoving { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = true;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        centerPosition = transform.position;
        startingRotation = body.rotation;
    }

    private void OnEnable()
    {
        if (currentState == KidMotionState.BasicMotion)
        {
            ResetBasicMotion();
        }
    }

    private void FixedUpdate()
    {
        IsMoving = false;

        if (currentState == KidMotionState.GatheringFlower)
        {
            UpdateGatheringFlower();
            return;
        }

        UpdateBasicMotion();
    }

    private void UpdateBasicMotion()
    {
        targetFlower = FindClosestFlower();
        if (targetFlower != null &&
            Vector3.Distance(transform.position, targetFlower.position) <= flowerDetectionDistance)
        {
            currentState = KidMotionState.GatheringFlower;
            isSpinning = false;
            body.linearVelocity = Vector3.zero;
            UpdateGatheringFlower();
            return;
        }

        if (isSpinning)
        {
            UpdateSpin();
            return;
        }

        float targetX = centerPosition.x + direction * horizontalRange;
        float currentX = body.position.x;
        float nextX = Mathf.MoveTowards(currentX, targetX, movementSpeed * Time.fixedDeltaTime);
        Vector3 velocity = body.linearVelocity;
        velocity.x = (nextX - currentX) / Time.fixedDeltaTime;
        body.linearVelocity = velocity;

        IsMoving = !Mathf.Approximately(nextX, currentX);
        if (Mathf.Approximately(nextX, targetX))
        {
            velocity.x = 0f;
            body.linearVelocity = velocity;
            StartSpin();
            IsMoving = false;
        }
    }

    private void UpdateGatheringFlower()
    {
        if (!returningToOrigin &&
            (targetFlower == null || !targetFlower.gameObject.activeInHierarchy))
        {
            returningToOrigin = true;
        }

        Vector3 destination = returningToOrigin ? Vector3.zero : targetFlower.position;
        Vector3 currentHorizontalPosition = new Vector3(body.position.x, 0f, body.position.z);
        Vector3 targetHorizontalPosition = new Vector3(destination.x, 0f, destination.z);
        Vector3 nextHorizontalPosition = Vector3.MoveTowards(
            currentHorizontalPosition,
            targetHorizontalPosition,
            movementSpeed * Time.fixedDeltaTime);
        Vector3 velocity = body.linearVelocity;
        velocity.x = (nextHorizontalPosition.x - currentHorizontalPosition.x) / Time.fixedDeltaTime;
        velocity.z = (nextHorizontalPosition.z - currentHorizontalPosition.z) / Time.fixedDeltaTime;
        body.linearVelocity = velocity;

        IsMoving = (nextHorizontalPosition - currentHorizontalPosition).sqrMagnitude > 0f;
        if (!IsMoving && returningToOrigin)
        {
            targetFlower = null;
            returningToOrigin = false;
            centerPosition = new Vector3(0f, centerPosition.y, 0f);
            currentState = KidMotionState.BasicMotion;
            ResetBasicMotion();
        }
    }

    private Transform FindClosestFlower()
    {
        Transform closestFlower = null;
        float closestDistance = float.MaxValue;

        foreach (Transform candidate in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (!IsFlower(candidate.name))
            {
                continue;
            }

            Transform flower = candidate;
            while (flower.parent != null && IsFlower(flower.parent.name))
            {
                flower = flower.parent;
            }

            if (flower != candidate)
            {
                continue;
            }

            float distance = (flower.position - transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestFlower = flower;
            }
        }

        return closestFlower;
    }

    private static bool IsFlower(string objectName)
    {
        return string.Equals(objectName, "flower", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("flower(Clone)", StringComparison.OrdinalIgnoreCase);
    }

    public void SetState(KidMotionState newState)
    {
        if (currentState == newState)
        {
            return;
        }

        currentState = newState;
        isSpinning = false;
        IsMoving = false;
        if (newState == KidMotionState.GatheringFlower)
        {
            body.linearVelocity = Vector3.zero;
            targetFlower = FindClosestFlower();
            returningToOrigin = targetFlower == null;
        }
        else
        {
            targetFlower = null;
            returningToOrigin = false;
            body.MoveRotation(startingRotation);
        }

        if (currentState == KidMotionState.BasicMotion)
        {
            ResetBasicMotion();
        }
    }

    private void ResetBasicMotion()
    {
        body.position = centerPosition;
        body.linearVelocity = Vector3.zero;
        body.MoveRotation(startingRotation);
        direction = 1;
        isSpinning = false;
        spinElapsed = 0f;
        IsMoving = false;
    }

    private void StartSpin()
    {
        isSpinning = true;
        spinElapsed = 0f;
        spinStartingRotation = body.rotation;
    }

    private void UpdateSpin()
    {
        spinElapsed += Time.fixedDeltaTime;
        float duration = Mathf.Max(spinDuration, 0.01f);
        float progress = Mathf.Clamp01(spinElapsed / duration);
        body.MoveRotation(spinStartingRotation * Quaternion.AngleAxis(180f * progress, Vector3.up));

        if (progress >= 1f)
        {
            body.MoveRotation(spinStartingRotation * Quaternion.AngleAxis(180f, Vector3.up));
            direction *= -1;
            isSpinning = false;
        }
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0f, movementSpeed);
        horizontalRange = Mathf.Max(0.01f, horizontalRange);
        spinDuration = Mathf.Max(0.01f, spinDuration);
        flowerDetectionDistance = Mathf.Max(0f, flowerDetectionDistance);
    }
}
