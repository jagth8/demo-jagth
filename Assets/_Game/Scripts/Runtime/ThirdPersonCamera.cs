using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Kamera z góry, jak w Fantasy Life: stały kąt, płynnie podąża za postacią i nie reaguje na ruch myszy.
    // Q / E obracają widok, kółko myszy albo PageUp / PageDown przybliżają i oddalają.
    // Pad: prawy drążek w bok obraca, w górę i w dół przybliża.
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Range(20f, 80f)] private float pitch = 55f;
        [SerializeField, Min(2f)] private float distance = 12f;
        [SerializeField, Min(2f)] private float minDistance = 6f;
        [SerializeField, Min(3f)] private float maxDistance = 22f;
        [SerializeField] private float focusHeight = 1f;
        [SerializeField, Min(0f)] private float rotateSpeed = 90f;
        [SerializeField, Min(0f)] private float zoomSpeed = 10f;
        [SerializeField, Min(0f)] private float followSmoothing = 8f;

        private float yaw;
        private Vector3 focus;

        // Kierunek, w którym patrzy kamera (obrót wokół osi pionowej). Postać chodzi względem niego.
        public float Yaw => yaw;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void Start()
        {
            if (target != null)
                focus = target.position + Vector3.up * focusHeight;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            Gamepad pad = Gamepad.current;

            float rotate = 0f;
            float zoom = 0f;
            if (keyboard != null)
            {
                if (keyboard[Key.E].isPressed) rotate += 1f;
                if (keyboard[Key.Q].isPressed) rotate -= 1f;
                if (keyboard[Key.PageDown].isPressed) zoom += 1f;
                if (keyboard[Key.PageUp].isPressed) zoom -= 1f;
            }
            if (pad != null)
            {
                Vector2 stick = pad.rightStick.ReadValue();
                if (Mathf.Abs(stick.x) > 0.3f) rotate += stick.x;
                if (Mathf.Abs(stick.y) > 0.3f) zoom -= stick.y;
            }

            yaw += rotate * rotateSpeed * Time.deltaTime;
            distance += zoom * zoomSpeed * Time.deltaTime;
            if (mouse != null)
                distance -= mouse.scroll.ReadValue().y * 0.01f;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            Vector3 wanted = target.position + Vector3.up * focusHeight;
            float blend = 1f - Mathf.Exp(-followSmoothing * Time.deltaTime);
            focus = Vector3.Lerp(focus, wanted, blend);

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            transform.position = focus - rotation * Vector3.forward * distance;
            transform.rotation = rotation;
        }
    }
}
