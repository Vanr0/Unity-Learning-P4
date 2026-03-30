using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 3;

    private Rigidbody enemyRigidBody;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRigidBody = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        MoveTowardsPlayer();
        DestroyItself();
    }

    void MoveTowardsPlayer()
    {
        Vector3 deltaVector = player.transform.position - transform.position;
        enemyRigidBody.AddForce(deltaVector.normalized * speed);
    }

    void DestroyItself()
    {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }
}
