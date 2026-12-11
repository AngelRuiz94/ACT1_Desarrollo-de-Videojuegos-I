using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private int points = 100; 
    [SerializeField] private bool isDestructible = true; 
    [SerializeField] private Sprite[] randomSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);

        if (randomSprites != null && randomSprites.Length > 0)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = randomSprites[Random.Range(0, randomSprites.Length)];
            }
        }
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
            if (isDestructible)
            {
                if (ScoreManager.scoreManager != null)
                {
                    ScoreManager.scoreManager.AddScore(points);
                }
                Destroy(gameObject);
            }
            Destroy(other.gameObject);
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
