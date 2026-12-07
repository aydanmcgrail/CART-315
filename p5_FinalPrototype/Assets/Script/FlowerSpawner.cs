using System.Collections;
using UnityEngine;

public class FlowerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject flowerTemplate;
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private float spawnIntervalSeconds = 7f;
    [SerializeField] private float spawnHeight = -1.1f;
    [SerializeField] private float scaleInDuration = 1f;
    [SerializeField] private float flowerLifetime = 12f;
    [SerializeField] private float shrinkDuration = 1f;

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
            $"FlowerSpawner ready on {name}. Base flower height: {flowerTemplate.transform.position.y}. Spawn height: {spawnHeight}. A flower will spawn every {spawnIntervalSeconds} seconds.",
            this);

        InvokeRepeating(nameof(SpawnFlower), spawnIntervalSeconds, spawnIntervalSeconds);
    }

    public void SpawnFlower()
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

        CreateFlower(spawnPosition);
    }

    public void SpawnFlowerAt(Vector3 position)
    {
        if (flowerTemplate == null)
        {
            Debug.LogError("FlowerSpawner requires a flower template.", this);
            return;
        }

        position.y = spawnHeight;
        CreateFlower(position);
    }

    private void CreateFlower(Vector3 spawnPosition)
    {
        GameObject flower = Instantiate(
            flowerTemplate,
            spawnPosition,
            flowerTemplate.transform.rotation);
        flower.name = "Flower(Clone)";
        SetFlowerBodiesKinematic(flower);

        Vector3 targetScale = flower.transform.localScale;
        flower.transform.localScale = Vector3.zero;
        StartCoroutine(ScaleInAndExpire(flower.transform, targetScale));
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
            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            body.isKinematic = true;
        }
    }

    private IEnumerator ScaleInAndExpire(Transform flower, Vector3 targetScale)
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

        yield return new WaitForSeconds(Mathf.Max(0f, flowerLifetime));

        if (flower == null)
        {
            yield break;
        }

        Vector3 startingScale = flower.localScale;
        duration = Mathf.Max(0.01f, shrinkDuration);
        elapsed = 0f;
        while (elapsed < duration)
        {
            if (flower == null)
            {
                yield break;
            }

            elapsed += Time.deltaTime;
            flower.localScale = Vector3.Lerp(startingScale, Vector3.zero, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        if (flower != null)
        {
            Destroy(flower.gameObject);
        }
    }

    private void OnValidate()
    {
        spawnHeight = -Mathf.Abs(spawnHeight);
        spawnIntervalSeconds = Mathf.Max(0.1f, spawnIntervalSeconds);
        scaleInDuration = Mathf.Max(0.01f, scaleInDuration);
        flowerLifetime = Mathf.Max(0f, flowerLifetime);
        shrinkDuration = Mathf.Max(0.01f, shrinkDuration);
    }
}
