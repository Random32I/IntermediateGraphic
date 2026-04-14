using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] AudioSource sting;
    [SerializeField] GameObject cameraEstablishing;
    [SerializeField] GameObject cameraMedium;
    [SerializeField] GameObject cameraClose;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!sting.isPlaying)
        {
            cameraEstablishing.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        cameraMedium.SetActive(false);
    }
    private void OnTriggerExit(Collider other)
    {
        //cameraMedium.SetActive(true);
    }
}
