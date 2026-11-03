using System;
using System.Collections;
using UnityEngine;

public class daycaremanager : MonoBehaviour
{
    public littlefigglemanager littlefigglemanager;
    public GameObject explosion;
    public GameObject dynamite;
    public plunger plunger;

    private bool done;
    public bool isInRoom;


    private void Update()
    {
        TryDaycareExplosion();
    }

    public void TryDaycareExplosion() 
    {
        if (!done && isInRoom && plunger.entered)
        {
            done = true;
            explosion.SetActive(true);
            dynamite.SetActive(false);

            littlefigglemanager.killLittleFiggle();

            StartCoroutine(DisableExplosion());
        }
    }

    IEnumerator DisableExplosion()
    {
        Debug.Log("called");
        yield return new WaitForSeconds(1.0f);
        Debug.Log("called2");
        explosion.SetActive(false);
    }
}
