using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    #region Variables
    public int maxHp = 10;
    public int hp;
    private bool isDead = false;
    private Manager manager;
    
    [SerializeField]
    private Text hpText;

    //PostProcessVolume volume;
    //Vignette vignette;
    #endregion

    private void Start()
    {
        //volume = GetComponent<PostProcessVolume>();
        //volume.profile.TryGetSettings<Vignette>(out vignette);

        //if (!vignette)
        //    print("error: vignette is empty");
        //else
        //    vignette.enabled.Override(false);
        
        manager = FindObjectOfType<Manager>();
        hp = maxHp;
    }

    private void Update()
    {
        CheckHp();

        CheckUI();
    }

    private void CheckHp()
    {
        if (hp <= 0 && !isDead)
        {
            isDead = true;
            GameOver();
        }
    }

    private void GameOver()
    {        
        manager.EndGame();
    }

    private void CheckUI()
    {
        //set hp text
        hpText.text = hp.ToString();
    }

    //public void OnTakeDamage()
    //{
    //    StartCoroutine(TakeDamageEffect());
    //}

    //private IEnumerator TakeDamageEffect()
    //{
    //    float intensity = 0.4f;

    //    vignette.enabled.Override(true);
    //    vignette.intensity.Override(0.4f);

    //    yield return new WaitForSeconds(0.4f);

    //    while (intensity > 0)
    //    {
    //        intensity -= 0.01f;
    //        if (intensity < 0) intensity = 0;

    //        vignette.intensity.Override(intensity);
    //        yield return new WaitForSeconds(0.1f);
    //    }

    //    vignette.enabled.Override(false);
    //    yield break;
    //}
}
