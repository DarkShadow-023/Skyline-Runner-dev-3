
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PackageDelivery : MonoBehaviour
{
    [Header("Delivery Settings")]
    public KeyCode interactKey = KeyCode.E;
    public GameObject deliveredObject;
    public GameObject deliveredMessage;

    [Header("Next Level")]
    public string nextLevelName;
    public float delayBeforeNextLevel = 3f;

    private bool playerNearby = false;
    private bool delivered = false;

    void Start()
    {
        if (deliveredObject != null)
            deliveredObject.SetActive(false);

        if (deliveredMessage != null)
            deliveredMessage.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && !delivered &&
            Input.GetKeyDown(interactKey))
        {
            DeliverPackage();
        }
    }

    void DeliverPackage()
    {
        delivered = true;

        if (deliveredObject != null)
            deliveredObject.SetActive(true);

        if (deliveredMessage != null)
            deliveredMessage.SetActive(true);

        StartCoroutine(LoadNextLevel());
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(delayBeforeNextLevel);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelName);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}
