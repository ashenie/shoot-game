using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform bulletProjectilePrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform shootGun;
    [SerializeField] private Transform sword;

    private void Awake()
    {
        if(TryGetComponent<MoveAction>(out MoveAction moveAction))
        {
            moveAction.OnStartMoving += MoveAction_OnStartMoving;
            moveAction.OnStopMoving += MoveAction_OnStopMoving;
        }
        if (TryGetComponent<ShootAction>(out ShootAction shootAction))
        {
            shootAction.OnStartShooting += ShootAction_OnStartShooting;
        }
        if (TryGetComponent<SwordAction>(out SwordAction swordAction))
        {
            swordAction.onSwordActionStarted += SwordAction_onSwordActionStarted;
            swordAction.onSwordActionCompleted += SwordAction_onSwordActionCompleted;
        }
    }

    private void Start()
    {
        EquipRifle();
    }

    private void SwordAction_onSwordActionCompleted(object sender, EventArgs e)
    {
        EquipRifle();
    }

    private void SwordAction_onSwordActionStarted(object sender, EventArgs e)
    {
        EquipSword();
        animator.SetTrigger("Sword");
    }

    private void MoveAction_OnStartMoving(object sender, EventArgs e)
    {
        animator.SetBool("IsWalking", true);
    }

    private void MoveAction_OnStopMoving(object sender, EventArgs e)
    {
        animator.SetBool("IsWalking", false);
    }

    private void ShootAction_OnStartShooting(object sender, ShootAction.OnShootEventArgs e)
    {
        animator.SetTrigger("Shoot");
        Transform bulletProjectileTransform = Instantiate(bulletProjectilePrefab,shootPoint.position,Quaternion.identity);
        BulletProjectile bulletProjectile=bulletProjectileTransform.GetComponent<BulletProjectile>();
        Vector3 targetPosition = e.targetUnit.GetWorldPosition();
        targetPosition.y += shootPoint.transform.position.y;

        bulletProjectile.SetUp(targetPosition);
    }

    private void EquipSword()
    {
        sword.gameObject.SetActive(true);
        shootGun.gameObject.SetActive(false);
    }

    private void EquipRifle()
    {
        sword.gameObject.SetActive(false);
        shootGun.gameObject.SetActive(true);
    }

}
