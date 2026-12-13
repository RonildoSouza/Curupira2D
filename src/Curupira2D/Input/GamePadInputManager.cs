using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Curupira2D.Input
{
    public class GamePadInputManager
    {
        public Dictionary<PlayerIndex, GamePadState> GamePadStates { get; private set; } = [];
        public Dictionary<PlayerIndex, GamePadState> OldGamePadStates { get; private set; } = [];

        public void Begin(uint totalInputPlayers = 1)
        {
            if (totalInputPlayers > Enum.GetValues<PlayerIndex>().Length)
                throw new ArgumentOutOfRangeException($"The value provided for {nameof(totalInputPlayers)} exceeds the number of available player indices ({Enum.GetValues<PlayerIndex>().Length}).");

            for (uint i = 0; i < totalInputPlayers; i++)
            {
                var playerIndex = (PlayerIndex)i;
                GamePadStates[playerIndex] = GamePad.GetState(playerIndex);
            }
        }

        public void End()
        {
            foreach (var kvp in GamePadStates)
                OldGamePadStates[kvp.Key] = kvp.Value;
        }

        /// <summary>
        /// Returns if the Player One gamepad is connected or not.
        /// </summary>
        /// <returns>Boolean</returns>
        public bool IsGamepadConnected(PlayerIndex playerIndex = PlayerIndex.One) => GamePadStates[playerIndex].IsConnected;

        /// <summary>
        /// Determines if a Button is currently pressed down this frame
        /// </summary>
        /// <param name="button"><see cref="Buttons"/></param>
        /// <returns>Boolean</returns>
        public bool IsButtonDown(Buttons button, PlayerIndex playerIndex = PlayerIndex.One) => GamePadStates[playerIndex].IsButtonDown(button);

        /// <summary>
        /// Determines if a Button is currently not pressed this frame
        /// </summary>
        /// <param name="button"><see cref="Buttons"/></param>
        /// <returns>Boolean</returns>
        public bool IsButtonUp(Buttons button, PlayerIndex playerIndex = PlayerIndex.One) => GamePadStates[playerIndex].IsButtonUp(button);

        /// <summary>
        /// Determines if a Button was just pressed this frame.
        /// </summary>
        /// <param name="button"><see cref="Buttons"/></param>
        /// <returns>Boolean</returns>
        public bool IsButtonPressed(Buttons button, PlayerIndex playerIndex = PlayerIndex.One) => GamePadStates[playerIndex].IsButtonDown(button) && OldGamePadStates[playerIndex].IsButtonUp(button);

        /// <summary>
        /// Determines if a Button was just released this frame.
        /// </summary>
        /// <param name="button"><see cref="Buttons"/></param>
        /// <returns>Boolean</returns>
        public bool IsButtonReleased(Buttons button, PlayerIndex playerIndex = PlayerIndex.One) => GamePadStates[playerIndex].IsButtonUp(button) && OldGamePadStates[playerIndex].IsButtonDown(button);

        /// <summary>
        /// Gets how much the specified Trigger is currently compressed as a value between 0 and 1.
        /// </summary>
        /// <param name="trigger"><see cref="Triggers"/></param>
        /// <returns>A value from 0.0f to 1.0f</returns>
        public float GetTriggerState(Triggers trigger, PlayerIndex playerIndex = PlayerIndex.One) => trigger == Triggers.Left ? GamePadStates[playerIndex].Triggers.Left : GamePadStates[playerIndex].Triggers.Right;

        /// <summary>
        /// Gets a Vector of how much the specified Thumbstick is pressed in the x and y direction.
        /// </summary>
        /// <param name="stick"><see cref="Thumbsticks"/></param>
        /// <returns>A <see cref="Vector2"/> indicating the current position of the stick</returns>
        public Vector2 GetThumbstickState(Thumbsticks stick, PlayerIndex playerIndex = PlayerIndex.One) => stick == Thumbsticks.Left ? GamePadStates[playerIndex].ThumbSticks.Left : GamePadStates[playerIndex].ThumbSticks.Right;
    }

    public enum Triggers
    {
        Left,
        Right,
    }

    public enum Thumbsticks
    {
        Left,
        Right,
    }
}
