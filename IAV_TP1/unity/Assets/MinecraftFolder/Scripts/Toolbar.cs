using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Toolbar : MonoBehaviour
{
    private SlotBlock selectedBlock = new SlotBlock();
    public Image[] toolbarSlots; 
    private int currentSlot = 0;


    public SlotBlock getSlotBlock()
    {
        return this.selectedBlock;
    }

    void Update()
    {
        // Check for scroll wheel input
        float scrollWheel = Input.GetAxis("Mouse ScrollWheel");

        if (scrollWheel != 0)
        {
            // Scroll up
            if (scrollWheel > 0)
            {
                currentSlot--;
                selectedBlock.setSelectedBlock(currentSlot);
                if (currentSlot < 0)
                {
                    currentSlot = toolbarSlots.Length - 1;
                    selectedBlock.setSelectedBlock(currentSlot);
                }
            }
            // Scroll down
            else if (scrollWheel < 0)
            {
                currentSlot++;
                selectedBlock.setSelectedBlock(currentSlot);
                if (currentSlot >= toolbarSlots.Length)
                {
                    currentSlot = 0;
                    selectedBlock.setSelectedBlock(currentSlot);
                }
            }

            // Update the selected slot
            UpdateSelectedSlot();
        }
    }
    

   void UpdateSelectedSlot()
    {
        for (int i = 0; i < toolbarSlots.Length; i++)
        {
            if (i == currentSlot)
            {
                toolbarSlots[i].color = Color.white;
            }
            else
            {
                toolbarSlots[i].color = Color.black;
            }
        }
    }
}

