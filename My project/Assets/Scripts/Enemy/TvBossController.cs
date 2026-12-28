using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TvBossController : MonoBehaviour
{
    private bool hasRan = false;
    [SerializeField] private GameObject tvAnimationObject;
    [SerializeField] private GameObject gunterTvObject;
    [SerializeField] private GameObject backDoor;
    [SerializeField] private GameObject mainDoor;
    [SerializeField] private GameObject soundOpenMainDoor;
    [SerializeField] private GameObject soundGunterStartup;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(hasRan == false)
            {
                StartCoroutine(Logic());
                hasRan = true;
            }
        }
    }
    private IEnumerator Logic()
    {
        CloseBackDoor();
        yield return new WaitForSeconds(3);
        PlayAnimation();
        yield return new WaitForSeconds(10.5f);
        Destroy(tvAnimationObject);
        gunterTvObject.SetActive(true);
        OpenMainDoor();
    }
    private void CloseBackDoor()
    {
        backDoor.SetActive(true);
    }
    private void PlayAnimation()
    {
        tvAnimationObject.transform.GetChild(0).GetComponent<Animator>().Play("SpawnAnimation", 0, 0f);
        soundGunterStartup.GetComponent<AudioSource>().Play();
    }
    private void OpenMainDoor()
    {
        mainDoor.transform.GetChild(0).GetComponent<Animator>().Play("PrisonGateAnimation");
        soundOpenMainDoor.GetComponent<AudioSource>().Play();
    }
}
