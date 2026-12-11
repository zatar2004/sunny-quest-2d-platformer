using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Sunny.UI
{
    /// <summary>
    /// Iris wipe that closes on (and opens from) a point — Foxy, usually. Persists across scenes and
    /// drives scene changes so every transition looks the same.
    /// </summary>
    public sealed class ScreenTransition : MonoBehaviour
    {
        [SerializeField] Material irisMaterial;
        [SerializeField] float duration = 0.55f;

        Material mat;
        Image cover;
        bool busy;

        public static ScreenTransition Instance { get; private set; }
        public bool IsBusy => busy;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            var canvas = PixelCanvas.Create("TransitionCanvas", 1000, transform);
            cover = Ui.Image("Iris", canvas.transform, null, Vector2.zero, true);
            Ui.Stretch(cover.rectTransform);
            mat = new Material(irisMaterial);
            cover.material = mat;
            cover.color = Color.white;
            SetRadius(0f);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDestroy()
        {
            if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnSceneLoaded(Scene s, LoadSceneMode m) => StartCoroutine(Open(FocusPoint()));

        float FullRadius => Mathf.Sqrt(Screen.width * Screen.width + Screen.height * Screen.height);

        void SetRadius(float r)
        {
            mat.SetFloat("_Radius", r);
            mat.SetFloat("_Pixel", Mathf.Max(1, PixelScale.For(Screen.width, Screen.height, PixelCanvas.RefWidth, PixelCanvas.RefHeight)) * 2f);
            cover.enabled = r < FullRadius;
        }

        static Vector2 FocusPoint()
        {
            var player = GameObject.FindWithTag("Player");
            var cam = Camera.main;
            if (player == null || cam == null) return new Vector2(0.5f, 0.5f);
            var v = cam.WorldToViewportPoint(player.transform.position + Vector3.up * 0.7f);
            return new Vector2(Mathf.Clamp01(v.x), Mathf.Clamp01(v.y));
        }

        public IEnumerator Close(Vector2? focus = null, float? seconds = null)
        {
            busy = true;
            mat.SetVector("_Center", focus ?? FocusPoint());
            float d = seconds ?? duration;
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / d)
            {
                float k = 1f - t;
                SetRadius(FullRadius * k * k);
                yield return null;
            }
            SetRadius(0f);
        }

        public IEnumerator Open(Vector2? focus = null, float? seconds = null)
        {
            mat.SetVector("_Center", focus ?? FocusPoint());
            float d = seconds ?? duration;
            yield return null;
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / d)
            {
                SetRadius(FullRadius * t * t);
                yield return null;
            }
            SetRadius(FullRadius + 1f);
            busy = false;
        }

        public void LoadScene(string scene)
        {
            if (busy) return;
            StartCoroutine(LoadRoutine(scene));
        }

        IEnumerator LoadRoutine(string scene)
        {
            yield return Close();
            SceneManager.LoadScene(scene);
        }
    }
}
