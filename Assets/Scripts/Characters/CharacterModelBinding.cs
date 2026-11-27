using UnityEngine;
using VStrike.Combat;

namespace VStrike.Characters
{
    /// <summary>
    /// Phase 11 & 14: Clean Binding Layer separating Gameplay, Presentation, and Rig.
    /// Manages serialized references to the Character Rig, Sockets, and Hitboxes.
    /// Allows seamless replacement with official FBX Humanoid / Generic rigs without modifying gameplay systems.
    /// </summary>
    [DisallowMultipleComponent]
    public class CharacterModelBinding : MonoBehaviour
    {
        [Header("Roots")]
        [SerializeField] private GameObject _modelRoot;
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Transform _rigRoot;
        [SerializeField] private Transform _hitboxRoot;
        [SerializeField] private Transform _weaponRoot;
        [SerializeField] private Animator _animator;

        [Header("Major Joints")]
        [SerializeField] private Transform _pelvisJoint;
        [SerializeField] private Transform _spineJoint;
        [SerializeField] private Transform _chestJoint;
        [SerializeField] private Transform _neckJoint;
        [SerializeField] private Transform _headJoint;
        [SerializeField] private Transform _shoulderLJoint;
        [SerializeField] private Transform _upperArmLJoint;
        [SerializeField] private Transform _elbowLJoint;
        [SerializeField] private Transform _handLJoint;
        [SerializeField] private Transform _shoulderRJoint;
        [SerializeField] private Transform _upperArmRJoint;
        [SerializeField] private Transform _elbowRJoint;
        [SerializeField] private Transform _handRJoint;
        [SerializeField] private Transform _hipLJoint;
        [SerializeField] private Transform _kneeLJoint;
        [SerializeField] private Transform _footLJoint;
        [SerializeField] private Transform _hipRJoint;
        [SerializeField] private Transform _kneeRJoint;
        [SerializeField] private Transform _footRJoint;

        [Header("Character Sockets")]
        [SerializeField] private Transform _rightHandSocket;
        [SerializeField] private Transform _leftHandSocket;
        [SerializeField] private Transform _leftHandIKTarget;
        [SerializeField] private Transform _muzzlePoint;
        [SerializeField] private Transform _aimPoint;
        [SerializeField] private Transform _magazineSocket;
        [SerializeField] private Transform _shellEjectPoint;
        [SerializeField] private Transform _backWeaponSocket;
        [SerializeField] private Transform _hipWeaponSocket;
        [SerializeField] private Transform _knifeSocket;

        [Header("First Person")]
        [SerializeField] private Transform _firstPersonRoot;
        [SerializeField] private Transform _fpsArms;
        [SerializeField] private Transform _fpsWeaponSocket;

        // Properties for external gameplay systems
        public GameObject ModelRoot => _modelRoot;
        public Transform VisualRoot => _visualRoot;
        public Transform RigRoot => _rigRoot;
        public Transform HitboxRoot => _hitboxRoot;
        public Transform WeaponRoot => _weaponRoot;
        public Animator Animator => _animator;

        public Transform HeadJoint => _headJoint;
        public Transform ChestJoint => _chestJoint;
        public Transform PelvisJoint => _pelvisJoint;
        public Transform UpperArmLJoint => _upperArmLJoint;
        public Transform ElbowLJoint => _elbowLJoint;
        public Transform HandLJoint => _handLJoint;
        public Transform UpperArmRJoint => _upperArmRJoint;
        public Transform ElbowRJoint => _elbowRJoint;
        public Transform HandRJoint => _handRJoint;
        public Transform HipLJoint => _hipLJoint;
        public Transform KneeLJoint => _kneeLJoint;
        public Transform FootLJoint => _footLJoint;
        public Transform HipRJoint => _hipRJoint;
        public Transform KneeRJoint => _kneeRJoint;
        public Transform FootRJoint => _footRJoint;

        public Transform RightHandSocket => _rightHandSocket;
        public Transform LeftHandSocket => _leftHandSocket;
        public Transform LeftHandIKTarget => _leftHandIKTarget;
        public Transform MuzzlePoint => _muzzlePoint;
        public Transform AimPoint => _aimPoint;
        public Transform MagazineSocket => _magazineSocket;
        public Transform ShellEjectPoint => _shellEjectPoint;
        public Transform BackWeaponSocket => _backWeaponSocket;
        public Transform HipWeaponSocket => _hipWeaponSocket;
        public Transform KnifeSocket => _knifeSocket;

        public Transform FirstPersonRoot => _firstPersonRoot;
        public Transform FPSArms => _fpsArms;
        public Transform FPSWeaponSocket => _fpsWeaponSocket;

        /// <summary>
        /// Rebinds a new visual character model at runtime without breaking gameplay logic.
        /// </summary>
        public void RebindModel(CharacterModelBinding newModelBinding)
        {
            if (newModelBinding == null) return;

            _pelvisJoint = newModelBinding.PelvisJoint;
            _spineJoint = newModelBinding._spineJoint;
            _chestJoint = newModelBinding.ChestJoint;
            _neckJoint = newModelBinding._neckJoint;
            _headJoint = newModelBinding.HeadJoint;
            _shoulderLJoint = newModelBinding._shoulderLJoint;
            _upperArmLJoint = newModelBinding._upperArmLJoint;
            _elbowLJoint = newModelBinding._elbowLJoint;
            _handLJoint = newModelBinding.HandLJoint;
            _shoulderRJoint = newModelBinding._shoulderRJoint;
            _upperArmRJoint = newModelBinding._upperArmRJoint;
            _elbowRJoint = newModelBinding._elbowRJoint;
            _handRJoint = newModelBinding.HandRJoint;
            _hipLJoint = newModelBinding._hipLJoint;
            _kneeLJoint = newModelBinding._kneeLJoint;
            _footLJoint = newModelBinding.FootLJoint;
            _hipRJoint = newModelBinding._hipRJoint;
            _kneeRJoint = newModelBinding._kneeRJoint;
            _footRJoint = newModelBinding.FootRJoint;

            _rightHandSocket = newModelBinding.RightHandSocket;
            _leftHandSocket = newModelBinding.LeftHandSocket;
            _backWeaponSocket = newModelBinding.BackWeaponSocket;
            _hipWeaponSocket = newModelBinding.HipWeaponSocket;
            _knifeSocket = newModelBinding.KnifeSocket;

            Debug.Log("<color=cyan>[CharacterModelBinding]</color> Character model successfully rebound to new rig!");
        }

        public void InitializeBinding(
            GameObject modelRoot, Transform visualRoot, Transform rigRoot, Transform hitboxRoot, Transform weaponRoot,
            Transform pelvis, Transform spine, Transform chest, Transform neck, Transform head,
            Transform shL, Transform uArmL, Transform elbL, Transform hndL,
            Transform shR, Transform uArmR, Transform elbR, Transform hndR,
            Transform hpL, Transform knL, Transform ftL,
            Transform hpR, Transform knR, Transform ftR,
            Transform rHandSock, Transform lHandSock, Transform lHandIK,
            Transform muzzle, Transform aim, Transform mag, Transform eject,
            Transform backSock, Transform hipSock, Transform knifeSock,
            Transform fpRoot = null, Transform fpArms = null, Transform fpWeaponSock = null)
        {
            _modelRoot = modelRoot;
            _visualRoot = visualRoot;
            _rigRoot = rigRoot;
            _hitboxRoot = hitboxRoot;
            _weaponRoot = weaponRoot;

            _pelvisJoint = pelvis;
            _spineJoint = spine;
            _chestJoint = chest;
            _neckJoint = neck;
            _headJoint = head;

            _shoulderLJoint = shL;
            _upperArmLJoint = uArmL;
            _elbowLJoint = elbL;
            _handLJoint = hndL;

            _shoulderRJoint = shR;
            _upperArmRJoint = uArmR;
            _elbowRJoint = elbR;
            _handRJoint = hndR;

            _hipLJoint = hpL;
            _kneeLJoint = knL;
            _footLJoint = ftL;

            _hipRJoint = hpR;
            _kneeRJoint = knR;
            _footRJoint = ftR;

            _rightHandSocket = rHandSock;
            _leftHandSocket = lHandSock;
            _leftHandIKTarget = lHandIK;
            _muzzlePoint = muzzle;
            _aimPoint = aim;
            _magazineSocket = mag;
            _shellEjectPoint = eject;
            _backWeaponSocket = backSock;
            _hipWeaponSocket = hipSock;
            _knifeSocket = knifeSock;

            _firstPersonRoot = fpRoot;
            _fpsArms = fpArms;
            _fpsWeaponSocket = fpWeaponSock;
        }
    }
}
