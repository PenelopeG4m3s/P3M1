using UnityEngine;

public class Controller : MonoBehaviour
{
    public Pawn pawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckInputs();
    }

    void CheckInputs()
    {
        // Move Forward
        if (Input.GetKey(KeyCode.W))
        {
            // TODO: Add moving forward using the physics
            pawn.moveForward( pawn.moveSpeed );
        }

        // Move Backwards
        if (Input.GetKey(KeyCode.S))
        {
            // TODO: Add moving backward using the physics
            pawn.moveBackward( pawn.moveSpeed );
        }

        // Rotate Yaw Clockwise
        if (Input.GetKey(KeyCode.D))
        {
            // TODO: Add rotate yaw clockwise
            pawn.rotateYaw( pawn.turnSpeed, 1 );
        }

        // Rotate Yaw Counter-Clockwise
        if (Input.GetKey(KeyCode.A))
        {
            // TODO: Add rotate yaw counter-clockwise
            pawn.rotateYaw( pawn.turnSpeed, -1 );
        }

        // Rotate Roll Clockwise
        if (Input.GetKey(KeyCode.Q))
        {
            // TODO: Add rotate roll clockwise
            pawn.rotateRoll( pawn.turnSpeed, 1 );
        }

        // Rotate Roll Counter-Clockwise
        if (Input.GetKey(KeyCode.E))
        {
            // TODO: Add rotate roll counter-clockwise
            pawn.rotateRoll( pawn.turnSpeed, -1 );
        }

        // Rotate Pitch Clockwise
        if (Input.GetKey(KeyCode.Z))
        {
            // TODO: Add rotate pitch clockwise
            pawn.rotatePitch( pawn.turnSpeed, 1 );
        }

        // Rotate Pitch Counter-Clockwise
        if (Input.GetKey(KeyCode.X))
        {
            // TODO: Add rotate pitch counter-clockwise
            pawn.rotatePitch( pawn.turnSpeed, -1 );
        }

        // Shoot Bullet
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Shoots bullet
            pawn.shootBullet();
        }
    }
}
