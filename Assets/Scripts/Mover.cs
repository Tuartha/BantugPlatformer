using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private float speed = 2f;
    private int counter = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(transform.position, points[counter].position) < 0.1f)
        {
            counter++;
            if(counter >= points.Length)
            {
                counter = 0;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, points[counter].position, speed * Time.deltaTime);
    }
}
