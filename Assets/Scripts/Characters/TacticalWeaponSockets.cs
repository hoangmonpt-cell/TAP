using UnityEngine;

namespace VStrike.Characters
{
    /// <summary>
    /// Phase 06 & 09: Weapon Socket System.
    /// Manages Character weapon attachment points (RightHandSocket, LeftHandSocket, BackWeaponSocket, etc.)
    /// Ensures weapon prefabs align their RightHandGrip and LeftHandIKTarget cleanly without clipping.
    /// </summary>
    public class TacticalWeaponSockets : MonoBehaviour
    {
        [Header("Hand Sockets")]
        [SerializeField] private Transform _rightHandSocket;
        [SerializeField] private Transform _leftHandSocket;
        [SerializeField] private Transform _leftHandIKTarget;

        [Header("Ballistics & Aim Points")]
        [SerializeField] private Transform _muzzlePoint;
        [SerializeField] private Transform _aimPoint;
        [SerializeField] private Transform _magazineSocket;
        [SerializeField] private Transform _shellEjectPoint;

        [Header("Holster Sockets")]
        [SerializeField] private Transform _backWeaponSocket;
        [SerializeField] private Transform _hipWeaponSocket;
        [SerializeField] private Transform _knifeSocket;

        [Header("First Person Viewmodel Socket")]
        [SerializeField] private Transform _fpsWeaponSocket;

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
        public Transform FPSWeaponSocket => _fpsWeaponSocket;

        public void InitializeSockets(
            Transform rHand, Transform lHand, Transform lIK,
            Transform muzzle, Transform aim, Transform mag, Transform eject,
            Transform back, Transform hip, Transform knife, Transform fpsWep = null)
        {
            _rightHandSocket = rHand;
            _leftHandSocket = lHand;
            _leftHandIKTarget = lIK;
            _muzzlePoint = muzzle;
            _aimPoint = aim;
            _magazineSocket = mag;
            _shellEjectPoint = eject;
            _backWeaponSocket = back;
            _hipWeaponSocket = hip;
            _knifeSocket = knife;
            _fpsWeaponSocket = fpsWep;
        }

        /// <summary>
        /// Equips a 3D weapon prefab into the character's right hand socket with specific grip alignment.
        /// </summary>
        public GameObject AttachWeaponToHand(GameObject weaponPrefab, Vector3 localPosOffset = default, Quaternion localRotOffset = default)
        {
            if (_rightHandSocket == null || weaponPrefab == null) return null;

            GameObject instance = Instantiate(weaponPrefab, _rightHandSocket);
            instance.name = weaponPrefab.name + "_Equipped";
            instance.transform.localPosition = localPosOffset;
            instance.transform.localRotation = (localRotOffset == default) ? Quaternion.identity : localRotOffset;

            // Remove any root colliders on visual weapon mesh to avoid interfering with player capsule
            Collider[] colliders = instance.GetComponentsInChildren<Collider>();
            foreach (var col in colliders)
            {
                col.enabled = false;
            }

            return instance;
        }
    }
}
