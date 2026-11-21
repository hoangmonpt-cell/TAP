using UnityEditor;
using UnityEngine;
using VStrike.Weapons;

namespace VStrike.Editor
{
    public static class WeaponCatalogGenerator
    {
        private const string WEAPONS_FOLDER = "Assets/Data/Weapons";

        [MenuItem("V-Strike/Generate Weapon Catalog Assets")]
        public static void GenerateAllWeapons()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Data"))
            {
                AssetDatabase.CreateFolder("Assets", "Data");
            }

            if (!AssetDatabase.IsValidFolder(WEAPONS_FOLDER))
            {
                AssetDatabase.CreateFolder("Assets/Data", "Weapons");
            }

            // Locate PolyOne Prefabs
            GameObject ak47Prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/SM_Ak47.prefab");
            GameObject m16Prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/SM_M16A1.prefab");
            GameObject barrettPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/SM_Barrett_M82A1.prefab");
            GameObject mp5Prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/SM_HK_MP5.prefab");
            GameObject pistolPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PolyOne/Free Gun/Prefabs/FN_Five_Seven.prefab");

            // 1. Classic (Free Sidearm)
            CreateOrUpdateWeapon("Classic", WeaponCategory.Sidearm, cost: 0,
                fireRate: 0.148f, headDmg: 78f, bodyDmg: 26f, legDmg: 22f,
                magCap: 12, maxReserve: 36, reloadDuration: 1.5f,
                isAuto: false, isSilenced: false, prefab: pistolPrefab,
                offset: Vector3.zero, euler: Vector3.zero, scale: 1.0f);

            // 2. Ghost (Silenced Sidearm)
            CreateOrUpdateWeapon("Ghost", WeaponCategory.Sidearm, cost: 500,
                fireRate: 0.148f, headDmg: 105f, bodyDmg: 30f, legDmg: 25f,
                magCap: 15, maxReserve: 45, reloadDuration: 1.5f,
                isAuto: false, isSilenced: true, prefab: pistolPrefab,
                offset: Vector3.zero, euler: Vector3.zero, scale: 1.0f);

            // 3. Sheriff (Heavy Sidearm - 1 tap headshot)
            CreateOrUpdateWeapon("Sheriff", WeaponCategory.Sidearm, cost: 800,
                fireRate: 0.250f, headDmg: 160f, bodyDmg: 55f, legDmg: 47f,
                magCap: 6, maxReserve: 24, reloadDuration: 2.25f,
                isAuto: false, isSilenced: false, prefab: pistolPrefab,
                offset: Vector3.zero, euler: Vector3.zero, scale: 1.0f);

            // 4. Spectre (Silenced SMG)
            CreateOrUpdateWeapon("Spectre", WeaponCategory.SMG, cost: 1600,
                fireRate: 0.075f, headDmg: 78f, bodyDmg: 26f, legDmg: 22f,
                magCap: 30, maxReserve: 90, reloadDuration: 2.25f,
                isAuto: true, isSilenced: true, prefab: mp5Prefab,
                offset: new Vector3(0.04f, -0.04f, 0.10f), euler: new Vector3(0f, -90f, 0f), scale: 1.0f);

            // 5. Vandal (High-powered Rifle)
            CreateOrUpdateWeapon("Vandal", WeaponCategory.Rifle, cost: 2900,
                fireRate: 0.105f, headDmg: 160f, bodyDmg: 40f, legDmg: 34f,
                magCap: 25, maxReserve: 75, reloadDuration: 2.5f,
                isAuto: true, isSilenced: false, prefab: ak47Prefab,
                offset: new Vector3(0.04f, -0.06f, 0.12f), euler: new Vector3(0f, -90f, 0f), scale: 1.0f);

            // 6. Phantom (Silenced Rifle)
            CreateOrUpdateWeapon("Phantom", WeaponCategory.Rifle, cost: 2900,
                fireRate: 0.091f, headDmg: 156f, bodyDmg: 39f, legDmg: 33f,
                magCap: 30, maxReserve: 90, reloadDuration: 2.5f,
                isAuto: true, isSilenced: true, prefab: m16Prefab,
                offset: new Vector3(0.04f, -0.06f, 0.12f), euler: new Vector3(0f, -90f, 0f), scale: 1.0f);

            // 7. Operator (High-damage Sniper Rifle)
            CreateOrUpdateWeapon("Operator", WeaponCategory.Sniper, cost: 4700,
                fireRate: 1.333f, headDmg: 255f, bodyDmg: 150f, legDmg: 120f,
                magCap: 5, maxReserve: 10, reloadDuration: 3.7f,
                isAuto: false, isSilenced: false, prefab: barrettPrefab,
                offset: new Vector3(0.03f, -0.08f, 0.08f), euler: new Vector3(0f, -90f, 0f), scale: 0.85f);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[V-Strike] Successfully generated all 7 Valorant tactical weapons with PolyOne prefabs!");
        }

        private static void CreateOrUpdateWeapon(
            string name, WeaponCategory category, int cost,
            float fireRate, float headDmg, float bodyDmg, float legDmg,
            int magCap, int maxReserve, float reloadDuration,
            bool isAuto, bool isSilenced, GameObject prefab,
            Vector3 offset = default, Vector3 euler = default, float scale = 1.0f)
        {
            string assetPath = $"{WEAPONS_FOLDER}/{name}.asset";
            WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>(assetPath);

            if (weapon == null)
            {
                weapon = ScriptableObject.CreateInstance<WeaponData>();
                AssetDatabase.CreateAsset(weapon, assetPath);
            }

            weapon.Initialize(name, category, cost, fireRate, headDmg, bodyDmg, legDmg, magCap, maxReserve, reloadDuration, isAuto, isSilenced, prefab, offset, euler, scale);
            EditorUtility.SetDirty(weapon);
        }
    }
}
