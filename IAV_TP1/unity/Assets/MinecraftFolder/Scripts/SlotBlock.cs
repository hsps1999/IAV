using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotBlock
{
    private int selectedBlock = 0;

    public void setSelectedBlock(int slot)
    {
        this.selectedBlock = slot;
    }

    public int getSelectedBlock()
    {
        return this.selectedBlock;
    }
}
