using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projectileSpeed = 10; //This variable stores the speed of the projectile
    public Vector3 direction; //This variable stores the direction of the projectile
    Rigidbody2D rb;  //This is a reference to a Rigidbody2D
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();//This finds the RigidBody on the game aobject and assigns it to the variable i made
        rb.linearVelocity = new Vector2(direction.x,direction.y) * projectileSpeed; //Giving the projectile velocity by converting it into a Vector2 and multiplying it by its speed
        
    }

}
