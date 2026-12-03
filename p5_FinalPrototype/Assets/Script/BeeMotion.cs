using UnityEngine;

public class BeeMotion : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float movementSmoothTime = 0.15f;
    [SerializeField] private float turnSmoothTime = 0.15f;
    [SerializeField] private Camera followCamera;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 3.5f, -8f);
    [SerializeField] private float cameraLookAtHeight = 1f;
    [SerializeField] private float cameraSmoothTime = 0.15f;

    private Vector3 smoothedMovement;
    private Vector3 movementVelocity;
    private Vector3 cameraPositionVelocity;
    private float turnVelocity;
    private Vector3 startingEulerAngles;
    private float startingZRotation;

    private void Awake()
    {
        startingEulerAngles = transform.eulerAngles;
        startingZRotation = startingEulerAngles.z;

        if (followCamera == null)
        {
            followCamera = Camera.main;
        }

        if (followCamera == null)
        {
            Debug.LogWarning("BeeMotion could not find a camera to follow. Assign one in the Inspector or tag it MainCamera.", this);
            return;
        }

        PositionCameraImmediately();
    }

    private void Update()
    {
        UpdateMovement();
        UpdateFacing();
    }

    private void LateUpdate()
    {
        if (followCamera == null)
        {
            return;
        }

        Vector3 lookAtPosition = transform.position + Vector3.up * cameraLookAtHeight;
        Vector3 targetPosition = transform.position + cameraOffset;
        followCamera.transform.position = Vector3.SmoothDamp(
            followCamera.transform.position,
            targetPosition,
            ref cameraPositionVelocity,
            Mathf.Max(0.01f, cameraSmoothTime));
        followCamera.transform.LookAt(lookAtPosition);
    }

    private void PositionCameraImmediately()
    {
        followCamera.transform.position = transform.position + cameraOffset;
        followCamera.transform.LookAt(transform.position + Vector3.up * cameraLookAtHeight);
    }

    private void UpdateMovement()
    {
        Vector3 input = Vector3.zero;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            input.z += 1f;
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            input.z -= 1f;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            input.x -= 1f;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            input.x += 1f;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            input.y += 1f;
        }

        input = Vector3.ClampMagnitude(input, 1f) * movementSpeed;
        smoothedMovement = Vector3.SmoothDamp(
            smoothedMovement,
            input,
            ref movementVelocity,
            Mathf.Max(0.01f, movementSmoothTime));
        transform.position += smoothedMovement * Time.deltaTime;
    }

    private void UpdateFacing()
    {
        float targetZRotation = startingZRotation + (Input.GetMouseButton(0) ? 180f : 0f);
        float currentZRotation = transform.eulerAngles.z;
        float smoothedZRotation = Mathf.SmoothDampAngle(
            currentZRotation,
            targetZRotation,
            ref turnVelocity,
            Mathf.Max(0.01f, turnSmoothTime));

        transform.rotation = Quaternion.Euler(
            startingEulerAngles.x,
            startingEulerAngles.y,
            smoothedZRotation);
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0f, movementSpeed);
        movementSmoothTime = Mathf.Max(0.01f, movementSmoothTime);
        turnSmoothTime = Mathf.Max(0.01f, turnSmoothTime);
        cameraSmoothTime = Mathf.Max(0.01f, cameraSmoothTime);
    }
}
