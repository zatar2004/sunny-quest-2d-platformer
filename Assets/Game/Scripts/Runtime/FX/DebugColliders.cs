using System.Collections.Generic;
using Sunny.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sunny.FX
{
    /// <summary>
    /// Developer overlay: press F1 in play mode to outline every 2D collider.
    /// Green = player, orange = enemy body, red = damage hitbox, yellow = pickup/trigger,
    /// cyan = player attack, white = ground.
    /// </summary>
    public sealed class DebugColliders : MonoBehaviour
    {
        static DebugColliders instance;

        readonly Dictionary<Collider2D, LineRenderer> lines = new Dictionary<Collider2D, LineRenderer>();
        readonly List<Vector3> points = new List<Vector3>(64);
        readonly List<Vector2> path = new List<Vector2>(64);
        Material material;
        bool visible;
        float refreshTimer;
        Collider2D[] colliders = new Collider2D[0];

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
#endif
        static void Boot()
        {
            if (instance != null) return;
            var go = new GameObject("DebugColliders");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<DebugColliders>();
        }

        public static void SetVisible(bool value)
        {
            Boot();
            instance.visible = value;
            instance.refreshTimer = 0f;
            if (!value) instance.HideAll();
        }

        void Awake()
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            if (shader == null) { enabled = false; return; }
            material = new Material(shader);
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.f1Key.wasPressedThisFrame) SetVisible(!visible);
            if (!visible) return;

            refreshTimer -= Time.unscaledDeltaTime;
            if (refreshTimer <= 0f)
            {
                refreshTimer = 0.5f;
                colliders = FindObjectsByType<Collider2D>(FindObjectsInactive.Exclude);
            }

            var seen = new HashSet<Collider2D>();
            foreach (var c in colliders)
            {
                if (c == null || !c.enabled || !c.gameObject.activeInHierarchy) continue;
                if (c.compositeOperation != Collider2D.CompositeOperation.None) continue; // drawn via its composite
                seen.Add(c);
                Draw(c);
            }
            foreach (var kv in lines)
                if (kv.Value != null) kv.Value.enabled = seen.Contains(kv.Key);
        }

        void HideAll()
        {
            foreach (var kv in lines)
                if (kv.Value != null) kv.Value.enabled = false;
        }

        void Draw(Collider2D c)
        {
            points.Clear();
            var t = c.transform;
            switch (c)
            {
                case BoxCollider2D b:
                {
                    Vector2 h = b.size * 0.5f, o = b.offset;
                    points.Add(t.TransformPoint(o + new Vector2(-h.x, -h.y)));
                    points.Add(t.TransformPoint(o + new Vector2(-h.x, h.y)));
                    points.Add(t.TransformPoint(o + new Vector2(h.x, h.y)));
                    points.Add(t.TransformPoint(o + new Vector2(h.x, -h.y)));
                    break;
                }
                case CircleCollider2D ci:
                {
                    Vector3 center = t.TransformPoint(ci.offset);
                    float r = ci.radius * Mathf.Max(Mathf.Abs(t.lossyScale.x), Mathf.Abs(t.lossyScale.y));
                    for (int i = 0; i < 20; i++)
                    {
                        float a = i / 20f * Mathf.PI * 2f;
                        points.Add(center + new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * r);
                    }
                    break;
                }
                case CapsuleCollider2D cap:
                {
                    var bounds = cap.bounds;
                    float r = bounds.extents.x;
                    float top = bounds.max.y - r, bottom = bounds.min.y + r;
                    for (int i = 0; i <= 10; i++)
                    {
                        float a = Mathf.PI * i / 10f;
                        points.Add(new Vector3(bounds.center.x + Mathf.Cos(a) * r, top + Mathf.Sin(a) * r));
                    }
                    for (int i = 0; i <= 10; i++)
                    {
                        float a = Mathf.PI + Mathf.PI * i / 10f;
                        points.Add(new Vector3(bounds.center.x + Mathf.Cos(a) * r, bottom + Mathf.Sin(a) * r));
                    }
                    break;
                }
                case CompositeCollider2D comp:
                {
                    // Several paths: draw the first few as one strip each by reusing extra renderers.
                    DrawComposite(comp);
                    return;
                }
                default:
                {
                    var bb = c.bounds;
                    points.Add(new Vector3(bb.min.x, bb.min.y));
                    points.Add(new Vector3(bb.min.x, bb.max.y));
                    points.Add(new Vector3(bb.max.x, bb.max.y));
                    points.Add(new Vector3(bb.max.x, bb.min.y));
                    break;
                }
            }
            Apply(GetLine(c), ColorFor(c));
        }

        readonly Dictionary<(CompositeCollider2D, int), LineRenderer> compositeLines = new Dictionary<(CompositeCollider2D, int), LineRenderer>();

        void DrawComposite(CompositeCollider2D comp)
        {
            for (int i = 0; i < comp.pathCount; i++)
            {
                path.Clear();
                comp.GetPath(i, path);
                points.Clear();
                foreach (var p in path) points.Add(comp.transform.TransformPoint(p));
                if (!compositeLines.TryGetValue((comp, i), out var lr) || lr == null)
                {
                    lr = MakeLine($"{comp.name}_{i}");
                    compositeLines[(comp, i)] = lr;
                }
                lr.enabled = true;
                Apply(lr, ColorFor(comp));
            }
        }

        LineRenderer GetLine(Collider2D c)
        {
            if (lines.TryGetValue(c, out var lr) && lr != null) return lr;
            lr = MakeLine(c.name);
            lines[c] = lr;
            return lr;
        }

        LineRenderer MakeLine(string name)
        {
            var go = new GameObject($"dbg_{name}");
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = material;
            lr.widthMultiplier = 0.06f;
            lr.loop = true;
            lr.useWorldSpace = true;
            lr.sortingOrder = 1000;
            lr.numCapVertices = 0;
            return lr;
        }

        void Apply(LineRenderer lr, Color color)
        {
            lr.startColor = lr.endColor = color;
            lr.positionCount = points.Count;
            for (int i = 0; i < points.Count; i++) lr.SetPosition(i, new Vector3(points[i].x, points[i].y, -1f));
        }

        static Color ColorFor(Collider2D c)
        {
            string layer = LayerMask.LayerToName(c.gameObject.layer);
            switch (layer)
            {
                case Layers.Player: return new Color(0.2f, 1f, 0.3f);
                case Layers.Enemy: return new Color(1f, 0.6f, 0.1f);
                case Layers.Hazard: return new Color(1f, 0.15f, 0.2f);
                case Layers.Pickup: return new Color(1f, 0.95f, 0.2f);
                case Layers.PlayerAttack: return new Color(0.2f, 0.95f, 1f);
                default: return new Color(1f, 1f, 1f, 0.8f);
            }
        }
    }
}
