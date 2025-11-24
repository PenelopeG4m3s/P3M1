using UnityEngine;

public class PawnCamera : MonoBehaviour
{
    // grabs the player object
    public GameObject spaceship;
    // determines how far away from the player the camera is looking towards
    public float cameraLookAtMagnitude;
    // determines how far away from the player the cameras position is
    public float cameraPositionMagnitude;
    // determines the limit on how far away from the player the cameras position is
    public float cameraPositionMagnitudeLimit;
    // holds the position to look at 
    Vector3 cameraLookAtPosition;
    // holds the position the camera is 
    Vector3 cameraPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // increase position magnitude
        if (Input.GetKey(KeyCode.O))
        {
            increasePositionMagnitude( 1 );
        }

        // decrease position magnitude
        if (Input.GetKey(KeyCode.L))
        {
            increasePositionMagnitude( -1 );
        }

        cameraLookAtPosition = spaceship.transform.position + (spaceship.transform.forward * cameraLookAtMagnitude );

        cameraPosition = spaceship.transform.position + (spaceship.transform.forward * cameraPositionMagnitude * -1.0f ) + (spaceship.transform.right * 1.0f );

        transform.position = cameraPosition;

        // makes the camera rotate to look at the position
        transform.LookAt(cameraLookAtPosition);

        //Debug.Log("Spaceship rotation: " + spaceship.transform.rotation.z + ", and camera rotation: " + transform.rotation.z);
        //Debug.Log("Test: "+(57.2957795*Mathf.Atan2( (2.0f * ( 1.0f * (spaceship.transform.rotation.z - transform.rotation.z) + transform.rotation.x * transform.rotation.y) ), ( 1.0f - 2.0f * ( transform.rotation.y * transform.rotation.y + (spaceship.transform.rotation.z - transform.rotation.z) * (spaceship.transform.rotation.z - transform.rotation.z) ) ) ) ) );
        //transform.Rotate( 0.0f, 0.0f, ( spaceship.transform.rotation.z - transform.rotation.z ) );
        //transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        //Debug.Log("X: "+transform.rotation.eulerAngles.x+", Y: "+transform.rotation.eulerAngles.y+", Z: "+transform.rotation.eulerAngles.z);
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, spaceship.transform.rotation.eulerAngles.z);
    }

    void increasePositionMagnitude( int value )
    {
        if (value == -1)
        {
            if ( cameraPositionMagnitude >= 0.0f)
            {
                cameraPositionMagnitude -= 1.0f;
            } else {
                cameraPositionMagnitude = 0;
            }
        }
        if (value == 1)
        {
            if ( cameraPositionMagnitude <= cameraPositionMagnitudeLimit)
            {
                cameraPositionMagnitude += 1.0f;
            } else {
                cameraPositionMagnitude = cameraPositionMagnitudeLimit;
            }
        }
    }
}
