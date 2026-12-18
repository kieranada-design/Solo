using UnityEngine;
using TMPro;

public class ScoreMan : MonoBehaviour
{
    int score = 0; //Sets an integer to zero
    public TextMeshProUGUI scoreText;  //References to assign the text
    public TextMeshProUGUI finalScoreText;

    public void AddScore(int points) //Fucntion takes in a int called points that we add to in the projectile script
    {
        score += points; //i then add the points to score
        
        scoreText.text = "Score: "+ score; //This displays the text in the top left while the player is playing
        finalScoreText.text = "Final Score:" + score; //This displays in the end when the playert has died
    }
}
