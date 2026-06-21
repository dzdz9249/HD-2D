using System;
using System.Collections;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI
{
    public class TransitionManager : SingletonMono<TransitionManager>
    {
        [SerializeField]private Image defaultMaskImage;
        [SerializeField]private RawImage wipeMaskImage;
        
        public TransitionType TransitionType = TransitionType.Default;
        private Material _wipeMaterial;
        
        private Coroutine _coroutine;
        
        protected override void Awake()
        {
            base.Awake();
            _wipeMaterial = Instantiate(wipeMaskImage.material);
            wipeMaskImage.material  = _wipeMaterial;
        }

        public void DefaultTransition(float fadeInDuration, float fadeOutDuration,UnityAction fadeInCallback, UnityAction fadeOutCallback)
        {
            TransitionType = TransitionType.Default;
            Fade(fadeInDuration, fadeOutDuration, fadeInCallback, fadeOutCallback);
        }

        public void WipeTransition(float wipeInDuration, float wipeOutDuration,UnityAction wipeInCallback, UnityAction wipeOutCallback)
        {
            TransitionType = TransitionType.Wipe;
            Fade(wipeInDuration, wipeOutDuration, wipeInCallback, wipeOutCallback);
        }

        private void Fade(float inDuration, float outDuration,UnityAction inCallback, UnityAction outCallback)
        {
            FadeIn(inDuration, () =>
            {
                inCallback?.Invoke();
                FadeOut(outDuration, outCallback);
            });
        }

        public void FadeIn(float duration,UnityAction callback)
        {
            StartFade(1, duration, callback);
        }

        public void FadeOut(float duration, UnityAction callback)
        {
            StartFade(0, duration, callback);
        }

        private void StartFade(float target,float duration,UnityAction callback)
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }

            _coroutine = StartCoroutine(FadeRoutine(target, duration, callback));
        }

        private IEnumerator FadeRoutine(float target,float duration,UnityAction callback)
        {
            if (TransitionType != TransitionType.None)
            {
                float start = GetProgress();
                float elapsed = 0f;
                while (elapsed < duration)
                {
                    float progress = Mathf.Lerp(start,target,elapsed / duration);
                    SetProgress(progress);
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                SetProgress(target);
            }
            _coroutine = null;
            callback?.Invoke();
        }

        private float GetProgress()
        {
            return TransitionType switch
            {
                TransitionType.Default => defaultMaskImage.color.a,
                TransitionType.Wipe => _wipeMaterial.GetFloat("_Progress"),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private void SetProgress(float progress)
        {
            switch (TransitionType)
            {
                case TransitionType.Default:
                    Color color = defaultMaskImage.color;
                    color.a = progress;
                    defaultMaskImage.color = color;
                    break;
                case TransitionType.Wipe:
                    _wipeMaterial.SetFloat("_Progress", Mathf.Clamp01(progress));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }


    }
}