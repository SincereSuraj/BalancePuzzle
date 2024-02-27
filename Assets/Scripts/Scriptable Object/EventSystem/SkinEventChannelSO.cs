using BalancePuzzle.ScriptableObjectScripts.Skin;
using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/SkinData Event", order = 0)]
    public class SkinEventChannelSO : ScriptableObject
    {
        public Action<SkinData> Event;

        public void Raise(SkinData skinData)
        {
            Event?.Invoke(skinData);
        }
    }
}
