using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotator : MonoBehaviour
{
    public float xSpeed, ySpeed, zSpeed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // transform with a lowercase t accesses the transform of the object the script is attached to
        // This code applies a rotation based off whatever value the floats are set to multiled by Time.deltatime
        //Time.deltatime works based off end of frame 
        transform.Rotate(new Vector3(xSpeed, ySpeed, zSpeed) * Time.deltaTime);
    }
}
