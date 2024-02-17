using DG.Tweening;
using System;
using UnityEngine;

namespace BalancePuzzle.UIAnimationScripts
{
    public class UIAnimation : MonoBehaviour
    {
        public void BounceEffect(Transform transform, Vector3 positionPunch, Vector3 scalePunch, Action callback)
        {
            transform.DOPunchPosition(positionPunch, 0.35f, 3);
            transform.DOPunchScale(scalePunch, 0.35f, 3).OnComplete(() => callback());
        }

        public void ShakeEffect(Transform transform, Action callback)
        {
            transform.DOShakePosition(0.5f, 8, 15).OnComplete(() => 
            {
                callback();
            });
        }
    }
}
