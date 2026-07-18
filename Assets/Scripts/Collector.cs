using UnityEngine;
using UnityEngine.UI;

public class Collector : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    private int score = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Fruit"))
        {
            score++;
            Debug.Log("Score: " + score);
            scoreText.text = "Bananas: " + score;
            Destroy(other.gameObject);
        }
        
    }

}
