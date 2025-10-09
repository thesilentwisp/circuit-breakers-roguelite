using System;

public enum ActionKind { Damage, Block, Draw, ApplyPoison, ApplyVulnerable, Cleanse, Thorns }

[Serializable]
public struct CardAction
{
    public ActionKind kind;
    public int value; // e.g. dmg 6, block 7, draw 1
    public bool targetenemy; //false = self
}
