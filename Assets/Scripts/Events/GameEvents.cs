using System;
using UnityEngine;

namespace Main.Events
{
    public static class GameEvents
    {

        /// <summary>
        /// Informs the current main camera
        /// (Main Camera component)
        /// </summary>
        public static Action<Camera> onMainCameraUpdate;

        /// <summary>
        /// Informs the transform for the camera to follow
        /// (tranform to follow)
        /// </summary>
        public static Action<Transform> onCameraFollowUpdate;

        /// <summary>
        /// Informs the current energy state
        /// (is reloading, max energy, current energy)
        /// </summary>
        public static Action<bool, float, float> onWeaponEnergyUpdate;

        /// <summary>
        /// Informs when the player pressed the "switch weapon" button
        /// </summary>
        public static Action onWeaponSwitchCommand;

        /// <summary>
        /// Informs when the player pressed the "consumable" button
        /// </summary>
        public static Action onUseConsumableCommand;

        /// <summary>
        /// Informs when the player pressed the "ability" button
        /// </summary>
        public static Action onUseAbilityCommand;

        /// <summary>
        /// Informs when the player pressed the "interaction" button
        /// </summary>
        public static Action onInteractionCommand;

        /// <summary>
        /// Informs the current cooldown timer divided by the ability cooldown
        /// </summary>
        public static Action<float> onAbilityCooldown;

        /// <summary>
        /// Passes the sprite of the current weapon
        /// (Weapon sprite, Crosshair frame, Crosshair intern)
        /// </summary>
        public static Action<Sprite, Sprite, Sprite> onWeaponSwitchUpdate;

        /// <summary>
        /// (if any enemy was detected, enemy transform.position)
        /// If no enemy detected, Vector2.negativeInfinity is passed
        /// </summary>
        public static Action<bool, Vector2> onClosestEnemyPosition;

        /// <summary>
        /// (current direction)
        /// </summary>
        public static Action<Vector2> onStickMovement;

        /// <summary>
        /// (Current impulse button action)
        /// </summary>
        public static Action<bool> onImpulseButtonStatus;

        /// <summary>
        /// (Is player in a interaction area)
        /// </summary>
        public static Action<bool> onInteractableDetected;

        /// <summary>
        /// (consumable sprite)
        /// </summary>
        public static Action<Sprite> onPlayerConsumableUpdate;

        /// <summary>
        /// (ability sprite)
        /// </summary>
        public static Action<Sprite> onPlayerAbilityUpdate;

        /// <summary>
        /// (current health, max health)
        /// </summary>
        public static Action<float, float> onPlayerHealthUpdate;

        /// <summary>
        /// (amount of coins to add)
        /// </summary>
        public static Action<int> onAddCoins;

        /// <summary>
        /// (current amount of coins the player have)
        /// </summary>
        public static Action<int> onCoinsUpdate;
    }
}
