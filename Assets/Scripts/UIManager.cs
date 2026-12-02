using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RopuchNightShift
{
    /// <summary>
    /// Retro VHS / convenience store HUD: shift clock, subtle boss warning indicator,
    /// contextual interaction prompt, customer dialogue box, horror static vignette,
    /// and end-of-shift screens with Restart button.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI clockText;
        [SerializeField] private Image firedFillBar;
        [SerializeField] private TextMeshProUGUI firedWarningText;
        [SerializeField] private TextMeshProUGUI choresText;
        [SerializeField] private TextMeshProUGUI heldItemText;
        [SerializeField] private TextMeshProUGUI promptText;
        [SerializeField] private Image crosshairImage;

        [Header("Dialogue & Toast")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TextMeshProUGUI dialogueSpeakerText;
        [SerializeField] private TextMeshProUGUI dialogueBodyText;
        [SerializeField] private TextMeshProUGUI toastText;

        [Header("Horror Overlay")]
        [SerializeField] private Image horrorVignetteImage;
        [SerializeField] private RawImage staticNoiseOverlay;

        [Header("End-of-Shift Panels")]
        [SerializeField] private GameObject firedEndPanel;
        [SerializeField] private TextMeshProUGUI firedReasonText;
        [SerializeField] private GameObject monsterEndPanel;
        [SerializeField] private GameObject victoryEndPanel;

        private float _toastTimer;
        private Texture2D _noiseTex;
        private string _activeDialogueRaw = "";
        private bool _activeDialogueGlitch;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            GenerateNoiseTexture();
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (firedEndPanel != null) firedEndPanel.SetActive(false);
            if (monsterEndPanel != null) monsterEndPanel.SetActive(false);
            if (victoryEndPanel != null) victoryEndPanel.SetActive(false);
            if (toastText != null) toastText.text = "";
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.deltaTime;
                if (_toastTimer <= 0f && toastText != null)
                {
                    toastText.text = "";
                }
            }

            // Animate static UV offset & subtle glitch text if Mimic is speaking
            if (staticNoiseOverlay != null && staticNoiseOverlay.gameObject.activeSelf)
            {
                staticNoiseOverlay.uvRect = new Rect(Random.value, Random.value, 1.5f, 1.5f);
            }

            if (_activeDialogueGlitch && dialoguePanel != null && dialoguePanel.activeSelf && dialogueBodyText != null)
            {
                if (Random.value < 0.08f)
                {
                    dialogueBodyText.text = CorruptString(_activeDialogueRaw, 0.14f);
                }
                else if (Random.value < 0.25f)
                {
                    dialogueBodyText.text = _activeDialogueRaw;
                }
            }
        }

        public void UpdateShiftClock(string clockStr)
        {
            if (clockText != null)
            {
                clockText.text = $"ROPUCH // {clockStr}";
            }
        }

        public void UpdateMeters(float firedMeter, float threatLevel, bool horrorBurst)
        {
            if (firedFillBar != null)
            {
                firedFillBar.fillAmount = Mathf.Clamp01(firedMeter / 100f);
                firedFillBar.color = Color.Lerp(new Color(0.85f, 0.65f, 0.15f), new Color(0.9f, 0.15f, 0.15f), firedMeter / 100f);
            }

            if (firedWarningText != null)
            {
                firedWarningText.text = firedMeter >= 70f
                    ? $"UWAGA SZEFA: {Mathf.RoundToInt(firedMeter)}% (RYZYKO ZWOLNIENIA!)"
                    : $"Niezadowolenie szefa: {Mathf.RoundToInt(firedMeter)}%";
            }

            float t = Mathf.Clamp01(threatLevel / 100f);
            if (horrorVignetteImage != null)
            {
                float pulse = horrorBurst ? 0.45f : (Mathf.Sin(Time.time * 3.5f) * 0.05f + 0.05f) * t;
                Color c = horrorVignetteImage.color;
                c.a = Mathf.Clamp01(t * 0.52f + pulse);
                horrorVignetteImage.color = c;
            }

            if (staticNoiseOverlay != null)
            {
                float alpha = horrorBurst ? 0.26f : Mathf.Max(0f, (t - 0.2f) * 0.22f);
                staticNoiseOverlay.gameObject.SetActive(alpha > 0.01f);
                Color sc = staticNoiseOverlay.color;
                sc.a = alpha;
                staticNoiseOverlay.color = sc;
            }
        }

        public void UpdateChoresStatus(int activeChores, string nextHint)
        {
            if (choresText == null) return;
            if (activeChores <= 0)
            {
                choresText.text = "Sklep czysty • Pilnuj kasy";
                choresText.color = new Color(0.65f, 0.92f, 0.72f);
            }
            else
            {
                choresText.text = $"Zadania ({activeChores}): {nextHint}";
                choresText.color = new Color(0.98f, 0.78f, 0.35f);
            }
        }

        public void UpdateHeldItem(CarriedItemType item)
        {
            if (heldItemText != null)
            {
                heldItemText.text = $"W rękach: {ItemHelper.GetPolishName(item)}";
            }
        }

        public void SetInteractionPrompt(string prompt, bool hasTarget)
        {
            if (promptText != null)
            {
                promptText.text = prompt;
            }
            if (crosshairImage != null)
            {
                crosshairImage.color = hasTarget ? new Color(0.35f, 1f, 0.55f, 0.95f) : new Color(1f, 1f, 1f, 0.55f);
                crosshairImage.transform.localScale = hasTarget ? Vector3.one * 1.45f : Vector3.one;
            }
        }

        public void ShowCustomerDialogue(string speaker, string line, bool isGlitched)
        {
            if (dialoguePanel == null) return;
            dialoguePanel.SetActive(true);
            _activeDialogueRaw = line;
            _activeDialogueGlitch = isGlitched;
            if (dialogueSpeakerText != null) dialogueSpeakerText.text = speaker;
            if (dialogueBodyText != null) dialogueBodyText.text = line;
        }

        public void HideCustomerDialogue()
        {
            _activeDialogueGlitch = false;
            _activeDialogueRaw = "";
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }

        public void ShowToast(string message, float duration = 3f)
        {
            if (toastText == null) return;
            toastText.text = message;
            _toastTimer = duration;
        }

        public void ShowEndScreen(GameState state, string reason)
        {
            HideCustomerDialogue();
            SetInteractionPrompt("", false);

            if (state == GameState.GameOver_Fired && firedEndPanel != null)
            {
                firedEndPanel.SetActive(true);
                if (firedReasonText != null) firedReasonText.text = reason;
            }
            else if (state == GameState.GameOver_Monster && monsterEndPanel != null)
            {
                StartCoroutine(StaticJumpscareSequence());
            }
            else if (state == GameState.Victory && victoryEndPanel != null)
            {
                victoryEndPanel.SetActive(true);
            }
        }

        private IEnumerator StaticJumpscareSequence()
        {
            if (staticNoiseOverlay != null)
            {
                staticNoiseOverlay.gameObject.SetActive(true);
                Color c = staticNoiseOverlay.color;
                c.a = 0.85f;
                staticNoiseOverlay.color = c;
            }
            yield return new WaitForSeconds(0.65f);
            if (monsterEndPanel != null) monsterEndPanel.SetActive(true);
        }

        public void OnRestartClicked()
        {
            GameManager.Instance?.RestartShift();
        }

        private void GenerateNoiseTexture()
        {
            _noiseTex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            _noiseTex.filterMode = FilterMode.Point;
            Color[] pixels = new Color[128 * 128];
            for (int i = 0; i < pixels.Length; i++)
            {
                float v = Random.value;
                pixels[i] = new Color(v, v, v, 1f);
            }
            _noiseTex.SetPixels(pixels);
            _noiseTex.Apply();

            if (staticNoiseOverlay != null)
            {
                staticNoiseOverlay.texture = _noiseTex;
            }
        }

        private string CorruptString(string src, float rate)
        {
            if (string.IsNullOrEmpty(src)) return src;
            char[] glitchChars = { '#', '%', '?', '_', 'Ł', 'Ż', '█', '/' };
            char[] chars = src.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] != ' ' && Random.value < rate)
                {
                    chars[i] = glitchChars[Random.Range(0, glitchChars.Length)];
                }
            }
            return new string(chars);
        }
    }
}
