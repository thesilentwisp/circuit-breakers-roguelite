using UnityEngine;


[CreateAssetMenu(menuName = "CardRogue/Card")]
public class CardSO : ScriptableObject
{
    public string id;
    public string displayName;
    [TextArea] public string debugNote;

    public TokenStack[] inputs; //includes EN cost as a token.En input
    public TokenStack[] outputs; //tokens added to pool after resolving 
    public CardAction[] actions; //immediate effects

    [Header("Tags")]
    public bool exhaustOnPlay; //removed from combat after play
    public bool retain; //stays in hand at end of turn
    public int limitedPerTurn = 0; //0 = unlimited

}
