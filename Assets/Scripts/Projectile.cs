using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projectileSpeed = 10; //This variable stores the speed of the projectile
    public Vector3 direction; //This variable stores the direction of the projectile
    Rigidbody2D rb;  //This is a reference to a Rigidbody2D
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();//This finds the RigidBody on the game aobject and assigns it to the variable i made
        rb.linearVelocity = new Vector2(direction.x,direction.y) * projectileSpeed; //Giving the projectile velocity by converting it into a Vector2 and using its direction multiplied by its speed
        Destroy(gameObject,3); //Destroys the GameObject after 3 seconds
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Asteroid") //I now use a OnCollisionEnter2D function to detect collisions between projectiles and asteroids by making it compare the tag "Asteroid" whenever it collides
                                                   //with something
        {
            Destroy(gameObject);              //If it does have this tag it will destroy both the projectile itself and the collided game object 
            Destroy(collision.gameObject);
        }
    }
}
