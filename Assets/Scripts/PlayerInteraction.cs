using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RopuchNightShift
{
    /// <summary>
    /// Handles center-screen raycast interaction ([E] / LMB), direct customer refusal ([Q]),
    /// single-item carry system with 3D hand props, and contextual Polish HUD prompts.
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Raycast")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float interactRange = 3.2f;
        [SerializeField] private LayerMask interactMask = ~0;

        [Header("Carry System")]
        [SerializeField] private Transform handAnchor;

        public CarriedItemType HeldItem { get; private set; } = CarriedItemType.None;
        public Camera PlayerCamera => playerCamera;

        private readonly Dictionary<CarriedItemType, GameObject> _handVisuals = new Dictionary<CarriedItemType, GameObject>();

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>();
            }
            BuildHandVisuals();
            RefreshHandVisual();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                UIManager.Instance?.SetInteractionPrompt("", false);
                return;
            }

            if (Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame && HeldItem != CarriedItemType.None)
            {
                ClearHeldItem();
                ProceduralAudioBank.Instance?.PlayOneShot(ProceduralAudioBank.Instance.ClickClip, 0.35f);
                UIManager.Instance?.ShowToast("Odłożono przedmiot.", 1.8f);
            }

            RaycastHit hit;
            IInteractable target = FindTarget(out hit);
            CustomerAI customerTarget = hit.collider != null ? hit.collider.GetComponentInParent<CustomerAI>() : null;

            if (target != null)
            {
                string prompt = target.GetPrompt(this);
                if (customerTarget != null && customerTarget.CanInteractAtCounter)
                {
                    prompt += "\n[Q] Odmów obsługi";
                }
                UIManager.Instance?.SetInteractionPrompt(prompt, true);

                bool interactPressed = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                                    || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked);

                if (interactPressed)
                {
                    target.Interact(this);
                }

                if (customerTarget != null && customerTarget.CanInteractAtCounter && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
                {
                    customerTarget.RefuseService();
                }
            }
            else
            {
                UIManager.Instance?.SetInteractionPrompt("", false);
            }
        }

        private IInteractable FindTarget(out RaycastHit hit)
        {
            hit = default;
            if (playerCamera == null) return null;

            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out hit, interactRange, interactMask, QueryTriggerInteraction.Collide))
            {
                if (hit.collider.transform.IsChildOf(transform)) return null;
                return hit.collider.GetComponentInParent<IInteractable>();
            }
            return null;
        }

        public bool TryPickUpItem(CarriedItemType item)
        {
            if (HeldItem != CarriedItemType.None)
            {
                UIManager.Instance?.ShowToast($"Masz już zajęte ręce ({ItemHelper.GetPolishName(HeldItem)}). Wyrzuć do kosza lub naciśnij [G].", 2.5f);
                return false;
            }
            SetHeldItem(item);
            return true;
        }

        public void SetHeldItem(CarriedItemType item)
        {
            HeldItem = item;
            RefreshHandVisual();
            UIManager.Instance?.UpdateHeldItem(HeldItem);
            ProceduralAudioBank.Instance?.PlayOneShot(ProceduralAudioBank.Instance.ClickClip, 0.4f);
        }

        public void ClearHeldItem()
        {
            HeldItem = CarriedItemType.None;
            RefreshHandVisual();
            UIManager.Instance?.UpdateHeldItem(HeldItem);
        }

        private void RefreshHandVisual()
        {
            foreach (var kvp in _handVisuals)
            {
                if (kvp.Value != null)
                {
                    kvp.Value.SetActive(kvp.Key == HeldItem);
                }
            }
        }

        private void BuildHandVisuals()
        {
            if (handAnchor == null)
            {
                GameObject anchor = new GameObject("HandAnchor");
                anchor.transform.SetParent(playerCamera != null ? playerCamera.transform : transform, false);
                anchor.transform.localPosition = new Vector3(0.32f, -0.26f, 0.52f);
                anchor.transform.localRotation = Quaternion.Euler(8f, -15f, 0f);
                handAnchor = anchor.transform;
            }

            CreateHandBox(CarriedItemType.RawFries, new Vector3(0.14f, 0.16f, 0.10f), new Color(0.88f, 0.80f, 0.45f));
            CreateHandBox(CarriedItemType.CookedFries, new Vector3(0.15f, 0.18f, 0.10f), new Color(0.95f, 0.72f, 0.18f));
            CreateHandBox(CarriedItemType.BurntFries, new Vector3(0.14f, 0.16f, 0.10f), new Color(0.12f, 0.10f, 0.10f));

            CreateHandBox(CarriedItemType.RawHotDog, new Vector3(0.08f, 0.07f, 0.22f), new Color(0.82f, 0.48f, 0.42f));
            CreateHandBox(CarriedItemType.CookedHotDog, new Vector3(0.10f, 0.09f, 0.24f), new Color(0.76f, 0.42f, 0.16f));
            CreateHandBox(CarriedItemType.BurntHotDog, new Vector3(0.09f, 0.08f, 0.22f), new Color(0.10f, 0.09f, 0.09f));

            CreateHandCylinder(CarriedItemType.Soda, new Vector3(0.07f, 0.09f, 0.07f), new Color(0.12f, 0.65f, 0.28f));

            // Tainted backroom meat: dark rotting crimson with sickly sheen
            GameObject meat = CreateHandBox(CarriedItemType.TaintedMeat, new Vector3(0.18f, 0.09f, 0.16f), new Color(0.38f, 0.05f, 0.06f));
            Renderer meatRend = meat.GetComponent<Renderer>();
            if (meatRend != null)
            {
                meatRend.material.EnableKeyword("_EMISSION");
                meatRend.material.SetColor("_EmissionColor", new Color(0.28f, 0.02f, 0.02f));
            }

            // Mop: tall wooden handle + head
            GameObject mopRoot = new GameObject("Hand_Mop");
            mopRoot.transform.SetParent(handAnchor, false);
            mopRoot.transform.localPosition = new Vector3(0.04f, -0.15f, 0.1f);
            mopRoot.transform.localRotation = Quaternion.Euler(-28f, 0f, 6f);
            GameObject stick = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(stick.GetComponent<Collider>());
            stick.transform.SetParent(mopRoot.transform, false);
            stick.transform.localScale = new Vector3(0.03f, 0.45f, 0.03f);
            ApplySimpleColor(stick, new Color(0.55f, 0.38f, 0.22f));
            GameObject mopHead = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(mopHead.GetComponent<Collider>());
            mopHead.transform.SetParent(mopRoot.transform, false);
            mopHead.transform.localPosition = new Vector3(0f, -0.46f, 0f);
            mopHead.transform.localScale = new Vector3(0.24f, 0.08f, 0.14f);
            ApplySimpleColor(mopHead, new Color(0.78f, 0.78f, 0.72f));
            _handVisuals[CarriedItemType.Mop] = mopRoot;

            CreateHandBox(CarriedItemType.SupplyBox, new Vector3(0.28f, 0.22f, 0.24f), new Color(0.62f, 0.46f, 0.28f));
            CreateHandCylinder(CarriedItemType.TrashBag, new Vector3(0.22f, 0.22f, 0.22f), new Color(0.08f, 0.09f, 0.11f));
        }

        private GameObject CreateHandBox(CarriedItemType type, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Hand_" + type;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(handAnchor, false);
            go.transform.localScale = scale;
            ApplySimpleColor(go, color);
            _handVisuals[type] = go;
            return go;
        }

        private GameObject CreateHandCylinder(CarriedItemType type, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Hand_" + type;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(handAnchor, false);
            go.transform.localScale = scale;
            ApplySimpleColor(go, color);
            _handVisuals[type] = go;
            return go;
        }

        private void ApplySimpleColor(GameObject go, Color color)
        {
            Renderer r = go.GetComponent<Renderer>();
            if (r == null) return;
            Shader urp = Shader.Find("Universal Render Pipeline/Lit");
            if (urp != null) r.material = new Material(urp);
            r.material.color = color;
            if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", color);
        }
    }
}
