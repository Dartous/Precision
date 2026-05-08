using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    #region Variables
    public bool isDestroyedOnHit;
    public int destroyAfter = 6;
    public LayerMask CastMask;
    public Vector3 oldPos;
    public int damage;

    #endregion

    void Start()
    {
        isDestroyedOnHit = true;
        StartCoroutine(destroyTimer());
        oldPos = transform.position;
    }

    private IEnumerator destroyTimer()
    {
        yield return new WaitForSeconds(destroyAfter);
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        try
        {
            //deal damage
            collision.transform.GetComponent<PlayerManager>().hp -= damage;

            //flash screen
            //FindObjectOfType<PlayerManager>().OnTakeDamage();
        }
        catch { }
        
        if (isDestroyedOnHit)
        {
            //destroy bullet
             Destroy(this.gameObject);
        }
    }
}
