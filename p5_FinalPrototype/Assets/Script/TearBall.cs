using UnityEngine;

public class TearBall : MonoBehaviour
{
    private const float FlowerSpawnChance = 0.5f;

    private bool hasSpawnedFlower;

    public bool TryRegisterGroundHit()
    {
        if (hasSpawnedFlower)
        {
            return false;
        }

        hasSpawnedFlower = true;
        return true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        FlowerSpawner flowerSpawner = collision.collider.GetComponentInParent<FlowerSpawner>();
        if (flowerSpawner == null)
        {
            Debug.Log($"TearBall clone {name} collided with {collision.collider.name}, which has no FlowerSpawner.");
            return;
        }

        if (!TryRegisterGroundHit())
        {
            return;
        }

        Vector3 impactPosition = transform.position;
        if (Random.value < FlowerSpawnChance)
        {
            flowerSpawner.SpawnFlowerAt(impactPosition);
        }

        Debug.Log($"TearBall clone {name} disappeared after hitting the floor at X={impactPosition.x:F2}, Y={impactPosition.y:F2}, Z={impactPosition.z:F2}.");
        Destroy(gameObject);
    }
}
