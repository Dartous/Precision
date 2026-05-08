using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletHoles : MonoBehaviour
{
    Coroutine bulletHoleTimerCo;
    float bulletHoleTimerMax;

    // Start is called before the first frame update
    void Start()
    {
        bulletHoleTimerMax = 10f;
    }

    // Update is called once per frame
    void Update()
    {
        bulletHoleTimerCo = StartCoroutine(BulletHoleTimer());
    }

    public IEnumerator BulletHoleTimer()
    {
        yield return new WaitForSeconds(bulletHoleTimerMax);
        Destroy(gameObject);
    }
}
