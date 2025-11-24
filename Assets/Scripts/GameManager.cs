using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager gameManager;
    public GameObject spaceship;

    void Awake()
    {
        if (gameManager == null)
        {
            gameManager = this;
        } else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartLevel();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Start Level
    void StartLevel()
    {
        // set the different things

        // create the spaceship
        GameObject spaceshipTemp;
        // set the spaceships position
        Vector3 spaceshipPosition = new Vector3( 0.0f, 0.0f, 0.0f);

        // create the objects

        // create the spaceship object
        spaceshipTemp = Instantiate(spaceship, spaceshipPosition, Quaternion.identity) as GameObject;

    }
}