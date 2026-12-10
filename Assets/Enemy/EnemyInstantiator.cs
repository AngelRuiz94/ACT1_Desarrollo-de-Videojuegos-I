using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] float timeBetweenEnemySpawn = 3f;

    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(timeBetweenEnemySpawn);
            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);
            Vector3 instantiationPosition = new Vector3(randX, randY);
            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
        }
    }
}
