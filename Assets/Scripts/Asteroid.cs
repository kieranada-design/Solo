using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float asteroidSpeed = 3;  //This assigns a variable to set the asteroid speed
    Vector2 movementDir;    //A Vector2 variable to hold the direction of the asteroid
    Rigidbody2D rb;         //Reference to the asteroid's Rigidbody2D component
    float rotateSpeed;     //This is a float to hold the rotation speed
    public Vector3 asteroidDir; 
    public bool isAsteroidLarge; //a bool to hold if the asteroid is large or not


    void Start()
    {
        movementDir = asteroidDir; //Now we set the movementDir variable to the Vector3 asteroidDir value that gets its values from the AsteroidSpawner Script
        movementDir = movementDir.normalized; //I then normalize the variable so that the asteroids direction vector is 1 so it doesnt travel faster diagonally when given different values
        rb = GetComponent<Rigidbody2D>(); //Assigning the Rigidbody variable to the component on the object
        rb.linearVelocity = movementDir * asteroidSpeed; //Giving it a linear velocity based on its random direction and speed
        rotateSpeed = Random.Range(-50f, 50f); //I then set the rotation speed to a random value(either negative or positive so that it can be anticlockwise or clockwise)
        rb.angularVelocity = rotateSpeed; //I now set the angularvelocity of the rigidbody to that of the randomly generated rotation speed 
        Destroy(gameObject, 10); //Destroys the GameObject after 10 seconds(If the player hasnt shot it)
    }

}
