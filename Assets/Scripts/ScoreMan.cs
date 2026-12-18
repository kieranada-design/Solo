using UnityEngine;
using TMPro;

public class ScoreMan : MonoBehaviour
{
    int score = 0; //Sets an integer to zero
    public TextMeshProUGUI scoreText;

    public void AddScore(int points) //Fucntion takes in a int called points that we add to in the projectile script
    {
        score += points; //i then add the points to score
        Debug.Log(score);
        scoreText.text = "Score: "+ score;
    }
}
