using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem; // allows you to use mouse in the controls system
using UnityEngine.UIElements; // allows the UI to work


public class PlayerController : MonoBehaviour
{
    public float thrustForce = 1f; // creates a changeable variable in the inspector for the thrust force
    public float maxSpeed = 5f; // limits the player's max speed
    public GameObject boosterFlame; // creates public reference to the booster
    private float elapsedTime = 0f; // this time it's a private value that will dictate the amount of time that has occured
    public float scoreMultiplier = 10f; // increases the score multipler by 10 so 1 second = 10 points
    private float score = 0f; // score, set as 0 to start
    public UIDocument uiDocument; // takes a reference of the UI Document so ti can change score
    private Label scoreText; // this will set the scre text as a label to make sure the variable will change the SCoreLabel UI elemant



    Rigidbody2D rb; // calls for rigibody2d and names it rb

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        // .rootVisualElement - access to top-level container of UI layout
        // .Q<Label>("ScoreLabel") - Unity query system, find first element of type Label with the name Score Label

        rb = GetComponent<Rigidbody2D>(); // calls for rigidbody 2d in the getComponent so we can use this variable actually now
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime; // every frame it will first start off by increasing the elapsed total time
        score = elapsedTime * scoreMultiplier; // sets the score equal to elapsed time * multipler
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier); // Mathf.FloorToInt() takes a decimal and returns largest whole number <= that value | want to earn 1 point per second of survival
        scoreText.text = "Score: " + score; // changes the text message to that debug thing earlier basically just showing the score



        if (Mouse.current.leftButton.wasPressedThisFrame) // checks if the LMB was pressed on each frame
        {
            boosterFlame.SetActive(true); // if it is it will set the booster on
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame) // if it was released on this frame
        {
            boosterFlame.SetActive(false); // it will set it off
        }

        if (Mouse.current.leftButton.isPressed) // checks to see if the current pressed mouse button is the LMB and if it is will run the text below
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value); // will take the mousePosition of where it was clicked and save it as Vector 3
            // the camera.main.ScreenToWorldPoint converst the location the mouse was clicked on our end and converts to a X Y Z coordinate on the game

            Vector2 direction = (mousePos - transform.position).normalized; // creates a variable called direction will take the mousePos that we clicked on game world and subtract it by the GameObject's current position
                                                                            // normalize will resize the length of the vector to 1 but keep it's direction ***(Vector = Direction & Magnitude)

            transform.up = direction; // tells unity to rotate the player so its up now points along direction of vector (easy way to do this without hard math)
            rb.AddForce(direction * thrustForce); // will add the force towards the direction and will multiply by thrust force which = 1f

            if (rb.linearVelocity.magnitude > maxSpeed) // checks if the player is going faster than max speed
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed; // will change the velocity of the player to be max speed (1*5)
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision) // This triggers when a collision between objects happen
    {
        Destroy(gameObject); // kills the player if it hits something
    }
}
