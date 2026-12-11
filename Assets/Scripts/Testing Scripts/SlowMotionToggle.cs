using UnityEngine;
using UnityEngine.InputSystem;

public class SlowMotionToggle : MonoBehaviour
{
    void Update()
    {
        // We can use this to test our game in slow motion
        if (Keyboard.current.tKey.isPressed)
        {
            Time.timeScale = Time.timeScale == 1f ? 0.25f : 0.1f;
        }
    }
}
