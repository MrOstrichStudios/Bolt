using UnityEngine;
using UnityEngine.InputSystem;

public class Fire : MonoBehaviour
{
    public GameObject BulletObj;
    public Transform Shoot;
    public float bulletSpeed = 20f;
    public AudioSource fireAudioSource;
    public AudioClip goatedFireSFX;

    public void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            PhewPhew();
        }
    }

    public void PhewPhew()
    {
        if (BulletObj == null || Shoot == null)
        {
            return;
        }
        GameObject clone = Instantiate(BulletObj, Shoot.position, Shoot.rotation);

        if (!clone.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb = clone.AddComponent<Rigidbody>();
        }

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.linearVelocity = Shoot.forward * bulletSpeed;

        if (fireAudioSource != null && goatedFireSFX != null)
        {
            fireAudioSource.PlayOneShot(goatedFireSFX);
        }

        Destroy(clone, 1f);
    }
}
