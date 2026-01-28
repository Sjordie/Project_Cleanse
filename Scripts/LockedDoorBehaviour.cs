using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockedDoorBehaviour : MonoBehaviour
{
    private enum DoorState
    {
        locked,
        closed,
        open
    }

    private DoorState state;
    private GameObject Player;
    public Material OpenedDoor;

    [SerializeField] private PlayerController playerMovement;
    [SerializeField] private ButtonBehaviour buttonBehaviour;
    [SerializeField] private float DoorOpenLength;

    [SerializeField] private float MaxDoorRange = 1.5f;

    private float PlayerDistance;
    public GameObject SlidingDoor;
    [SerializeField] private Vector3 DoorStartPos;
    [SerializeField] private Vector3 DoorEndPos;

    public bool Button1;
    public bool Button2;
    public bool Button3;




    void Start()
    {
        state = DoorState.locked;

        Player = GameObject.FindGameObjectWithTag("Player");

        DoorStartPos = transform.position;
        DoorEndPos = DoorStartPos + transform.right * DoorOpenLength;

        Button1 = false;
        Button2 = false;
    }




    void Update()
    {
        switch (state)
        {
            case DoorState.locked:
                LockedState();
                break;
            case DoorState.closed:
                ClosedState();
                break;
            case DoorState.open:
                OpenState();
                break;
        }

        PlayerDistance = Vector3.Distance(transform.position, Player.transform.position);
    }


    

    void LockedState()
    {
        if (PlayerDistance < MaxDoorRange && Button1 == true && Button2 == true && Button3 == true)
        {
            if (Input.GetKeyDown(KeyCode.E)) 
            {
                Debug.Log("Door opened");
                state = DoorState.open;            
            }
        }
    }





    void ClosedState()
    {
        SlidingDoor.transform.position = Vector3.Lerp(transform.position, DoorStartPos, Time.deltaTime * 4);

        if (Input.GetKeyDown(KeyCode.E) && PlayerDistance < MaxDoorRange)
        {
            transform.position = Vector3.Lerp(transform.position, DoorEndPos, Time.deltaTime * 4);;
            state = DoorState.open;
        }
    }

    void OpenState()
    {
        SlidingDoor.transform.position = Vector3.Lerp(transform.position, DoorEndPos, Time.deltaTime * 4);
        
        if (PlayerDistance > MaxDoorRange * 1.5)
        {
            state = DoorState.closed;
        }

    }
}
