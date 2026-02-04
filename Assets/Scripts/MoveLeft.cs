using UnityEngine;

public class MoveLeft : MonoBehaviour
{    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right * -2 * Time.deltaTime;
        Destroy(gameObject, 5);
    }
}