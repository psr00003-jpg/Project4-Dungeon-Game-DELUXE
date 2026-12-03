using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    // Speed in degrees per second for each axis (X, Y, Z)
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 100f, 0f);

    private Vector3 updirection = Vector3.up;
    private Vector3 downdirection = Vector3.down;
    // If gameobject spins or not
    public bool spin = true;
    int count = 0;
    string upordown = "up";

    void Update()
    {
        // Multiply by Time.deltaTime so spin speed stays consistent regardless of frame rate
        if (spin == true)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
        // Bounces up and down
        if (upordown == "up")
        {
            transform.Translate(updirection * 1 * Time.deltaTime);
        }
        else
        {
            transform.Translate(downdirection * 1 * Time.deltaTime);
        }
        count += 1;
        if (count >= 100)
        {
            count = 0;
            if (upordown == "up")
            {
                upordown = "down";
            }
            else
            {
                upordown = "up";
            }
        }
    }
}
