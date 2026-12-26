using System;
using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
   public enum ShotingMode
    {
        Single,
        Burst,
        Auto
    }
    public enum WeaponModel
    {
        AK,
        Pistol
    }
    public ShotingMode currentShotingMode = ShotingMode.Auto;
    public WeaponModel thisWeaponModel;
    public GameObject bulletPrefabs;
    public Transform bulletSpawm;
    public float bulletVelocity;
    public float distanceBullet = 100f;
    public float bulletPrefbsTime = 2f;
    public bool allowReset=true;
    [Range(0f, 2f)]
    public float shootingdelay = 0.5f;
    bool isShoting=false;
    bool readyToShoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        readyToShoot = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentShotingMode == ShotingMode.Auto)
        {
        isShoting =  Input.GetKey(KeyCode.Mouse0);
        }
        else if((currentShotingMode == ShotingMode.Burst)||(currentShotingMode == ShotingMode.Single))
        {
        isShoting = Input.GetKeyDown(KeyCode.Mouse0);
        }
        if (isShoting&&readyToShoot)
        {
            FireWeapon();
        }
    }
    private void FireWeapon()
    {
        readyToShoot = false;
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawm.position, Quaternion.identity);
        Vector3 shotingDirection = CaculateDirectionAndSpred().normalized;
        bullet.transform.forward = shotingDirection;
        bullet.GetComponent<Rigidbody>().linearVelocity = shotingDirection * bulletVelocity*Time.deltaTime;
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefbsTime));
        if (allowReset)
        {
            //Invoke("ResetShot", shootingdelay);
            Invoke(nameof(ResetShot), shootingdelay);
            allowReset = false;
        }
        else
        {
           Invoke("FireWeapon", shootingdelay);
        }
    }
    void ResetShot()
    {
        readyToShoot = true;
        allowReset = true;
    }
    IEnumerator DestroyBulletAfterTime(GameObject bullet, float bulletsTime)
    {
        yield return new WaitForSeconds(bulletsTime);
        Destroy(bullet);
    }
    private Vector3 CaculateDirectionAndSpred()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(distanceBullet);
        }
        Vector3 direction = targetPoint - bulletSpawm.position;
        return direction;
    }
}
