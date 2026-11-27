using UnityEngine;

namespace VStrike.Characters
{
    public enum TacticalPose
    {
        Idle,           // Neutral upright stance
        RifleReady,     // Standard two-handed rifle ready forward
        AimADS,         // Raised rifle lined up with camera
        Pistol,         // Two-handed compact pistol forward
        Knife           // Ready knife in right hand
    }

    /// <summary>
    /// Phase 07 & 10: Weapon Poses & Hand Alignment.
    /// Provides procedural joint rotation configurations for Idle, Rifle Ready, ADS, Pistol, and Knife.
    /// Used for character preview, testing Hitbox following, and visual verification.
    /// </summary>
    [ExecuteAlways]
    public class CharacterPoseController : MonoBehaviour
    {
        [SerializeField] private CharacterModelBinding _binding;
        [SerializeField] private TacticalPose _currentPose = TacticalPose.RifleReady;

        public TacticalPose CurrentPose => _currentPose;

        private void OnEnable()
        {
            if (_binding == null) _binding = GetComponent<CharacterModelBinding>();
            ApplyPose(_currentPose);
        }

        private void OnValidate()
        {
            if (_binding == null) _binding = GetComponent<CharacterModelBinding>();
            ApplyPose(_currentPose);
        }

        public void SetPose(TacticalPose newPose)
        {
            _currentPose = newPose;
            ApplyPose(_currentPose);
        }

        public void ApplyPose(TacticalPose pose)
        {
            if (_binding == null) _binding = GetComponent<CharacterModelBinding>();
            if (_binding == null) return;

            Transform chest = _binding.ChestJoint;
            Transform uArmL = _binding.UpperArmLJoint;
            Transform elbL = _binding.ElbowLJoint;
            Transform hndL = _binding.HandLJoint;

            Transform uArmR = _binding.UpperArmRJoint;
            Transform elbR = _binding.ElbowRJoint;
            Transform hndR = _binding.HandRJoint;

            Transform hipL = _binding.HipLJoint;
            Transform kneeL = _binding.KneeLJoint;
            Transform hipR = _binding.HipRJoint;
            Transform kneeR = _binding.KneeRJoint;

            switch (pose)
            {
                case TacticalPose.Idle:
                    // Natural upright A-pose (Panel 1 & 10 in Infographic)
                    if (chest != null) chest.localRotation = Quaternion.identity;
                    if (uArmL != null) uArmL.localRotation = Quaternion.Euler(0f, 0f, 5f);
                    if (elbL != null) elbL.localRotation = Quaternion.Euler(5f, 0f, 0f);
                    if (hndL != null) hndL.localRotation = Quaternion.identity;

                    if (uArmR != null) uArmR.localRotation = Quaternion.Euler(0f, 0f, -5f);
                    if (elbR != null) elbR.localRotation = Quaternion.Euler(5f, 0f, 0f);
                    if (hndR != null) hndR.localRotation = Quaternion.identity;

                    if (hipL != null) hipL.localRotation = Quaternion.identity;
                    if (kneeL != null) kneeL.localRotation = Quaternion.identity;
                    if (hipR != null) hipR.localRotation = Quaternion.identity;
                    if (kneeR != null) kneeR.localRotation = Quaternion.identity;
                    break;

                case TacticalPose.RifleReady:
                    // Valorant standard combat stance holding assault rifle
                    if (chest != null) chest.localRotation = Quaternion.Euler(0f, -15f, 0f);

                    // Right arm holding grip & trigger
                    if (uArmR != null) uArmR.localRotation = Quaternion.Euler(25f, -10f, 5f);
                    if (elbR != null) elbR.localRotation = Quaternion.Euler(80f, 0f, 0f);
                    if (hndR != null) hndR.localRotation = Quaternion.Euler(0f, 10f, 0f);

                    // Left arm reaching forward supporting handguard
                    if (uArmL != null) uArmL.localRotation = Quaternion.Euler(35f, 20f, -5f);
                    if (elbL != null) elbL.localRotation = Quaternion.Euler(60f, 20f, 0f);
                    if (hndL != null) hndL.localRotation = Quaternion.Euler(15f, -15f, 20f);

                    // Slight athletic foot stagger
                    if (hipL != null) hipL.localRotation = Quaternion.Euler(-6f, -8f, 0f);
                    if (kneeL != null) kneeL.localRotation = Quaternion.Euler(8f, 0f, 0f);
                    if (hipR != null) hipR.localRotation = Quaternion.Euler(6f, 8f, 0f);
                    if (kneeR != null) kneeR.localRotation = Quaternion.Euler(6f, 0f, 0f);
                    break;

                case TacticalPose.AimADS:
                    // Gun raised close to eye level
                    if (chest != null) chest.localRotation = Quaternion.Euler(0f, -20f, 0f);

                    if (uArmR != null) uArmR.localRotation = Quaternion.Euler(45f, -10f, 5f);
                    if (elbR != null) elbR.localRotation = Quaternion.Euler(95f, 0f, 0f);
                    if (hndR != null) hndR.localRotation = Quaternion.Euler(0f, 10f, 0f);

                    if (uArmL != null) uArmL.localRotation = Quaternion.Euler(50f, 15f, -5f);
                    if (elbL != null) elbL.localRotation = Quaternion.Euler(75f, 15f, 0f);
                    if (hndL != null) hndL.localRotation = Quaternion.Euler(15f, -10f, 20f);

                    if (hipL != null) hipL.localRotation = Quaternion.Euler(-6f, -8f, 0f);
                    if (kneeL != null) kneeL.localRotation = Quaternion.Euler(8f, 0f, 0f);
                    if (hipR != null) hipR.localRotation = Quaternion.Euler(6f, 8f, 0f);
                    if (kneeR != null) kneeR.localRotation = Quaternion.Euler(6f, 0f, 0f);
                    break;

                case TacticalPose.Pistol:
                    // Two hands wrapped around sidearm
                    if (chest != null) chest.localRotation = Quaternion.identity;

                    if (uArmR != null) uArmR.localRotation = Quaternion.Euler(60f, -5f, 0f);
                    if (elbR != null) elbR.localRotation = Quaternion.Euler(25f, 0f, 0f);
                    if (hndR != null) hndR.localRotation = Quaternion.identity;

                    if (uArmL != null) uArmL.localRotation = Quaternion.Euler(60f, 5f, 0f);
                    if (elbL != null) elbL.localRotation = Quaternion.Euler(25f, 0f, 0f);
                    if (hndL != null) hndL.localRotation = Quaternion.identity;

                    if (hipL != null) hipL.localRotation = Quaternion.identity;
                    if (kneeL != null) kneeL.localRotation = Quaternion.identity;
                    if (hipR != null) hipR.localRotation = Quaternion.identity;
                    if (kneeR != null) kneeR.localRotation = Quaternion.identity;
                    break;

                case TacticalPose.Knife:
                    // Low combat stance with blade in right hand
                    if (chest != null) chest.localRotation = Quaternion.Euler(0f, 10f, 0f);

                    if (uArmR != null) uArmR.localRotation = Quaternion.Euler(20f, -10f, 5f);
                    if (elbR != null) elbR.localRotation = Quaternion.Euler(85f, 0f, 0f);
                    if (hndR != null) hndR.localRotation = Quaternion.Euler(30f, 0f, 0f);

                    if (uArmL != null) uArmL.localRotation = Quaternion.Euler(30f, 15f, -5f);
                    if (elbL != null) elbL.localRotation = Quaternion.Euler(60f, 0f, 0f);
                    if (hndL != null) hndL.localRotation = Quaternion.identity;

                    if (hipL != null) hipL.localRotation = Quaternion.Euler(-4f, 0f, 0f);
                    if (kneeL != null) kneeL.localRotation = Quaternion.Euler(6f, 0f, 0f);
                    if (hipR != null) hipR.localRotation = Quaternion.Euler(4f, 0f, 0f);
                    if (kneeR != null) kneeR.localRotation = Quaternion.Euler(4f, 0f, 0f);
                    break;
            }
        }
    }
}
