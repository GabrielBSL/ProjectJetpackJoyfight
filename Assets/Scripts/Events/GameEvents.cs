using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AG.Events
{
    public static class GameEvents
    {
        /// <summary>
        /// (max energy, current energy)
        /// </summary>
        public static Action<float, float> onWeaponEnergyUpdate;
    }
}
