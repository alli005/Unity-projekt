using System.Collections;
using System.Net;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Weapon: Item
{
    private Animator animator;
    public Vector3 aimPos;
    public float waitBetweenShots;
    public float reloadTime;
    public int maxMagSize;
    private int magSize;
    private bool canShoot = true;
    private bool reloading = false;

protected override void Start()
{
    base.Start();
    animator = GetComponent<Animator>();

    Debug.Log("ANIMATOR = " + animator);
    Debug.Log("CONTROLLER = " + animator.runtimeAnimatorController);

    magSize = maxMagSize;
}
    protected override void Update()
    {
        base.Update();
        if(isInInventory == true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                StartCoroutine(Shoot());
            }
            if (Input.GetMouseButton(1) && !reloading)
            {
                Debug.Log("Aim");
                transform.localPosition = aimPos;
            }
            else
            {
                transform.localPosition = handPosition;
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                StartCoroutine(Reload());
            }
        }   
    }

    private IEnumerator Shoot()
    {
        if(magSize > 0 && canShoot == true && !reloading)
        {
            canShoot = false;
            Debug.Log("Shoot!");
            animator.Play("Barrel|Shoot", 0, 0f);
            magSize -= 1;


            yield return new WaitForSeconds(waitBetweenShots);
            canShoot = true;
        }
    }
    private IEnumerator Reload()
    {
        if (!reloading)
        {
            reloading = true;
            canShoot = false;
            transform.Rotate(-90f, 0f, 0f);

            yield return new WaitForSeconds(reloadTime);
            transform.Rotate(90f, 0, 0f);
            magSize = maxMagSize;
            reloading = false;
            canShoot = true;
        }
    }
}
