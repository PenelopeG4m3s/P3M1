using UnityEngine;

public class DamageOnOverlap : MonoBehaviour
{

    public float damageDone;
    public bool instantKill;
    public GameObject immuneObject;
    public bool destroySelfOnOverlap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something happened");
        if ( other.gameObject != null && other.gameObject != immuneObject )
        {
            // grab the other objects health component
            Health otherHealth = other.gameObject.GetComponent<Health>();
            // check to make sure that the other objects health component is good
            if ( otherHealth != null && otherHealth.enabled)
            {
                // if we don't instantly kill the other object
                if ( !instantKill ) {
                    //Debug.Log("The collision trigger has been triggered, no instant kill, did damage to other object." );
                    otherHealth.TakeDamage(damageDone);
                } else { // if we instantly kill the other object
                    //Debug.Log( "The collision trigger has been triggered, instant kill" );
                    otherHealth.Die();
                }
            } else {
                //Debug.Log( "The collision trigger has been triggered, however other object is either null or immune" );
            }
            // check if we should destroy ourself
            if ( destroySelfOnOverlap )
            {
                Destroy(gameObject);
            }
        }
    }
}
