using UnityEngine;
using UnityEngine.Rendering;

namespace NovemberForever.Town
{
    /// <summary>
    /// Permanent November: flat overcast light, grey distance fog, a blank sky and a sun that casts
    /// no shadows. Applies itself to the scene's render settings whenever it is enabled.
    /// </summary>
    [ExecuteAlways]
    public class TownAtmosphere : MonoBehaviour
    {
        public Color Fog = new Color(0.70f, 0.72f, 0.71f);
        public Color Sky = new Color(0.80f, 0.81f, 0.80f);
        public Color Ambient = new Color(0.60f, 0.61f, 0.62f);
        public float FogDensity = 0.011f;
        public float SunIntensity = 0.55f;
        public Vector3 SunAngles = new Vector3(58f, -40f, 0f);
        public Material SkyMaterial;

        Material _sky;
        Light _sun;

        void OnEnable() { Apply(); }

        public void Set(AtmosphereSpec spec)
        {
            if (spec == null) return;
            Fog = AtmosphereSpec.ToColor(spec.Fog, Fog);
            Sky = AtmosphereSpec.ToColor(spec.Sky, Sky);
            Ambient = AtmosphereSpec.ToColor(spec.Ambient, Ambient);
            FogDensity = spec.FogDensity;
            SunIntensity = spec.SunIntensity;
            Apply();
        }

        public void Apply()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = Fog;
            RenderSettings.fogDensity = FogDensity;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Ambient;
            RenderSettings.reflectionIntensity = 0f;

            if (_sky == null)
            {
                if (SkyMaterial != null) _sky = new Material(SkyMaterial);
                else
                {
                    var shader = Shader.Find("Town/Sky");
                    if (shader != null) _sky = new Material(shader);
                }
                if (_sky != null) _sky.hideFlags = HideFlags.DontSave;
            }
            if (_sky != null)
            {
                _sky.SetColor("_Horizon", Fog);
                _sky.SetColor("_Zenith", Sky);
                RenderSettings.skybox = _sky;
            }

            if (_sun == null)
            {
                var existing = transform.Find("Sun");
                if (existing != null) _sun = existing.GetComponent<Light>();
            }
            if (_sun == null)
            {
                var go = new GameObject("Sun") { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(transform, false);
                _sun = go.AddComponent<Light>();
                _sun.type = LightType.Directional;
            }
            _sun.shadows = LightShadows.None;
            _sun.color = new Color(0.93f, 0.95f, 1.0f);
            _sun.intensity = SunIntensity;
            _sun.transform.rotation = Quaternion.Euler(SunAngles);
            RenderSettings.sun = _sun;
            DynamicGI.UpdateEnvironment();
        }
    }
}
