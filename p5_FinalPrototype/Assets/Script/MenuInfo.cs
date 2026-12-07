using UnityEngine;

public class MenuInfo : MonoBehaviour
{
    [SerializeField] private GameObject imageToShow;

    private void Start()
    {
        if (imageToShow == null)
        {
            Debug.LogError($"MenuInfo on {name} requires an image reference.", this);
            enabled = false;
            return;
        }

        imageToShow.SetActive(false);
    }

    private void Update()
    {
        imageToShow.SetActive(Input.GetKey(KeyCode.R));
    }
}
