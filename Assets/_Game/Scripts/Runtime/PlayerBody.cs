using UnityEngine;

namespace Gra
{
    // Prosta postać z klocków: tułów, głowa, dwie ręce i dwie nogi. Składa się sama w czasie gry,
    // a PlayerController co klatkę mówi jej, czy chodzi, atakuje albo robi przewrotkę.
    public class PlayerBody : MonoBehaviour
    {
        [SerializeField] private Color bodyColor = new Color(0.3f, 0.5f, 0.95f);
        [SerializeField] private Color skinColor = new Color(1f, 0.8f, 0.65f);
        [SerializeField] private Color limbColor = new Color(0.2f, 0.3f, 0.7f);

        private const float CenterHeight = 0.9f;

        private Transform pivot;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private float walkPhase;

        private void Awake()
        {
            pivot = new GameObject("Model").transform;
            pivot.SetParent(transform, false);
            pivot.localPosition = new Vector3(0f, CenterHeight, 0f);

            MakePart("Tułów", PrimitiveType.Cube, new Vector3(0f, 1.05f, 0f), new Vector3(0.5f, 0.7f, 0.3f), bodyColor, pivot);
            MakePart("Głowa", PrimitiveType.Sphere, new Vector3(0f, 1.6f, 0f), new Vector3(0.32f, 0.32f, 0.32f), skinColor, pivot);
            leftArm = MakeLimb("RękaL", new Vector3(-0.37f, 1.35f, 0f), new Vector3(0.14f, 0.6f, 0.14f), 0.3f, skinColor);
            rightArm = MakeLimb("RękaP", new Vector3(0.37f, 1.35f, 0f), new Vector3(0.14f, 0.6f, 0.14f), 0.3f, skinColor);
            leftLeg = MakeLimb("NogaL", new Vector3(-0.14f, 0.7f, 0f), new Vector3(0.18f, 0.7f, 0.18f), 0.35f, limbColor);
            rightLeg = MakeLimb("NogaP", new Vector3(0.14f, 0.7f, 0f), new Vector3(0.18f, 0.7f, 0.18f), 0.35f, limbColor);
        }

        // Tworzy staw (pusty obiekt w ramieniu/biodrze) i kończynę zwisającą w dół od niego.
        private Transform MakeLimb(string jointName, Vector3 jointPositionFromFeet, Vector3 size, float halfDrop, Color color)
        {
            var joint = new GameObject(jointName).transform;
            joint.SetParent(pivot, false);
            joint.localPosition = jointPositionFromFeet - new Vector3(0f, CenterHeight, 0f);
            MakePart("Kość", PrimitiveType.Cube, new Vector3(0f, -halfDrop, 0f), size, color, joint, true);
            return joint;
        }

        private void MakePart(string partName, PrimitiveType type, Vector3 position, Vector3 scale, Color color, Transform parent, bool local = false)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName;
            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null)
                Destroy(partCollider);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = local ? position : position - new Vector3(0f, CenterHeight, 0f);
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().material.color = color;
        }

        // moveAmount 0..1, attackProgress 0..1 albo ujemne gdy brak ataku, rollProgress 0..1 albo ujemne gdy brak przewrotki.
        public void Tick(float moveAmount, float attackProgress, float rollProgress, float deltaTime)
        {
            if (pivot == null)
                return;

            if (rollProgress >= 0f)
            {
                pivot.localRotation = Quaternion.Euler(rollProgress * 360f, 0f, 0f);
                leftArm.localRotation = Quaternion.Euler(-100f, 0f, 0f);
                rightArm.localRotation = Quaternion.Euler(-100f, 0f, 0f);
                leftLeg.localRotation = Quaternion.Euler(-80f, 0f, 0f);
                rightLeg.localRotation = Quaternion.Euler(-80f, 0f, 0f);
                return;
            }

            pivot.localRotation = Quaternion.identity;
            walkPhase += moveAmount * 9f * deltaTime;
            float swing = Mathf.Sin(walkPhase) * 40f * moveAmount;

            leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);

            float rightArmAngle = swing;
            if (attackProgress >= 0f)
                rightArmAngle = -Mathf.Sin(attackProgress * Mathf.PI) * 130f;
            rightArm.localRotation = Quaternion.Euler(rightArmAngle, 0f, 0f);
        }
    }
}
