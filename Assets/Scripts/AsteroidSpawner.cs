using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroid;  //I make it so we can assign the Asteroid prefab to the spawner in the inspector
    public float spawnDelay = 2; //I then make a spawnDelay float and set it to 2
    public float nextSpawn; //A variable to hold the next spawn
    public float levelTwoTimer;  //This is how long the game will run before starting level 2
    public bool isLevelTwo = false;  //This is to tell the script that level is false or not
    Vector2 spawnPos; //I then create a Vector2 for spawnPosition
    int randomEdge;  //A integer for the random edge
    Vector3 centreCam; //This Vector3 will tell us where the centre of the camera is 
    Vector3 spawnWorldPos; //I then make 2 new Vector3's, This one for the world position
    Vector3 asteroidDir;  //And this one for the direction of the asteroid
    Vector3 randomTarget; //Finally a randomTarget variable to make it so asteroids aint charign the same direction

    void Start()
    {
        nextSpawn = Time.time + spawnDelay;//Sets the next spawn time to the current game time plus the spawn delay
        levelTwoTimer = Time.time + 20;//Sets the Leveltwotimer to the current game time plus 20
        centreCam = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 1f)); //Assign the centreCam variable using the ViewportToWorldPoint function that holds a Vector3 that has the values for the direct centre of the camera
    }

    
    void Update()
    {
        if(Time.time >= levelTwoTimer && isLevelTwo == false) //Here we check to see if the time passed in game is greater than the timer and if level two is false
        {
            spawnDelay = 1;    //If both of the if conditions are met it will now chnage the spawn delay for the asteroid to only 1 second and make isLevelTwo true so it dont repeat after 20 more seconds
            isLevelTwo = true;
        }
        
        
        if(Time.time >= nextSpawn) //I now use this If statement to check if the time passed in game is equal to or more than the nextSpawn variable(Becuase its set to 2 the first 2 seconds in game nothing happens)
        {
            nextSpawn = nextSpawn + spawnDelay;//Adds the spawn delay to the next spawn time
            randomEdge = Random.Range(0,4); //Randomly chooses which edge of the camera the asteroid will spawn from
            if (randomEdge == 0) 
            {
                spawnPos = new Vector2(Random.Range(0f,1f), Random.Range(0f,0f));//If the randomEdge variable is 0 i want to make it come from the bottom so i set spawnPos to a random range of 0-1 on the X coordinate
                                                                                 //and 0-0 on the Y coordinate
            }else if(randomEdge == 1)
            {
                spawnPos = new Vector2(Random.Range(0f,1f), Random.Range(1f,1f));//Now if the value is 1 i want it on the top so i set the random range for X to be 0-1 again and change the random Y to 1-1

            }else if(randomEdge == 2)
            {
                spawnPos = new Vector2(Random.Range(0f,0f),Random.Range(0f,1f));//For the left side to spawn an asteroid i want the value to be 2, so it now sets the random ranges X to be 0-0 and instead 
                                                                                //sets the Y to 0-1
            }
            else
            {
                spawnPos = new Vector2(Random.Range(1f,1f),Random.Range(0f,1f)); //Becuase theres only one possible number it can be if the others are true i dont need to give it a value,
                                                                                 //This is for the right side and sets the random X to 1-1 and the random Y to 0-1
            }
            GameObject activeAsteroid; //I now set a gameObject to hold the asteroid that will spawn
            spawnWorldPos = Camera.main.ViewportToWorldPoint(new Vector3(spawnPos.x,spawnPos.y,10f)); //I now convert the spawnWorldPos variable to the spawnPos X and Y coordinates that has been passed in to the Viewport(Which converts the viewport coordinates into world coordinates) while changine the Z coordinate to 10 so its visible
            randomTarget = centreCam + new Vector3(Random.Range(-5f, 5f),Random.Range(-5f, 5f), 0); //randomTarget is set to centreCam plus a new Vector3 with random ranges for its X and Y coordinate, so it will take the centre and add a random amount to it therefor getting the position it wants to travel to
            asteroidDir = randomTarget - spawnWorldPos; //In this line i calculate the direction the asteroid needs to go by subtracting the randomTarget variable by the spawnWorldPos variable and assigning it the respective variable
            asteroidDir = asteroidDir.normalized;   //I normalize it so its magnitude is 1 making it go the same speed at all times regardless of direction
            activeAsteroid = Instantiate(asteroid, spawnWorldPos, transform.rotation); //I now spawn the asteroid by using the instantiate function where i pass in the asteroid game object, The spawnWorldPos variable and the rotation of it
            activeAsteroid.GetComponent<Asteroid>().asteroidDir = asteroidDir; //Now we access the Asteroid script to assign it the direction we calculate in this script
        }
    }
}

