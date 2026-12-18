using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Section3.PostProcess
{
    [RequireComponent(typeof(Camera))]
    public class WaveVolumeDriver : MonoBehaviour
    {
        static readonly int AmountId = Shader.PropertyToID("_Amount");

        [Header("Full Screen Pass に入れた Material（PostProcess_WaveZone）")]
        [SerializeField] private Material _waveMaterial;

        [Header("いま混ざっている Wave の Amount（確認用）")]
        [SerializeField] private float _currentAmount;

        private UniversalAdditionalCameraData _cameraData;
        private VolumeStack _stack;

        void Awake()
        {
            _cameraData = GetComponent<UniversalAdditionalCameraData>();
        }

        void LateUpdate()
        {
            if (_waveMaterial == null) return;
            if (!VolumeManager.instance.isInitialized) return;
            if (_stack == null) _stack = VolumeManager.instance.CreateStack();

            var trigger = _cameraData != null && _cameraData.volumeTrigger != null ? _cameraData.volumeTrigger : transform;
            LayerMask layerMask = _cameraData != null ? _cameraData.volumeLayerMask : (LayerMask)1;
            VolumeManager.instance.Update(_stack, trigger, layerMask);

            var wave = _stack.GetComponent<WaveVolume>();
            _currentAmount = wave != null ? wave.amount.value : 0f;
            _waveMaterial.SetFloat(AmountId, _currentAmount);
        }

        void OnDisable()
        {
            if (_waveMaterial != null) _waveMaterial.SetFloat(AmountId, 0f);
            if (_stack != null && VolumeManager.instance.isInitialized) VolumeManager.instance.DestroyStack(_stack);
            _stack = null;
        }
    }
}
