using UnityEngine;

public class ClickToRotate : MonoBehaviour
{
    float rotationTime = 3f;
    bool isRotating = false;
    float timer = 0;

    public float rotSpeed = 80f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isRotating)
        {
            transform.Rotate(Vector3.up, rotSpeed * Time.deltaTime);

            timer += Time.deltaTime;

            if (timer >= rotationTime)
            {
                isRotating = false;
                timer = 0f;
            }
        }
    }

    private void OnMouseDown()
    {
        isRotating = true;
        timer = 0f;
    }
}
