using UnityEngine;

public class AINgejar : MonoBehaviour
{
    public Transform player;

    public Animator animator;

    public float speed = 5f;

    public float radius;

    public float range;

    public LayerMask playerLayer;

    bool isAttacking = false;

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            player = collision.gameObject.transform;
            animator.SetBool("isChasing", true);
            Debug.Log("Ngejar");
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            player = null;
            animator.SetBool("isChasing", false);
            Debug.Log("Berhenti Ngejar");
        }
    }

    void CanAttack()
    {
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, radius, transform.forward, range, playerLayer);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject.tag == "Player" && !isAttacking)
            {
                Debug.Log("Serang");
                animator.SetBool("isAttacking", true);
                isAttacking = true;
            }
            else
            {
                StopAttack();
            }
        }
    }

    public void StopAttack()
    {
        Debug.Log("Berhenti Serang");
        animator.SetBool("isAttacking", false);
        isAttacking = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
            transform.LookAt(player);
            CanAttack();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.DrawRay(transform.position, transform.forward * range);
    }

    public void Attack()
    {
        if (player != null)
        {
            HealthManager.instance.TakeDamage(10);
        }
    }
}
