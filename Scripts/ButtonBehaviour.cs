using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ButtonBehaviour : MonoBehaviour
{
    public float ButtonCount;
    public GameObject Button;
    public GameObject SlidingDoor;
    private float playerDistanceButton1;
    private float playerDistanceButton2;
    private float playerDistanceButton3;
    public Light ButtonLight1;
    public Light ButtonLight2;
    public Light ButtonLight3;
    public Material ButtonRed;
    public Material ButtonGreen;
    public LockedDoorBehaviour DoorBehaviour;

    [SerializeField] private float MaxButtonRange;

    public GameObject[] buttons;
    public GameObject[] keyLights;

    [SerializeField] private AudioSource buttonSound;


    void Start()
    {
        DoorBehaviour = SlidingDoor.GetComponent<LockedDoorBehaviour>();
    }



    void Update()
    {
        playerDistanceButton1 = Vector3.Distance(transform.position, buttons[0].transform.position);

        if (playerDistanceButton1 < MaxButtonRange && DoorBehaviour.Button1 == false)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                buttons[0].GetComponent<MeshRenderer>().material = ButtonGreen;
                keyLights[0].GetComponent<MeshRenderer>().material = ButtonGreen;
                ButtonLight1.color = Color.green;

                DoorBehaviour.Button1 = true;
                ButtonCount++;
                buttonSound.Play();
            }
        }



        playerDistanceButton2 = Vector3.Distance(transform.position, buttons[1].transform.position);

        if (playerDistanceButton2 < MaxButtonRange && DoorBehaviour.Button2 == false)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                buttons[1].GetComponent<MeshRenderer>().material = ButtonGreen;
                keyLights[1].GetComponent<MeshRenderer>().material = ButtonGreen;
                ButtonLight2.color = Color.green;

                DoorBehaviour.Button2 = true;
                ButtonCount++;
                Debug.Log("button 2 activated");
                buttonSound.Play();
            }
        }

        playerDistanceButton3 = Vector3.Distance(transform.position, buttons[2].transform.position);
        
        if (playerDistanceButton3 < MaxButtonRange && DoorBehaviour.Button3 == false)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                buttons[2].GetComponent<MeshRenderer>().material = ButtonGreen;
                keyLights[2].GetComponent<MeshRenderer>().material = ButtonGreen;
                ButtonLight3.color = Color.green;

                DoorBehaviour.Button3 = true;
                ButtonCount++;
                Debug.Log("button 3 activated");
                buttonSound.Play();
            }
        }


    }
}
