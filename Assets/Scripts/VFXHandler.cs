using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXHandler : MonoBehaviour
{
    [SerializeField] GameObject particleMotherObject;
    [SerializeField] List<ParticleSystem> cookieCrash;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Bank")
        {
            particleMotherObject.transform.parent = null;
            foreach (ParticleSystem p in cookieCrash)
                p.Play();
            Destroy(particleMotherObject, .3f);
            Destroy(gameObject);
        }
    }
}
