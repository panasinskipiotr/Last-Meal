using UnityEngine;

namespace RopuchNightShift
{
    /// <summary>
    /// Controls fluorescent and backroom flickering lights, intensifying dynamically as MonsterThreatLevel rises.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [Header("Flicker Settings")]
        [SerializeField] private float baseIntensity = 1.6f;
        [SerializeField] private float minIntensityRatio = 0.25f;
        [SerializeField] private float baseFlickerChance = 0.04f;
        [SerializeField] private bool alwaysDimBackroom = false;
        [SerializeField] private Renderer emissiveLampRenderer;

        private Light _light;
        private float _timer;
        private float _targetRatio = 1f;
        private Material _emissiveMat;
        private Color _baseEmission = Color.white;
        private bool _hasEmission;

        private void Awake()
        {
            _light = GetComponent<Light>();
            if (baseIntensity <= 0.01f) baseIntensity = _light.intensity;

            if (emissiveLampRenderer != null && emissiveLampRenderer.material != null)
            {
                _emissiveMat = emissiveLampRenderer.material;
                if (_emissiveMat.HasProperty("_EmissionColor"))
                {
                    _baseEmission = _emissiveMat.GetColor("_EmissionColor");
                    _hasEmission = true;
                }
            }
        }

        private void Update()
        {
            float threatNorm = GameManager.Instance != null ? GameManager.Instance.ThreatNormalized : 0f;
            bool horrorBurst = GameManager.Instance != null && GameManager.Instance.HorrorBurstActive;

            float chance = baseFlickerChance + threatNorm * 0.28f;
            if (alwaysDimBackroom) chance += 0.14f;
            if (horrorBurst) chance = 0.75f;

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = Random.Range(0.03f, horrorBurst ? 0.09f : Mathf.Lerp(0.18f, 0.06f, threatNorm));
                if (Random.value < chance)
                {
                    _targetRatio = Random.Range(horrorBurst ? 0.05f : minIntensityRatio, 0.78f);
                }
                else
                {
                    _targetRatio = Mathf.Lerp(1f, 0.75f, threatNorm * 0.5f);
                }
            }

            float desired = baseIntensity * _targetRatio;
            _light.intensity = Mathf.Lerp(_light.intensity, desired, Time.deltaTime * 28f);

            if (_hasEmission && _emissiveMat != null)
            {
                _emissiveMat.SetColor("_EmissionColor", _baseEmission * _targetRatio);
            }
        }
    }
}
