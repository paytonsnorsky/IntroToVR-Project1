using UnityEngine;

public class Drive : MonoBehaviour
{
    public float forwardSpeed = 5.0f;
    public float rotSpeed = 60f;
    public float nitroModifier = 15f;
    public float nitroThreshold = 20;
    public float accel = 10;
    public float decel = 10;
    public float maxSpeed = 10;

    float currentSpeed = 0;
    float wheelCirc;
    float turnRadiusSpeed = 0.1f;

    bool wasNitroActivated = false;

    public GameObject[] wheels;

    Renderer rend;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rend = wheels[0].GetComponent<Renderer>();
        wheelCirc = rend.bounds.size.y * Mathf.PI;

        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -1, 0);
    }

    // Update is called once per frame
    void Update()
    {
        //Nitro();
        MoveWithAccel();
    }

    // check if nitro can be applied

    bool CanActivateNitro(float speed, float threshold)
    {
        return speed < threshold;
    }

    void Move()
    {
        //Using input manager, driving foward/backward
        float forwardInput = Input.GetAxis("Vertical");

        forwardInput = forwardInput * forwardSpeed;

        this.transform.Translate(Vector3.forward * Time.deltaTime * forwardInput);

        //Using input manager, steering the car
        float horizInput = Input.GetAxis("Horizontal");

        horizInput *= rotSpeed * Time.deltaTime;

        this.transform.Rotate(0, horizInput, 0);
    }

    void Nitro()
    {
        // activate 
        if (Input.GetKeyDown(KeyCode.Space) && CanActivateNitro(forwardSpeed, nitroThreshold))
        {
            forwardSpeed += nitroModifier;
            wasNitroActivated = true;
        }

        // deactivate
        if (Input.GetKeyUp(KeyCode.Space) && wasNitroActivated)
        {
            forwardSpeed -= nitroModifier;
            wasNitroActivated = false;
        }
    }

    void MoveWithAccel()
    {
        //Using input manager, driving foward/backward, control with accel
        float forwardInput = Input.GetAxisRaw("Vertical");

        currentSpeed += accel * forwardInput * Time.deltaTime;

        if (currentSpeed > maxSpeed)
        {
            currentSpeed = maxSpeed;
        }
        if (currentSpeed < -maxSpeed)
        {
            currentSpeed = -maxSpeed;
        }

        //decel logic
        if (forwardInput == 0)
        {
            if (currentSpeed > 0)
            {
                currentSpeed -= decel * Time.deltaTime;
            }
            if (currentSpeed < 0)
            {
                currentSpeed += decel * Time.deltaTime;
            }
        }

        this.transform.Translate(Vector3.forward * Time.deltaTime * currentSpeed);

        //Using input manager, steering the car
        float horizInput = Input.GetAxis("Horizontal");

        horizInput *= rotSpeed * Time.deltaTime;

        this.transform.Rotate(0, horizInput * currentSpeed * turnRadiusSpeed, 0);

        RotateWheels();
    }

    void RotateWheels()
    {
        foreach (GameObject wheel in wheels)
        {
            wheel.transform.Rotate(Vector3.left * (360 / wheelCirc) * currentSpeed * Time.deltaTime);
        }
    }

}


