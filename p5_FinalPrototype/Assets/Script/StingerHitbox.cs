using UnityEngine;

public class StingerHitbox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        KidMotion kid = other.GetComponentInParent<KidMotion>();
        if (kid != null)
        {
            kid.ShootTears();
        }
    }
}
