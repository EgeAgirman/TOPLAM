using System.Collections.Generic;
using UnityEngine;

namespace EcoFarm
{
    public class TweenHelper : MonoBehaviour
    {
        private struct ScalePunchJob
        {
            public Transform target;
            public Vector3 baseScale;
            public float amplitude;
            public float duration;
            public float elapsed;
        }

        private struct AnchoredSlideJob
        {
            public RectTransform target;
            public Vector2 startPos;
            public Vector2 endPos;
            public float duration;
            public float elapsed;
        }

        private static TweenHelper _instance;
        public static void ResetStatic() => _instance = null;
        private readonly List<ScalePunchJob> _scaleJobs = new List<ScalePunchJob>(16);
        private readonly List<AnchoredSlideJob> _slideJobs = new List<AnchoredSlideJob>(8);

        private static TweenHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("[TweenHelper]");
                    DontDestroyOnLoad(go);
                    _instance = go.AddComponent<TweenHelper>();
                }
                return _instance;
            }
        }

        public static void PunchScale(Transform target, Vector3 baseScale, float amplitude = 0.16f, float duration = 0.22f)
        {
            if (target == null) return;
            var inst = Instance;
            for (int i = inst._scaleJobs.Count - 1; i >= 0; i--)
            {
                if (inst._scaleJobs[i].target == target)
                {
                    target.localScale = inst._scaleJobs[i].baseScale;
                    inst._scaleJobs.RemoveAt(i);
                }
            }

            inst._scaleJobs.Add(new ScalePunchJob
            {
                target = target,
                baseScale = baseScale,
                amplitude = amplitude,
                duration = Mathf.Max(0.05f, duration),
                elapsed = 0f
            });
        }

        public static void SlideAnchoredPosition(RectTransform target, Vector2 endPos, float duration = 0.22f)
        {
            if (target == null) return;
            var inst = Instance;
            for (int i = inst._slideJobs.Count - 1; i >= 0; i--)
            {
                if (inst._slideJobs[i].target == target)
                    inst._slideJobs.RemoveAt(i);
            }

            inst._slideJobs.Add(new AnchoredSlideJob
            {
                target = target,
                startPos = target.anchoredPosition,
                endPos = endPos,
                duration = Mathf.Max(0.05f, duration),
                elapsed = 0f
            });
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            for (int i = _scaleJobs.Count - 1; i >= 0; i--)
            {
                var job = _scaleJobs[i];
                if (job.target == null)
                {
                    _scaleJobs.RemoveAt(i);
                    continue;
                }

                job.elapsed += dt;
                float t = Mathf.Clamp01(job.elapsed / job.duration);
                if (t >= 1f)
                {
                    job.target.localScale = job.baseScale;
                    _scaleJobs.RemoveAt(i);
                }
                else
                {
                    float wave = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.35f);
                    job.target.localScale = job.baseScale * (1f + job.amplitude * wave);
                    _scaleJobs[i] = job;
                }
            }

            for (int i = _slideJobs.Count - 1; i >= 0; i--)
            {
                var job = _slideJobs[i];
                if (job.target == null)
                {
                    _slideJobs.RemoveAt(i);
                    continue;
                }

                job.elapsed += dt;
                float t = Mathf.Clamp01(job.elapsed / job.duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                job.target.anchoredPosition = Vector2.LerpUnclamped(job.startPos, job.endPos, eased);
                if (t >= 1f)
                    _slideJobs.RemoveAt(i);
                else
                    _slideJobs[i] = job;
            }
        }
    }
}
