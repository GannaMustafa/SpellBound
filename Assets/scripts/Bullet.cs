using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    //[SerializeField] ParticleSystem hitEffect;

     private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyDamage>().TakeDamage(damage);
          /*  if (hitEffect!=null)
            {
                //ParticleSystem effect = Instantiate(hitEffect, transform.position, Quaternion.identity);
               // effect.Play();
            }*/
            Destroy(gameObject,0.5f);
        }
    }
}
