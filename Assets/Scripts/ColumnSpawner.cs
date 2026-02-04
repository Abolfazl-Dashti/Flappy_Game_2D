using UnityEngine;

public class ColumnSpawner : MonoBehaviour
{
    public GameObject columnPrefab;
    public float minY, maxY;
    float timer;
    public float maxTime;
    // Start is called before the first frame update
    void Start()
    {
        SpawnColumn();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= maxTime)
        {
            SpawnColumn();
            timer = 0;
        }
    }

    void SpawnColumn()
    {
        float randYPos = Random.Range(minY, maxY);
        GameObject newObject = Instantiate(columnPrefab);
        newObject.transform.position = new Vector2(transform.position.x, randYPos);
    }
}
