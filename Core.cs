using MelonLoader;
using UnityEngine;
using UnityEngine.XR;

[assembly: MelonInfo(typeof(ZixPlus.Core), "ZixPlus", "1.0.0", "CircuitLord", null)]
[assembly: MelonGame("Hidden IO", "ZIX")]

namespace ZixPlus
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }


        public override void OnUpdate() {
            base.OnUpdate();
            
            // LoggerInstance.Msg("Fixed DT: " +  (1 / Time.fixedDeltaTime));

            Time.fixedDeltaTime = 1.0f / XRDevice.refreshRate;
        }


        public override void OnSceneWasLoaded(int buildIndex, string sceneName) {
            base.OnSceneWasLoaded(buildIndex, sceneName);
            
            // Time.fixedDeltaTime = 1 / 120.0f;
        }

    }
}