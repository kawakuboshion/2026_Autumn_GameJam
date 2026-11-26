using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class GateManager : MonoBehaviour
{
    private List<ButtonOperatedGate> gates;
    private List<GateButton> gateButtons;

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        gates = FindObjectsByType<ButtonOperatedGate>().ToList();
        gateButtons = FindObjectsByType<GateButton>().ToList();

        for(int i = 0; i < gateButtons.Count; i++)
        {
            for(int j = 0; j < gates.Count; j++)
            {
                gateButtons[i].OnPressed += gates[j].ChangeDoorState;
            }
        }
    }
}
