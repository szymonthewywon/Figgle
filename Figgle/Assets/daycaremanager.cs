using System;
using System.Collections;
using UnityEngine;

public class daycaremanager : MonoBehaviour
{
    public littlefigglemanager littlefigglemanager;
    public GameObject explosion;
    public GameObject dynamite;

    private bool done;
    public bool isInRoom;


    private void Update()
    {
        TryDaycareExplosion();
    }

    public void TryDaycareExplosion() 
    {
        if (!done && isInRoom)
        {
            done = true;
            explosion.SetActive(true);
            dynamite.SetActive(false);

            littlefigglemanager.killLittleFiggle();

            DisableExplosion();
        }
    }

    IEnumerator DisableExplosion()
    {
        yield return new WaitForSeconds(3.0f);

        explosion.SetActive(false);
    }
}
