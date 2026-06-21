using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreText : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject playerObject;
    // Start is called before the first frame update
    void Start()
    {
        scoreText.text = "No Score";
    }

    // Update is called once per frame
    void Update()
    {
        // This is a combination of concatination and getcomponent which works by grabbing a component (components can
        // also be scripts) on the gameobject. If the component doesn't exist or for some reason is missing you
        // will get a null reference error so make sure to wrap your code in an if case if you think it will have
        // a missing reference for any reason e.g.
        // if (playerObject != null) or even safer
        // if (playerObject.getComponent<PlayerMover>() != null)
        scoreText.text = "Score: " + playerObject.GetComponent<PlayerMover>().GetScore().ToString();
    }
}
