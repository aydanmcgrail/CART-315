using UnityEngine;

public class ThirdPersonView : MonoBehaviour
{
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private float mouseLookSensitivity = 3f;
    [SerializeField] private float cameraYawLimit = 90f;

    private Transform cameraParent;
    private Vector3 cameraTargetOffset;
    private Quaternion cameraStartingLocalRotation;
    private float cameraYaw;

    private void Awake()
    {
        cameraParent = transform.parent;
        if (cameraParent == null)
        {
            Debug.LogWarning("ThirdPersonView requires the camera to be parented to the bee.", this);
            return;
        }

        if (cameraTarget == null)
        {
            cameraTarget = cameraParent.Find("BeeBody");
        }

        if (cameraTarget == null)
        {
            Debug.LogWarning("ThirdPersonView could not find BeeBody. Assign the camera target in the Inspector.", this);
            return;
        }

        cameraTargetOffset = transform.localPosition - cameraParent.InverseTransformPoint(cameraTarget.position);
        cameraStartingLocalRotation = transform.localRotation;
    }

    private void LateUpdate()
    {
        if (cameraParent == null || cameraTarget == null)
        {
            return;
        }

        cameraYaw = Mathf.Clamp(
            cameraYaw + Input.GetAxisRaw("Mouse X") * mouseLookSensitivity,
            -cameraYawLimit,
            cameraYawLimit);

        Quaternion yawRotation = Quaternion.AngleAxis(cameraYaw, Vector3.up);
        Vector3 targetPosition = cameraParent.InverseTransformPoint(cameraTarget.position);
        transform.localPosition = targetPosition + yawRotation * cameraTargetOffset;
        transform.localRotation = yawRotation * cameraStartingLocalRotation;
    }

    private void OnValidate()
    {
        mouseLookSensitivity = Mathf.Max(0f, mouseLookSensitivity);
        cameraYawLimit = Mathf.Clamp(cameraYawLimit, 0f, 180f);
    }
}
