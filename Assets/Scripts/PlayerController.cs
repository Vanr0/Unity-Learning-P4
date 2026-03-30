using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    public bool hasPowerUp = false;
    public Transform focalPointTransform;
    public GameObject powerUpIndicator;
    private Rigidbody rigidBody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");

        rigidBody.AddForce(focalPointTransform.forward * speed * verticalInput);
        powerUpIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject colliderGameObject = other.gameObject;

        if (colliderGameObject.CompareTag("PowerUp"))
        {
            Destroy(colliderGameObject);
            hasPowerUp = true;

            powerUpIndicator.SetActive(true);
            StartCoroutine(PowerUpCountdownRoutine());
        }
    }

    IEnumerator PowerUpCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        hasPowerUp = false;
        powerUpIndicator.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        GameObject colliderGameObject = collision.gameObject;
        Rigidbody colliderRigidBody = colliderGameObject.GetComponent<Rigidbody>();

        if (colliderGameObject.CompareTag("Enemy") && hasPowerUp)
        {
            Vector3 awayFromPlayer = colliderGameObject.transform.position - transform.position;
            colliderRigidBody.AddForce(awayFromPlayer * 150, ForceMode.Impulse);
        }
    }
}
