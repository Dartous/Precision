using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillBox : MonoBehaviour
{
    public Transform spawnPoint;

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player" || col.gameObject.layer.Equals("Player"))
        {
            PlayerMovement pm = col.GetComponent<PlayerMovement>();

            pm.enabled = false;
            col.gameObject.transform.position = spawnPoint.position;
            pm.enabled = true;
        }
    }
}