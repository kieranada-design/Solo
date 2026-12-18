using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 10; //Sets the speed of movement 
    public GameObject projectile; //Variable to hold the projectile prefab
    Vector3 direction;  //A vector3 to hold the players direction
    public GameObject explosion; //A game object to hold the expolsion animation prefab
    public AudioSource exploSound; //Reference to the source of the explosion audio
    public AudioClip exploClip; //The clip of the explosion sound

    void Update()//Calls Move, FollowMouse and Shoot so that they can be updated every frame
    {
        Move(); 
        FollowMouse();
        Shoot();
    }


    void Move()
    {
        Vector3 movement = Vector3.zero; //I create a new Vector3 to store values based on which keys are bing pressed
        
        if (Input.GetKey(KeyCode.D)) 
        {
            movement.x += 1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            movement.x += -1;
        }
        if (Input.GetKey(KeyCode.W))
        {
            movement.y += 1 ;
        }
        if (Input.GetKey(KeyCode.S))
        {
            movement.y += -1;
               
        }
        movement = movement.normalized; //I then normalize the value so that diagonal speed isnt quicker
        transform.position += movement * moveSpeed * Time.deltaTime; //I add the movement to the position of the player value then multiply it by the movement speed and Time.deltatime 
    }                                                                //so that i can apply the movement speed and make it so its independent of frames
    void FollowMouse()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //In these lines i gather the mouses position using the built in ScreenToWorldPoint function and store it into a Vector3
        mousePosition.z = transform.position.z;                                      //This line ensures the mouses position and the players position has the same Z coordinate to rid of any unwanted depth difference                                 
        direction = mousePosition - transform.position;                      //I then assign the direction variable to the calculation of the direction between the mouse and the player.
        direction = direction.normalized;                                    //Now i normalize the direction i calulated so that if the mouse is farther away it doesnt shoot faster since its setting the value to 1
        float angle = Vector3.SignedAngle(Vector3.up, direction,Vector3.forward);    // Next up i create a float called angle which takes in yet another Vector3, This time using the built in SignedAngle func which Takes in the starting facing roation, The way i want it to face and the axis of which the rotation occurs    
        transform.rotation = Quaternion.Euler(0,0,angle);                            //The final line here makes it so the player is rotated towards where i want it to be using Quaternion.Euler
    }
    private void OnCollisionEnter2D(Collision2D collision) //I use a OnCollisionEnter2D function to check if the player has collided with an object tagged Asteroid
    {                                                      //If it has it will destroy the player object and instatiate the explosion animation using the players position and rotation
        if(collision.gameObject.tag == "Asteroid")
        {
            exploSound.PlayOneShot(exploClip);//this line will make the explosion source play the explosion clip
            Instantiate(explosion,transform.position,transform.rotation);
            Destroy(gameObject);
        }
    }
    void Shoot()
    {
        if (Input.GetMouseButtonDown(0)) 
        {                                
            GameObject shotProj;         //I create a new variable to hold the shot Projectile
            Vector3 shootingPoint = transform.position + transform.up * 1.2f; //Here im calculating the shooting point by gathering the position, adding the facing dorection to it and giving it a custom offset
            shotProj = Instantiate(projectile,shootingPoint,transform.rotation); //In this function i assign the shotProj variable to the instantiate function which uses the shooting point variable i made in the previous line and the players rotation to know where and what way to shoot
            shotProj.GetComponent<Projectile>().direction = direction;//I then make a reference to my projectile script and assign its direction to that of the players direction                            
        }
    }
}
