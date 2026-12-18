using UnityEngine;
using UnityEngine.InputSystem;

namespace Section3.PostProcess
{
    public class CharacterKeyboardMover : MonoBehaviour
    {
        [Header("移動の速さ")]
        [SerializeField] float speed = 3f;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            var input = Vector3.zero;
            if (keyboard.wKey.isPressed) input.z += 1f;
            if (keyboard.sKey.isPressed) input.z -= 1f;
            if (keyboard.dKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed) input.x -= 1f;
            transform.position += Vector3.ClampMagnitude(input, 1f) * (speed * Time.deltaTime);
        }
    }
}