using System;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpenedBySwitch : MonoBehaviour
{
    public List<DoorSwitch> doorSwitches = new List<DoorSwitch>();

    public Door door;

    public bool allSwitchesActive = false;

    void Start()
    {
        foreach (DoorSwitch doorSwitch in doorSwitches)
        {
            doorSwitch.AnnounceSwitchActive += CheckAllSwitchesActive;
        }
    }

    private void CheckAllSwitchesActive(bool switchIsActive)
    {
        if (switchIsActive)
        {
            if (ReturnAllSwitchesActive())
            {
                door.OpenDoor();
            }
        }
        else
        {
            allSwitchesActive = false;
            door.CloseDoor();
        }
    }

    public bool ReturnAllSwitchesActive()
    {
        foreach (DoorSwitch doorSwitch in doorSwitches)
        {
            if (!doorSwitch.switchActive)
            {
                allSwitchesActive = false;
                return false;
            }
        }

        allSwitchesActive = true;
        return true;
    }

    private void OnDestroy()
    {
        foreach (DoorSwitch doorSwitch in doorSwitches)
        {
            doorSwitch.AnnounceSwitchActive -= CheckAllSwitchesActive;
        }
    }
}