using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoorBehaviour : MonoBehaviour
{
    private enum DoorState
    {
        locked,
        closed,
        open
    }

    private DoorState state;
    private GameObject Player;

    [SerializeField] private PlayerController playerMovement;
    [SerializeField] private ButtonBehaviour buttonBehaviour;
    [SerializeField] private float DoorOpenLength;

    [SerializeField] private float MaxDoorRange = 1.5f;

    private float PlayerDistance;
    public GameObject SlidingDoor;
    [SerializeField] private Vector3 DoorStartPos;
    [SerializeField] private Vector3 DoorEndPos;



    void Start()
    {
        state = DoorState.locked;

        Player = GameObject.FindGameObjectWithTag("Player");

        // Bepaalt hoe de deur beweegt als deze opent en sluit
        DoorStartPos = transform.position;
        DoorEndPos = DoorStartPos + transform.right * DoorOpenLength;
    }

    void Update()
    {
        // Voert functie uit wanneer deze word geactiveerd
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
        
        // Checkt afstand tussen de speler en de deur
        PlayerDistance = Vector3.Distance(transform.position, Player.transform.position);

    }


    // Voert de deur openen functie uit als de speler in de buurt van de deur staat en op "E" drukt
    void LockedState()
    {
        if (PlayerDistance < MaxDoorRange)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Door opened");
                state = DoorState.open;
            }
        }
    }


    // Opent de deur als de speler in de buurt van de deur staat
    void ClosedState()
    {
        SlidingDoor.transform.position = Vector3.Lerp(transform.position, DoorStartPos, Time.deltaTime * 4);

        if (Input.GetKeyDown(KeyCode.E) && PlayerDistance < MaxDoorRange)
        {
            transform.position = Vector3.Lerp(transform.position, DoorEndPos, Time.deltaTime * 4);
            Debug.Log("Door opened");
            state = DoorState.open;
        }
    }


    // Opent de deur en sluit deze als de speler uit de buurt van de deur staat
    void OpenState()
    {
        SlidingDoor.transform.position = Vector3.Lerp(transform.position, DoorEndPos, Time.deltaTime * 4);

        if (PlayerDistance > MaxDoorRange * 1.5)
        {
            Debug.Log("Door closed");
            state = DoorState.closed;
        }

    }

}