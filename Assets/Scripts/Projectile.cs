using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projectileSpeed = 10; //This variable stores the speed of the projectile
    public Vector3 direction; //This variable stores the direction of the projectile supplied by the player script
    Rigidbody2D rb;  //This is a reference to a Rigidbody2D
    public GameObject mediumAsteroid; //This GameObject will hold the prefab for the smaller asteroids
    GameObject shotAsteroid1;  //These 2 will hold the 2 split asteroids once the large ones have been shot
    GameObject shotAsteroid2;
    ScoreMan  scoremanager;  //Reference to store the Score manager script
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();//Gets the Rigidbody2D component attached to this GameObject
        rb.linearVelocity = new Vector2(direction.x,direction.y) * projectileSpeed; //Giving the projectile velocity by converting it into a Vector2 and using its direction multiplied by its speed
        Destroy(gameObject,3); //Destroys the GameObject after 3 seconds
        scoremanager = FindAnyObjectByType<ScoreMan>(); //Finding the Score manager script and assigning a reference to it
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Asteroid") //I now use a OnCollisionEnter2D function to detect collisions between projectiles and asteroids by making it compare the tag "Asteroid" whenever it collides
                                                   //with something
        {
            if (collision.gameObject.GetComponent<Asteroid>().isAsteroidLarge == true)  //I now use an If statement to see if what the projectile has hit is a large asteroid or not
            {
                Destroy(collision.gameObject);  //Destoys the collided asteroids with true for isAsteroidLarge
                shotAsteroid1 = Instantiate(mediumAsteroid, collision.gameObject.transform.position + new Vector3(Random.insideUnitCircle.x, Random.insideUnitCircle.y, 0), collision.gameObject.transform.rotation);  //If the asteroid is large it will instantiate 2 new smaller asteroids that will spawn the medium
                shotAsteroid2 = Instantiate(mediumAsteroid, collision.gameObject.transform.position + new Vector3(Random.insideUnitCircle.x, Random.insideUnitCircle.y, 0), collision.gameObject.transform.rotation);//Asteroid i assigned, Giving it a random X and Y coordinate inside a circle with a radius of 1 for its position(I want this randomised so they dont spawn on top of one another) and its rotation
                shotAsteroid1.GetComponent<Asteroid>().asteroidDir = Random.insideUnitCircle.normalized; //Since i dont want the 2 smaller asteroids to be travelling in the same direction i access the asteroid script to assign new directions
                shotAsteroid2.GetComponent<Asteroid>().asteroidDir = Random.insideUnitCircle.normalized; //Variable from it, I then make the vector Random.insideUnitCircle returned to asteroidDir to it to give it a random point of a circle with a radius of 1, sending it in a random direction Finally i normalize it so it gives it a vector of 1 making sure it doesnt travel faster dependant on direction
                scoremanager.AddScore(20); //Calls to the AddScore function in the score manager script and adds 20 if a large asteroid is destroyed
                Destroy(gameObject); //Destroys the projectile itself once it hits a asteroid
            }
            else
            {
                Destroy(collision.gameObject);  //This will destroy any asteroids that harbour false for isAsteroidLarge
                Destroy(gameObject);
                scoremanager.AddScore(10); //Adds 10 to the players points if a small asteroid is hit
            }
        }
    }
}
