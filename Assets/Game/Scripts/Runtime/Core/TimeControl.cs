using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sunny.Core
{
    /// <summary>Owns Time.timeScale: pause and hit-stop both go through its <see cref="TimeScaleStack"/>.</summary>
    public sealed class TimeControl : MonoBehaviour
    {
        static TimeControl instance;
        readonly TimeScaleStack stack = new TimeScaleStack();

        public static TimeControl Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("TimeControl");
                    DontDestroyOnLoad(go);
                    instance = go.AddComponent<TimeControl>();
                    SceneManager.sceneLoaded += (_, __) => instance.stack.Clear();
                }
                return instance;
            }
        }

        public int Push(float scale) => stack.Push(scale);
        public void Pop(int handle) => stack.Pop(handle);

        /// <summary>Freeze the action for a few real-time milliseconds to sell an impact.</summary>
        public void HitStop(float seconds) => StartCoroutine(HitStopRoutine(seconds));

        IEnumerator HitStopRoutine(float seconds)
        {
            int h = stack.Push(0.02f);
            yield return new WaitForSecondsRealtime(seconds);
            stack.Pop(h);
        }

        void LateUpdate() => Time.timeScale = stack.Current;
    }
}
