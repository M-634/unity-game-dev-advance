using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Section3.PostProcess
{
    [Serializable]
    [VolumeComponentMenu("Section3/Wave")]
    [SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
    public sealed class WaveVolume : VolumeComponent
    {
        public ClampedFloatParameter amount = new ClampedFloatParameter(0f, 0f, 0.03f);
    }
}