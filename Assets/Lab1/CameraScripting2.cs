using UnityEngine;

public class CameraScripting2 : MonoBehaviour
{
    [SerializeField] GameObject cameraClose;
    [SerializeField] GameObject cameraObject;
    [SerializeField] GameObject cameraFollow;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        cameraClose.SetActive(false);
        cameraObject.SetActive(true);
    }
    private void OnTriggerExit(Collider other)
    {
        cameraObject.SetActive(false);
    }
}
