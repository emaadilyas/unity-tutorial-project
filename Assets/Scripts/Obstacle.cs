using JetBrains.Annotations;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float minSize = 0.5f; // min size
    public float maxSize = 2.0f; // max size
    public float minSpeed = 50f; // min speed
    public float maxSpeed = 150f; // max speed
    public float maxSpinSpeed = 10f; // sets the max speed an object can spin to 10

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        Rigidbody2D rb; // variable that will hold reference to Rigidbody's components... rb is a short version of saying
        
        float randomSize = Random.Range(minSize, maxSize); // randomizes the size by the min and max value
        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize; // randomizes the speed by the min and max value

        transform.localScale = new Vector3(randomSize, randomSize, 1); // this is the part where it changes the size to random
        rb = GetComponent<Rigidbody2D>(); // Finds Rigidbody@D in my project to grab it <> tells what type to look for () is use just to make it run
        Vector2 randomDirection = Random.insideUnitCircle; // picks a random 2d direction inside of a circle with a radius of 1
        
        rb.AddForce(Vector2.right * randomSpeed); // changes RB2d to change the rightward force to the random value given in previous code
    
        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed); // creates variable called randomTorque, sets its range to negative and positive of maxSpinSpeed
        rb.AddTorque(randomTorque); // applies randomTorque value to the spin value in the rb function
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
