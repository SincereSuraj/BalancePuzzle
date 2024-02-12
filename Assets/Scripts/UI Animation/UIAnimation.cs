using DG.Tweening;
using System;
using UnityEngine;

namespace BalancePuzzle
{
    public class UIAnimation : MonoBehaviour
    {
        public void BounceEffect(Transform transform, Action callback)
        {
            transform.DOPunchPosition(new Vector3(0.3f, 0.3f, 0.3f), 0.35f, 3);
            transform.DOPunchScale(new Vector3(0.3f, 0.3f, 0.3f), 0.35f, 3).OnComplete(() => callback());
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
