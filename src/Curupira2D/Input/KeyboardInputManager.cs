using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Curupira2D.Input
{
    public class KeyboardInputManager
    {
        public KeyboardState KeyboardState { get; private set; } = Keyboard.GetState();
        public KeyboardState OldKeyboardState { get; private set; } = Keyboard.GetState();

        public void Begin() => KeyboardState = Keyboard.GetState();

        public void End() => OldKeyboardState = KeyboardState;

        /// <summary>
        /// Determines if a Key is currently pressed down
        /// </summary>
        /// <param name="key"><see cref="Keys"/></param>
        /// <returns>Boolean</returns>
        public bool IsKeyDown(Keys key) => KeyboardState.IsKeyDown(key);

        /// <summary>
        /// Determines if a Key is currently not pressed this frame
        /// </summary>
        /// <param name="key"><see cref="Keys"/></param>
        /// <returns>Boolean</returns>
        public bool IsKeyUp(Keys key) => KeyboardState.IsKeyUp(key);

        /// <summary>
        /// Determines if a Key was just pressed this frame
        /// </summary>
        /// <param name="key"><see cref="Keys"/></param>
        /// <returns>Boolean</returns>
        public bool IsKeyPressed(Keys key) => KeyboardState.IsKeyDown(key) && OldKeyboardState.IsKeyUp(key);

        /// <summary>
        /// Determines if a Key was just released this frame
        /// </summary>
        /// <param name="key"><see cref="Keys"/></param>
        /// <returns>Boolean</returns>
        public bool IsKeyReleased(Keys key) => KeyboardState.IsKeyUp(key) && OldKeyboardState.IsKeyDown(key);

        /// <summary>
        /// Gets a direction vector from the specified movement keys
        /// </summary>
        /// <remarks>Opposing keys cancel each other. Diagonal directions are not normalized.</remarks>
        /// <param name="upKey">The key that moves the direction upward.</param>
        /// <param name="downKey">The key that moves the direction downward.</param>
        /// <param name="leftKey">The key that moves the direction left.</param>
        /// <param name="rightKey">The key that moves the direction right.</param>
        /// <returns>A vector whose X component indicates horizontal direction and whose Y component indicates vertical
        /// direction.</returns>
        public Vector2 GetDirectionFromKeys(Keys upKey, Keys downKey, Keys leftKey, Keys rightKey)
        {
            var direction = Vector2.Zero;
            if (IsKeyDown(upKey))
                direction.Y -= 1f;

            if (IsKeyDown(downKey))
                direction.Y += 1f;

            if (IsKeyDown(leftKey))
                direction.X -= 1f;

            if (IsKeyDown(rightKey))
                direction.X += 1f;

            return direction;
        }
    }
}
