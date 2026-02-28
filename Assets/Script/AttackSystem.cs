using UnityEngine;

public class AttackSystem : MonoBehaviour
{
    public Animator animator;

    public GameObject rockPrefab;

    public Transform spawner;

    public AudioSource throwSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ThrowRock()
    {
        if (InventoryManager.instance.itemCount > 0)
        {
            animator.SetBool("Throw", true);
            InventoryManager.instance.UseItem();
            // Instantiate(rockPrefab, spawner.position, spawner.rotation);
        }
    }

    public void SpawnRock()
    {
        throwSound.Play();
        GameObject thrownRock = Instantiate(rockPrefab, spawner.position, spawner.rotation);
        Rigidbody rockRb = thrownRock.GetComponent<Rigidbody>();
        rockRb.AddForce(spawner.forward * 500f);
    }

    public void OnAnimationEnd()
    {
        animator.SetBool("Throw", false);
    }
}
