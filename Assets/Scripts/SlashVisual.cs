using UnityEngine;

public class ResizeObject : MonoBehaviour
{
    float count = 0f;
    string sizeupordown = "up";
    int sizedowncount = 0;
    void Update()
    {
        float sizeincrease = 1f * (GameManager.Instance.extraWeaponRangePurchased + 1f);
        if (sizeupordown == "up")
        {
            count += (0.1f * sizeincrease);
        }
        else
        {
            count -= (0.025f * sizeincrease);
            sizedowncount += 1;
            if (sizedowncount >= 20)
            {
                Destroy(gameObject);
            }
        }

        transform.localScale = new Vector3(count, 0.01f, count);
        if (count >= 2f * sizeincrease)
        {
            sizeupordown = "down";
        }
    }
}