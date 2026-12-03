using System.Collections;
using UnityEngine;

public class FlowerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject flowerTemplate;
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private float spawnHeight = -1.1f;
    [SerializeField] private float scaleInDuration = 1f;
//asa/
    private void Start()
    {
        spawnHeight = -Mathf.Abs(spawnHeight);

        if (flowerTemplate == null || spawnArea == null)
        {
            Debug.LogError(
                $"FlowerSpawner on {name} is missing its flower template or spawn area.",
                this);
            return;
        }

        Vector3 basePosition = flowerTemplate.transform.position;
        basePosition.y = spawnHeight;
        flowerTemplate.transform.position = basePosition;
        SetFlowerBodiesKinematic(flowerTemplate);
        Debug.Log(
            $"FlowerSpawner ready on {name}. Base flower height: {flowerTemplate.transform.position.y}. Spawn height: {spawnHeight}. Right-click the Game view to spawn a flower.",
            this);
    }


    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("FlowerSpawner detected a right-click.", this);
            SpawnFlower();
        }
    }

    private void SpawnFlower()
    {
        if (flowerTemplate == null || spawnArea == null)
        {
            Debug.LogError("FlowerSpawner requires a flower template and a spawn area.", this);
            return;
        }

        Bounds bounds = spawnArea.bounds;
        Vector3 spawnPosition = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            spawnHeight,
            Random.Range(bounds.min.z, bounds.max.z));

        GameObject flower = Instantiate(
            flowerTemplate,
            spawnPosition,
            flowerTemplate.transform.rotation);
        flower.name = "Flower(Clone)";
        SetFlowerBodiesKinematic(flower);

        Vector3 targetScale = flower.transform.localScale;
        flower.transform.localScale = Vector3.zero;
        StartCoroutine(ScaleIn(flower.transform, targetScale));
        Debug.Log($"Spawned {flower.name} at {spawnPosition}.", flower);
    }

    private static void SetFlowerBodiesKinematic(GameObject flower)
    {
        if (flower == null)
        {
            return;
        }

        foreach (Rigidbody body in flower.GetComponentsInChildren<Rigidbody>(true))
        {
            body.useGravity = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }
    }

    private IEnumerator ScaleIn(Transform flower, Vector3 targetScale)
    {
        float duration = Mathf.Max(0.01f, scaleInDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (flower == null)
            {
                yield break;
            }

            elapsed += Time.deltaTime;
            flower.localScale = Vector3.Lerp(Vector3.zero, targetScale, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        if (flower != null)
        {
            flower.localScale = targetScale;
        }
    }

    private void OnValidate()
    {
        spawnHeight = -Mathf.Abs(spawnHeight);
        scaleInDuration = Mathf.Max(0.01f, scaleInDuration);
    }
}
