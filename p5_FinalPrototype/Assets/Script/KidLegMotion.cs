using UnityEngine;

public class KidLegMotion : MonoBehaviour
{
    [SerializeField] private float legCycleSpeed = 4f;

    private const float LegBaseZ = -1.26f;
    private const float LegClosestZ = -0.39f;
    private const float LegFurthestZ = -1.65f;

    private KidMotion kidMotion;
    private Transform leftLeg;
    private Transform rightLeg;
    private Vector3 leftLegStartingPosition;
    private Vector3 rightLegStartingPosition;
    private float legCycle;
    private bool hasStartedWalking;

    private void Awake()
    {
        kidMotion = GetComponentInParent<KidMotion>();
        leftLeg = transform.Find("leftLeg");
        rightLeg = transform.Find("rightLeg");

        if (kidMotion == null)
        {
            Debug.LogError("KidLegMotion requires a KidMotion component on a parent object.", this);
        }

        if (leftLeg == null || rightLeg == null)
        {
            Debug.LogError("KidLegMotion requires child transforms named leftLeg and rightLeg.", this);
            return;
        }

        leftLegStartingPosition = leftLeg.localPosition;
        rightLegStartingPosition = rightLeg.localPosition;
        ResetLegPositions();
    }

    private void Update()
    {
        if (leftLeg == null || rightLeg == null)
        {
            return;
        }

        if (kidMotion == null || !kidMotion.IsMoving)
        {
            hasStartedWalking = false;
            ResetLegPositions();
            return;
        }

        if (!hasStartedWalking)
        {
            hasStartedWalking = true;
            ResetLegPositions();
            return;
        }

        legCycle += Time.deltaTime * legCycleSpeed;
        float swing = (Mathf.Sin(legCycle * Mathf.PI * 2f) + 1f) * 0.5f;

        Vector3 leftPosition = leftLegStartingPosition;
        leftPosition.z = Mathf.Lerp(LegFurthestZ, LegClosestZ, swing);
        leftLeg.localPosition = leftPosition;

        Vector3 rightPosition = rightLegStartingPosition;
        rightPosition.z = Mathf.Lerp(LegFurthestZ, LegClosestZ, 1f - swing);
        rightLeg.localPosition = rightPosition;
    }

    private void ResetLegPositions()
    {
        if (leftLeg != null && rightLeg != null)
        {
            Vector3 leftPosition = leftLegStartingPosition;
            leftPosition.z = LegBaseZ;
            leftLeg.localPosition = leftPosition;

            Vector3 rightPosition = rightLegStartingPosition;
            rightPosition.z = LegBaseZ;
            rightLeg.localPosition = rightPosition;
        }
    }

    private void OnValidate()
    {
        legCycleSpeed = Mathf.Max(0f, legCycleSpeed);
    }
}
