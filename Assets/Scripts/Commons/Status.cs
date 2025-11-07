using UnityEngine;

namespace Main.Common
{
    public enum Status
    {
        Bleed, // Stack enouth of them (depends on the type of enemy: small, big, boss) and remove all stacks and apply a % of the enemy health as damage
        Poison, // Every second apply damage equals to 10x the number of stacks and remove one stack
        Burn,
        Freeze,
    }
}