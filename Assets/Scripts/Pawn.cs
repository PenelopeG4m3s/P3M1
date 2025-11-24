using UnityEngine;

public class Pawn : MonoBehaviour
{
    public float moveSpeed;
    public float turnSpeed;
    Rigidbody m_Rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void moveForward ( float moveSpeed )
    {
        //transform.position = transform.position + ( transform.forward * moveSpeed * Time.deltaTime );
        m_Rigidbody.AddForce(transform.forward * moveSpeed);
        m_Rigidbody.linearDamping = 1;
    }

    public void moveBackward ( float moveSpeed )
    {
        //transform.position = transform.position + ( -transform.forward * moveSpeed * Time.deltaTime );
        m_Rigidbody.AddForce(-transform.forward * moveSpeed);
        m_Rigidbody.linearDamping = 1;
    }

    public void rotateYaw( float rotateValue, int direction )
    {
        transform.Rotate( 0.0f, rotateValue * Time.deltaTime * direction, 0.0f );
    }
    
    public void rotateRoll( float rotateValue, int direction )
    {
        transform.Rotate( 0.0f, 0.0f, rotateValue * Time.deltaTime * direction );
    }

    public void rotatePitch( float rotateValue, int direction )
    {
        transform.Rotate( rotateValue * Time.deltaTime * direction, 0.0f, 0.0f );
    }

    public void shootBullet()
    {
        gameObject.GetComponent<ShooterBullet>().Shoot();
    }
}
