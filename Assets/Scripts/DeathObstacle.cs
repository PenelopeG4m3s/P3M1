using UnityEngine;

public class DeathObstacle : Death
{
    public override void Die()
    {
        Debug.Log("The obstacle died");
        Destroy(gameObject);
    }
}
