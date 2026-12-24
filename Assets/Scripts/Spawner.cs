using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float interval = 2f;
    public float limitX = 7f;
    public float limitY = 3.5f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Vector3 pos = new Vector3(Random.Range(-limitX, limitX), Random.Range(-limitY, limitY), 0f);
            Instantiate(coinPrefab, pos, Quaternion.Euler(90, 0, 0));
        }
    }
}