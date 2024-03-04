using BalancePuzzle.ScriptableObjectScripts.Skin;
using BalancePuzzle.UI;
using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/SkinData Event", order = 0)]
    public class SkinEventChannelSO : ScriptableObject
    {
        public Action<Skin> Event;

        public void Raise(Skin skin)
        {
            Event?.Invoke(skin);
        }
    }
}
