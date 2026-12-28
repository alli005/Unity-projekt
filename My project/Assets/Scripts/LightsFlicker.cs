
using System.Collections;
using UnityEngine;

public class LightsFlicker : MonoBehaviour
{
    private Light lightsource; 
    private float lightIntensity;
    private AudioSource soundAmbient;

    void Start()
    {
        lightsource = transform.GetComponent<Light>();
        lightIntensity = lightsource.intensity;

        if(Random.Range(0, 3) == 0) // change to 0, 3 later
        {
            StartCoroutine(Flicker());
        }

        soundAmbient = transform.GetChild(0).transform.GetChild(1).GetComponent<AudioSource>();

        soundAmbient.volume = 0.35f;
        soundAmbient.loop = true;
        soundAmbient.Play();
        
    }

    private IEnumerator Flicker()
    {
        while (true)
        {
        
            yield return new WaitForSeconds(Random.Range(1f, 7f));

    

  
            int flickerCount = Random.Range(3, 7);

            for (int i = 0; i < flickerCount; i++)
            {
                lightsource.intensity = lightIntensity * Random.Range(0.1f, 1.2f);

                yield return new WaitForSeconds(Random.Range(0.05f, 0.15f));
            }


            lightsource.intensity = lightIntensity;

        }
    }
}
