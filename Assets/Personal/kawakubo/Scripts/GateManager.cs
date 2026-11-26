using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class GateManager : MonoBehaviour
{
    private List<ButtonOperatedGate> gates;
    private List<GateButton> gateButtons;

    public void Initialize()
    {
        gates = FindObjectsByType<ButtonOperatedGate>().ToList();
        gateButtons = FindObjectsByType<GateButton>().ToList();

        for(int i = 0; i < gateButtons.Count; i++)
        {
            List<ButtonOperatedGate> sameTypes = gates.Where(x => x.type == gateButtons[i].type).ToList();
            for(int j = 0; j < sameTypes.Count; j++)
            {
                gateButtons[i].OnPressed += sameTypes[j].ChangeDoorState;
            }

            List<GateButton> buttons = gateButtons.Where(x => x.type == gateButtons[i].type).ToList();
            for(int j = 0; j < buttons.Count; j++)
            {
                if (gateButtons[i] != buttons[j])
                {
                    gateButtons[i].OnPressed += ( _ => buttons[j].canPress = false);
                }
            }
        }
    }
}
