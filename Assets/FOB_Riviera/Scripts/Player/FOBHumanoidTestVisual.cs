using UnityEngine;

namespace FOBRiviera
{
    /// <summary>
    /// Builds a lightweight humanoid test body and animates its limbs procedurally.
    /// Attach to the same GameObject as FOBThirdPersonController and CharacterController.
    /// This is a blockout visual, not the final realistic character model.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FOBHumanoidTestVisual : MonoBehaviour
    {
        [Header("Appearance")]
        [SerializeField] private Color skinColor = new Color(0.72f, 0.48f, 0.34f);
        [SerializeField] private Color shirtColor = new Color(0.12f, 0.22f, 0.32f);
        [SerializeField] private Color trousersColor = new Color(0.12f, 0.14f, 0.18f);
        [SerializeField] private Color shoesColor = new Color(0.055f, 0.055f, 0.06f);

        [Header("Animation")]
        [SerializeField] private float walkCycleSpeed = 7f;
        [SerializeField] private float runCycleSpeed = 11f;
        [SerializeField] private float walkSwingAngle = 28f;
        [SerializeField] private float runSwingAngle = 48f;
        [SerializeField] private float animationSmoothing = 12f;

        private CharacterController characterController;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Transform torso;
        private Transform head;
        private float cycle;
        private float currentSwing;
        private bool built;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            BuildBody();
        }

        private void Update()
        {
            if (!built) return;

            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            float inputAmount = Mathf.Clamp01(input.magnitude);
            bool running = Input.GetKey(KeyCode.LeftShift);
            bool grounded = characterController.isGrounded;

            float targetSwing = inputAmount > 0.05f ? (running ? runSwingAngle : walkSwingAngle) : 0f;
            currentSwing = Mathf.Lerp(currentSwing, targetSwing, animationSmoothing * Time.deltaTime);

            if (inputAmount > 0.05f && grounded)
                cycle += Time.deltaTime * (running ? runCycleSpeed : walkCycleSpeed);

            float legWave = Mathf.Sin(cycle) * currentSwing;
            float armWave = -legWave * 0.85f;

            leftLeg.localRotation = Quaternion.Euler(legWave, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-legWave, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(armWave, 0f, 0f);
            rightArm.localRotation = Quaternion.Euler(-armWave, 0f, 0f);

            if (!grounded)
            {
                leftArm.localRotation = Quaternion.Euler(-35f, 0f, -12f);
                rightArm.localRotation = Quaternion.Euler(-35f, 0f, 12f);
                leftLeg.localRotation = Quaternion.Euler(12f, 0f, 0f);
                rightLeg.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            }

            float bob = grounded && inputAmount > 0.05f ? Mathf.Abs(Mathf.Sin(cycle * 2f)) * (running ? 0.045f : 0.022f) : 0f;
            torso.localPosition = new Vector3(0f, 1.08f + bob, 0f);
            head.localPosition = new Vector3(0f, 1.72f + bob, 0f);
        }

        private void BuildBody()
        {
            if (transform.Find("FOB_TestBody") != null) return;

            Transform root = new GameObject("FOB_TestBody").transform;
            root.SetParent(transform, false);

            torso = CreatePart("Torso", PrimitiveType.Capsule, root, new Vector3(0f, 1.08f, 0f),
                new Vector3(0.42f, 0.48f, 0.25f), shirtColor);
            head = CreatePart("Head", PrimitiveType.Sphere, root, new Vector3(0f, 1.72f, 0f),
                new Vector3(0.25f, 0.27f, 0.24f), skinColor);

            leftArm = CreateLimb("LeftArm", root, new Vector3(-0.31f, 1.38f, 0f), new Vector3(0.13f, 0.34f, 0.13f), shirtColor);
            rightArm = CreateLimb("RightArm", root, new Vector3(0.31f, 1.38f, 0f), new Vector3(0.13f, 0.34f, 0.13f), shirtColor);
            leftLeg = CreateLimb("LeftLeg", root, new Vector3(-0.13f, 0.62f, 0f), new Vector3(0.15f, 0.36f, 0.15f), trousersColor);
            rightLeg = CreateLimb("RightLeg", root, new Vector3(0.13f, 0.62f, 0f), new Vector3(0.15f, 0.36f, 0.15f), trousersColor);

            CreatePart("LeftHand", PrimitiveType.Sphere, leftArm, new Vector3(0f, -0.38f, 0f),
                new Vector3(0.12f, 0.12f, 0.12f), skinColor);
            CreatePart("RightHand", PrimitiveType.Sphere, rightArm, new Vector3(0f, -0.38f, 0f),
                new Vector3(0.12f, 0.12f, 0.12f), skinColor);
            CreatePart("LeftFoot", PrimitiveType.Cube, leftLeg, new Vector3(0f, -0.39f, 0.08f),
                new Vector3(0.22f, 0.12f, 0.34f), shoesColor);
            CreatePart("RightFoot", PrimitiveType.Cube, rightLeg, new Vector3(0f, -0.39f, 0.08f),
                new Vector3(0.22f, 0.12f, 0.34f), shoesColor);

            built = true;
        }

        private Transform CreateLimb(string name, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            Transform pivot = new GameObject(name + "Pivot").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = position;
            CreatePart(name, PrimitiveType.Capsule, pivot, new Vector3(0f, -0.25f, 0f), scale, color);
            return pivot;
        }

        private Transform CreatePart(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localRotation = Quaternion.identity;
            part.transform.localScale = scale;

            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null) Destroy(partCollider);

            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(Shader.Find("Standard"));
                renderer.material.color = color;
            }
            return part.transform;
        }
    }
}