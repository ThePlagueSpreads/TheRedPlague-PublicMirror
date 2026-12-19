using System.Collections;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;
using UWE;

namespace TheRedPlague.Content.Environment.Precursor;

[PrefabClass]
public static class PrecursorThruster
{
    private static PrefabInfo Info { get; } = PrefabInfo.WithTechType("PrecursorThruster")
        .WithFolderPath(TrpPrefabFolders.Precursor);

    private static PrefabInfo UnloadableInfo { get; } = PrefabInfo.WithTechType("PrecursorThrusterUnloadable")
        .WithFolderPath(TrpPrefabFolders.Precursor);

    [PrefabRegistration]
    private static void Register()
    {
        var globalVariant = new CustomPrefab(Info);
        globalVariant.SetGameObject(GetGlobalPrefab);
        globalVariant.Register();
        
        var unloadableVariant = new CustomPrefab(UnloadableInfo);
        unloadableVariant.SetGameObject(GetUnloadablePrefab);
        unloadableVariant.Register();
    }

    private static IEnumerator GetGlobalPrefab(IOut<GameObject> prefab)
    {
        yield return GetPrefab(prefab, LargeWorldEntity.CellLevel.Global);
    }
    
    private static IEnumerator GetUnloadablePrefab(IOut<GameObject> prefab)
    {
        yield return GetPrefab(prefab, LargeWorldEntity.CellLevel.VeryFar);
    }

    private static IEnumerator GetPrefab(IOut<GameObject> prefab, LargeWorldEntity.CellLevel cellLevel)
    {
        var request = PrefabDatabase.GetPrefabAsync("e8143977-448e-4202-b780-83485fa5f31a");
        yield return request;
        if (!request.TryGetPrefab(out var antechamber))
        {
            Plugin.Logger.LogError("Failed to load antechamber prefab!");
        }

        var obj = UWE.Utils.InstantiateDeactivated(antechamber.transform
            .Find("Precursor_Prison_Interior_Antechamber/anim_PrecPillar_root/anim_precPillarUpper_root")
            .gameObject);

        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType, cellLevel);

        obj
            .gameObject.GetComponentInChildren<Renderer>(true).materials[1]
            .SetColor(ShaderPropertyID._GlowColor, new Color(0.5f, 1f, 0.5f));

        var vfx = Object.Instantiate(AssetBundles.Core.LoadAsset<GameObject>("PrecursorThrusterVFX"),
            obj.transform);

        vfx.transform.localPosition = Vector3.zero;
        vfx.transform.localRotation = Quaternion.identity;

        obj.AddComponent<ConstructionObstacle>();

        prefab.Set(obj);
    }
}