using UnityEngine;

public class ShooterBullet : Shooter
{
    public GameObject projectile;

    public override void Shoot()
    {
        // TODO: Create the prefab projectiles with the same rotation as the pawn
        GameObject dupProjectile;
        dupProjectile = Instantiate(projectile, transform.position + transform.forward, transform.rotation) as GameObject;
        dupProjectile.GetComponent<DamageOnOverlap>().immuneObject = this.gameObject;
        dupProjectile.GetComponent<DamageOnOverlap>().instantKill = false;
        dupProjectile.GetComponent<DamageOnOverlap>().damageDone = 5;
        dupProjectile.GetComponent<DamageOnOverlap>().destroySelfOnOverlap = true;
    }
}
