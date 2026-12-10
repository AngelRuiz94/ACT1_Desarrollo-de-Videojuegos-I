using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int points = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Shot"))
        {
            if (ScoreManager.scoreManager != null)
            {
                ScoreManager.scoreManager.AddScore(points);
            }
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            Debug.Log("PreTouch!");
            TwinBee player = other.GetComponent<TwinBee>();
            if (player != null)
            {
                Debug.Log("Touch!");
                player.TakeDamage();
            }
            Destroy(gameObject);
        }
    }
}
