using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    [SerializeField] float doorHeight;
    [SerializeField] GameObject myDoor;
    [SerializeField] float doorSpeed;
    float elapsedTime;
    bool isOnPressurePlate;

    Vector3 doorStartingPostion;
    Vector3 doorEndingPostion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorStartingPostion = myDoor.transform.position;
        doorEndingPostion = myDoor.transform.position + (Vector3.down * doorHeight);

    }

    // Update is called once per frame
    void Update()
    {
        
        if (isOnPressurePlate) 
        {
            elapsedTime += Time.deltaTime;
            
        }
        else
        {
            elapsedTime -= Time.deltaTime;
        }
        float percentageCompleted = (elapsedTime / doorSpeed);
        myDoor.transform.position = Vector3.Lerp(doorStartingPostion, doorEndingPostion, percentageCompleted);

    }

    private void OnTriggerEnter(Collider other)
    {
        isOnPressurePlate = true;
        //myDoor.transform.Translate(Vector3.down * doorHeight);
    }
    private void OnTriggerExit(Collider other)
    {
        isOnPressurePlate = false;
       //myDoor.transform.Translate(Vector3.up * doorHeight);
    }
}
