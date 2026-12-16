using UnityEngine;

// Place on a collectible seal with a trigger Collider2D.
[RequireComponent(typeof(Collider2D))]
public class WorldSeal2D : MonoBehaviour
{
    [Min(1)] public int sealValue = 1;
    public AudioClip collectSound;
    bool collected;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;
        WorldProgress2D.AddSeal(sealValue);

        if (collectSound)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

        Destroy(gameObject);
    }
}
