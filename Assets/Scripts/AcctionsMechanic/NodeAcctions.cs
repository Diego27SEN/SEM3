using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;


enum Action
{
    Attack,
    Move,
    Defense,
}
public class NodeAcctions
{
    public int Attack = 20;
    public int Defense = 15;
    public int Move = 10;
    public List<Action> actions = new List<Action>() { Action.Move, Action.Attack, Action.Defense };
    
    public int Quantity;
}