
using UnityEngine;
using System.Collections;

public class FireTrapTimer : MonoBehaviour
{
    public GameObject[] fireObjects;

    void Start()
    {
        StartCoroutine(ToggleFire());
    }

    IEnumerator ToggleFire()
    {
        while (true)
        {
            // Fire stays ON for 5 seconds
            SetFire(true);
            yield return new WaitForSeconds(5f);

            // Fire turns OFF for 5 seconds
            SetFire(false);
            yield return new WaitForSeconds(2f);
        }
    }

    void SetFire(bool active)
    {
        foreach (GameObject fire in fireObjects)
        {
            if (fire != null)
                fire.SetActive(active);
        }
    }
}
