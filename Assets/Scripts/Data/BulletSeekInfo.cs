using UnityEngine;

namespace Main.Data
{
    [CreateAssetMenu(fileName = "scrObj_Data_BulletSeekInfo", menuName = "Custom/Data/BulletSeek")]
    public class BulletSeekInfo : ScriptableObject
    {
        [SerializeField] private float _seekSpeed;
        [SerializeField] private float _seekAcceleration;
        [SerializeField] private float _seekRadius;
        [SerializeField] private float _rotationSpeed;
        [SerializeField] private float _correctionForce;

        public float SeekSpeed {  get { return _seekSpeed; } }
        public float SeekAcceleration { get { return _seekAcceleration; } }
        public float SeekRadius { get { return _seekRadius; } }
        public float RotationSpeed { get { return _rotationSpeed; } }
        public float CorrectionForce { get { return _correctionForce; } }
    }
}