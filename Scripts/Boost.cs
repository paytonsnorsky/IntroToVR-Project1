using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boost : MonoBehaviour
{
    public float nitroMaxSpeed = 5f;
    public float cycleSpeed = 3f;

    Renderer rend;

    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        ColorFlash();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("car"))
        {
            Drive drive = other.gameObject.GetComponent<Drive>();

            StartCoroutine("Booster", drive);
        }
    }

    IEnumerator Booster(Drive drive)
    {
        drive.maxSpeed += nitroMaxSpeed;
        yield return new WaitForSeconds(5);
        drive.maxSpeed -= nitroMaxSpeed;

    }

    void ColorFlash()
    {
        Color color = rend.material.color;
        color.b = Mathf.PingPong(Time.time * cycleSpeed, 1);
        rend.material.color = color;
    }
}
