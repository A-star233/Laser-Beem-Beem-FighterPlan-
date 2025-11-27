using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject DestroyEnemyVFX;
    private void OnParticleCollision(GameObject other) 
    {
        Instantiate(DestroyEnemyVFX, transform.position, Quaternion.identity);

        Destroy(this.gameObject);    
    }
}
