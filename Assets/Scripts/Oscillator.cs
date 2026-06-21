using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] Vector3 movementVector = new Vector3(10f, 10f, 10f);
    // Start is called before the first frame update
    //todo remove from inspector later
    [Range(0, 1)] //  the modifying movement factor
    [SerializeField]
    float movementFactor; //0 for not moved, 1 for fully moved. 
    [SerializeField] float period = 2f;
    Vector3 StartingPos;
    void Start()
    {
        StartingPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (period <= Mathf.Epsilon)
        {
            return;
        }
        float cycles = Time.time / period; // time.time is framerate Independent 
        // this code just uses some trig and the sin function to get an oscilating value. If you apply this 
        // with the position of the object moving it via vectors you will have a smooth back and forth movement
        // play around with the values here and in the inspector to see how it works so you can create obstacles
        // and other elements with your campers. 
        const float tau = Mathf.PI * 2;
        float rawSinwave = Mathf.Sin(cycles * tau);
        movementFactor = rawSinwave / 2f + 0.5f;
        Vector3 offset = movementVector * movementFactor;
        transform.position = StartingPos + offset;
    }
}
