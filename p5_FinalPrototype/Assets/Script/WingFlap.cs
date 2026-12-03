using UnityEngine;

public class WingFlap : MonoBehaviour
{
    [SerializeField] private Transform leftWing;
    [SerializeField] private Transform rightWing;
    [SerializeField] private float baseXRotation = -58.721f;
    [SerializeField] private float flapXRotation = 25f;
    [SerializeField] private float flapSpeed = 8f;

    private Vector2 leftStartingAngles;
    private Vector2 rightStartingAngles;

    private void Awake()
    {
        if (leftWing == null)
        {
            leftWing = FindWing("leftWing");
        }

        if (rightWing == null)
        {
            rightWing = FindWing("rightWing");
        }

        if (leftWing != null)
        {
            Vector3 angles = leftWing.localEulerAngles;
            leftStartingAngles = new Vector2(angles.y, angles.z);
        }
        else
        {
            Debug.LogWarning("WingFlap requires the left wing Transform to be assigned.", this);
        }

        if (rightWing != null)
        {
            Vector3 angles = rightWing.localEulerAngles;
            rightStartingAngles = new Vector2(angles.y, angles.z);
        }
        else
        {
            Debug.LogWarning("WingFlap requires the right wing Transform to be assigned.", this);
        }
    }

    private Transform FindWing(string wingName)
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (string.Equals(child.name, wingName, System.StringComparison.OrdinalIgnoreCase))
            {
                return child;
            }
        }

        return null;
    }

    private void Update()
    {
        float flapAmount = (Mathf.Sin(Time.time * flapSpeed) + 1f) * 0.5f;
        float flapAngle = Mathf.Lerp(baseXRotation, flapXRotation, flapAmount);

        if (leftWing != null)
        {
            leftWing.localRotation = Quaternion.Euler(
                flapAngle,
                leftStartingAngles.x,
                leftStartingAngles.y);
        }

        if (rightWing != null)
        {
            rightWing.localRotation = Quaternion.Euler(
                flapAngle,
                rightStartingAngles.x,
                rightStartingAngles.y);
        }
    }

    private void OnValidate()
    {
        flapSpeed = Mathf.Max(0f, flapSpeed);
    }
}
