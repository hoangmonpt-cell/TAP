using System.Collections.Generic;
using UnityEngine;
using VStrike.Weapons;

namespace VStrike.Economy
{
    /// <summary>
    /// Static or Scriptable catalog holding all available weapons in V-Strike.
    /// Provides lookup by name, category, or default loadouts.
    /// </summary>
    public class WeaponCatalog : ScriptableObject
    {
        [SerializeField] private List<WeaponData> _weapons = new List<WeaponData>();

        public IReadOnlyList<WeaponData> Weapons => _weapons;

        public WeaponData GetWeaponByName(string weaponName)
        {
            if (string.IsNullOrEmpty(weaponName)) return null;
            return _weapons.Find(w => w != null && w.WeaponName.Equals(weaponName, System.StringComparison.OrdinalIgnoreCase));
        }

        public List<WeaponData> GetWeaponsByCategory(WeaponCategory category)
        {
            return _weapons.FindAll(w => w != null && w.Category == category);
        }

        public void RegisterWeapon(WeaponData weapon)
        {
            if (weapon != null && !_weapons.Contains(weapon))
            {
                _weapons.Add(weapon);
            }
        }
    }
}
