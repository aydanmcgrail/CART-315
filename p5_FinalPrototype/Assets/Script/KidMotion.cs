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
    [SerializeField] private BoxCollider movementBounds;
    [SerializeField] private float minDirectionChangeInterval = 2f;
    [SerializeField] private float maxDirectionChangeInterval = 5f;
    [SerializeField] private float flowerDetectionDistance = 8f;

    private Rigidbody body;
    private BoxCollider bodyCollider;
    private Vector3 centerPosition;
    private Quaternion startingRotation;
    private Transform targetFlower;
    private Vector3 walkDirection;
    private float directionChangeTimer;
    private float nextDirectionChangeTime;

    public KidMotionState CurrentState => currentState;
    public bool IsMoving { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<BoxCollider>();
        body.useGravity = true;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        centerPosition = transform.position;
        startingRotation = body.rotation;
        walkDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        if (walkDirection.sqrMagnitude < 0.001f)
        {
            walkDirection = Vector3.forward;
        }

        if (movementBounds == null)
        {
            GameObject floor = GameObject.Find("Cube");
            if (floor != null)
            {
                movementBounds = floor.GetComponent<BoxCollider>();
            }

            if (movementBounds == null)
            {
                Debug.LogError("KidMotion could not find a BoxCollider on the GameObject named Cube. Assign the floor collider to Movement Bounds.", this);
            }
        }

        ScheduleNextDirectionChange();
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

        if (movementBounds == null)
        {
            body.linearVelocity = Vector3.zero;
            return;
        }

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
            body.linearVelocity = Vector3.zero;
            UpdateGatheringFlower();
            return;
        }

        directionChangeTimer += Time.fixedDeltaTime;
        if (directionChangeTimer >= nextDirectionChangeTime)
        {
            ChooseRandomDirection();
            ScheduleNextDirectionChange();
        }

        ClampToMovementBounds();
        if (WouldLeaveMovementBounds(body.position + walkDirection * movementSpeed * Time.fixedDeltaTime))
        {
            ChooseDirectionTowardInterior();
        }

        Vector3 velocity = body.linearVelocity;
        velocity.x = walkDirection.x * movementSpeed;
        velocity.z = walkDirection.z * movementSpeed;
        body.linearVelocity = velocity;
        body.MoveRotation(Quaternion.LookRotation(walkDirection, Vector3.up));
        IsMoving = movementSpeed > 0f;
    }

    private void UpdateGatheringFlower()
    {
        if (targetFlower == null || !targetFlower.gameObject.activeInHierarchy)
        {
            ResumeBasicMotion();
            return;
        }

        if (HasReachedFlower(targetFlower))
        {
            targetFlower.gameObject.SetActive(false);
            ResumeBasicMotion();
            return;
        }

        Vector3 currentHorizontalPosition = new Vector3(body.position.x, 0f, body.position.z);
        Vector3 targetHorizontalPosition = new Vector3(targetFlower.position.x, 0f, targetFlower.position.z);
        targetHorizontalPosition = ClampHorizontalPositionToMovementBounds(targetHorizontalPosition);
        Vector3 nextHorizontalPosition = Vector3.MoveTowards(
            currentHorizontalPosition,
            targetHorizontalPosition,
            movementSpeed * Time.fixedDeltaTime);
        nextHorizontalPosition = ClampHorizontalPositionToMovementBounds(nextHorizontalPosition);
        Vector3 movementDirection = nextHorizontalPosition - currentHorizontalPosition;
        if (movementDirection.sqrMagnitude > 0.0001f)
        {
            body.MoveRotation(Quaternion.LookRotation(movementDirection, Vector3.up));
        }

        Vector3 bodyPosition = body.position;
        bodyPosition.x = nextHorizontalPosition.x;
        bodyPosition.z = nextHorizontalPosition.z;
        body.position = bodyPosition;
        Vector3 velocity = body.linearVelocity;
        velocity.x = (nextHorizontalPosition.x - currentHorizontalPosition.x) / Time.fixedDeltaTime;
        velocity.z = (nextHorizontalPosition.z - currentHorizontalPosition.z) / Time.fixedDeltaTime;
        body.linearVelocity = velocity;

        IsMoving = movementDirection.sqrMagnitude > 0f;
    }

    private void ResumeBasicMotion()
    {
        targetFlower = null;
        body.linearVelocity = Vector3.zero;
        currentState = KidMotionState.BasicMotion;
        ChooseRandomDirection();
        ScheduleNextDirectionChange();
        IsMoving = false;
    }

    private bool HasReachedFlower(Transform flower)
    {
        Bounds kidBounds = bodyCollider.bounds;
        Renderer[] flowerRenderers = flower.GetComponentsInChildren<Renderer>();

        foreach (Renderer flowerRenderer in flowerRenderers)
        {
            Bounds flowerBounds = flowerRenderer.bounds;
            float gapX = Mathf.Max(
                flowerBounds.min.x - kidBounds.max.x,
                kidBounds.min.x - flowerBounds.max.x,
                0f);
            float gapZ = Mathf.Max(
                flowerBounds.min.z - kidBounds.max.z,
                kidBounds.min.z - flowerBounds.max.z,
                0f);

            if (gapX * gapX + gapZ * gapZ <= 0.01f)
            {
                return true;
            }
        }

        return false;
    }

    private void ClampToMovementBounds()
    {
        Vector3 position = body.position;
        Vector3 clampedPosition = ClampWorldPositionToMovementBounds(position);
        if (clampedPosition != position)
        {
            body.position = clampedPosition;
        }
    }

    private Vector3 ClampWorldPositionToMovementBounds(Vector3 position)
    {
        Bounds bounds = movementBounds.bounds;
        float footprintRadius = GetHorizontalFootprintRadius();
        position.x = Mathf.Clamp(position.x, bounds.min.x + footprintRadius, bounds.max.x - footprintRadius);
        position.z = Mathf.Clamp(position.z, bounds.min.z + footprintRadius, bounds.max.z - footprintRadius);
        return position;
    }

    private Vector3 ClampHorizontalPositionToMovementBounds(Vector3 position)
    {
        Vector3 worldPosition = new Vector3(position.x, body.position.y, position.z);
        worldPosition = ClampWorldPositionToMovementBounds(worldPosition);
        return new Vector3(worldPosition.x, 0f, worldPosition.z);
    }

    private bool WouldLeaveMovementBounds(Vector3 position)
    {
        Bounds bounds = movementBounds.bounds;
        float footprintRadius = GetHorizontalFootprintRadius();
        return position.x < bounds.min.x + footprintRadius ||
            position.x > bounds.max.x - footprintRadius ||
            position.z < bounds.min.z + footprintRadius ||
            position.z > bounds.max.z - footprintRadius;
    }

    private float GetHorizontalFootprintRadius()
    {
        Bounds colliderBounds = bodyCollider.bounds;
        Vector3 centerOffset = colliderBounds.center - body.position;
        Vector3 extents = colliderBounds.extents;
        float halfWidth = Mathf.Abs(centerOffset.x) + extents.x;
        float halfDepth = Mathf.Abs(centerOffset.z) + extents.z;
        return Mathf.Sqrt(halfWidth * halfWidth + halfDepth * halfDepth);
    }

    private void ChooseRandomDirection()
    {
        float angle = UnityEngine.Random.Range(0f, 360f);
        walkDirection = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
        directionChangeTimer = 0f;
    }

    private void ChooseDirectionTowardInterior()
    {
        Bounds bounds = movementBounds.bounds;
        Vector3 towardCenter = Vector3.ProjectOnPlane(bounds.center - body.position, Vector3.up).normalized;
        if (towardCenter.sqrMagnitude < 0.001f)
        {
            ChooseRandomDirection();
            return;
        }

        float angle = UnityEngine.Random.Range(-90f, 90f);
        walkDirection = Quaternion.Euler(0f, angle, 0f) * towardCenter;
    }

    private void ScheduleNextDirectionChange()
    {
        nextDirectionChangeTime = UnityEngine.Random.Range(
            minDirectionChangeInterval,
            maxDirectionChangeInterval);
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
        IsMoving = false;
        if (newState == KidMotionState.GatheringFlower)
        {
            body.linearVelocity = Vector3.zero;
            targetFlower = FindClosestFlower();
            if (targetFlower == null)
            {
                ResumeBasicMotion();
                return;
            }
        }
        else
        {
            targetFlower = null;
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
        walkDirection = Vector3.ProjectOnPlane(startingRotation * Vector3.forward, Vector3.up).normalized;
        if (walkDirection.sqrMagnitude < 0.001f)
        {
            walkDirection = Vector3.forward;
        }
        ScheduleNextDirectionChange();
        directionChangeTimer = 0f;
        IsMoving = false;
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0f, movementSpeed);
        minDirectionChangeInterval = Mathf.Max(0.1f, minDirectionChangeInterval);
        maxDirectionChangeInterval = Mathf.Max(minDirectionChangeInterval, maxDirectionChangeInterval);
        flowerDetectionDistance = Mathf.Max(0f, flowerDetectionDistance);
    }
}
