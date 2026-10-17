using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MaleeWeapon : ItemHandler
{
    Animator animator;
    public GameObject armPivot;
    public int damage;
    public float coolDown = 2f;
    public bool canHit = true;
    void Start()
    {
        animator = armPivot.transform.GetComponent<Animator>();
    }
    void Update()
    {
        if (IsInBackpack)
        {
            ItemDescription("Hit stuff!");
            if (Input.GetMouseButtonDown(0) && canHit)
            {
                StartCoroutine(Hit());
            }
        }
    }
    IEnumerator Hit()
    {
        canHit = false;
        animator.Play("HitAnimation", 0, 0f);
        yield return new WaitForSeconds(coolDown);
        canHit = true;
    }
}
