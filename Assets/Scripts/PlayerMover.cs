using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class PlayerMover : MonoBehaviour
{
    public float velocity = 10f;
    public Rigidbody playerBody;
    private int Score;
    [SerializeField] public AudioSource AudioSource;

  

    // Start is called before the first frame update
    void Start()
    {
     Score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // Input.getaxis is a built in unity tool, Unity now uses the new input system but you can still use the old one
        // if for some reason its not showing in unity6 you may need to go into preferences or project settings
        // and enable old input system in input section. Get axis for horizontal and verticla grabs values from
        // 0-1 to simulate a graph of x and y axis for any device (keybaord controller etc)
        // here we take that value and multiply it by an amount to get smooth movement. 
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0f, moveVertical);

        playerBody.AddForce(movement * velocity);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        // an example of collison in games. you can assign and make new tags in the inspector for any game object. 
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            Score++;
            if (AudioSource != null)
                AudioSource.Play();
            //TODO: Increase our score next week when we run into the object. 
        }
    }

    public int GetScore() { return Score; }
}
