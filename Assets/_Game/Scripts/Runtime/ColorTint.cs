using UnityEngine;

namespace Gra
{
    // Barwi obiekt w czasie gry (kolor nie jest zapisany w scenie jako osobny materiał).
    public class ColorTint : MonoBehaviour
    {
        [SerializeField] private Color color = Color.white;

        private void Awake()
        {
            Apply(color);
        }

        public void Apply(Color value)
        {
            color = value;
            foreach (Renderer rendererComponent in GetComponentsInChildren<Renderer>())
                rendererComponent.material.color = value;
        }
    }
}
