using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
    GameObject target;

    public GameObject firstTarget;
    public GameObject secondTarget;

    public float rotSpeed = 5;
    // stickiness of the camera
    public float followSpeed = 0.005f;

    // Start is called before the first frame update 
    void Start()
    {
        target = firstTarget;
    }

    // Update is called once per frame
    void Update()
    {
        // change in position for the camera
        Vector3 movePos = Vector3.Lerp(this.transform.position, target.transform.position, followSpeed);

        Quaternion lookDirection;

        lookDirection = Quaternion.Slerp(this.transform.rotation, target.transform.rotation, rotSpeed * Time.deltaTime);

        this.transform.position = movePos;
        this.transform.rotation = lookDirection;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            target = firstTarget;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            target = secondTarget;
        }
    }
}
