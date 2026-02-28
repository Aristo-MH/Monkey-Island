using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Animator animator;

    public float speed;

    public float disappearingTime;

    bool isHit = false;

    public CharacterController controller;

    public AudioSource hitSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isHit)
        {
            // transform.Translate(Vector3.forward * speed * Time.deltaTime);
            // rb.MovePosition(transform.position + transform.forward * speed * Time.deltaTime);
            Vector3 move = Vector3.forward * speed * Time.deltaTime;
            controller.Move(move);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Rock"))
        {
            hitSound.Play();
            isHit = true;
            ScoreManager.instance.UpdateEnemyCount();
            animator.SetBool("Hit", true);
            Destroy(gameObject, disappearingTime);
        }
    }
}
