using System.Collections;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;
using UWE;

namespace TheRedPlague.Content.SurvivorBases;

[PrefabClass]
public static class BrokenBaseHatch
{
    public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("TRP_BrokenBaseHatch");

    [PrefabRegistration]
    private static void Register()
    {
        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(GeneratePrefab);
        prefab.Register();
    }

    private static IEnumerator GeneratePrefab(IOut<GameObject> prefab)
    {
        var obj = new GameObject(Info.ClassID);
        obj.SetActive(false);
        
        var request = PrefabDatabase.GetPrefabForFilenameAsync("Assets/Prefabs/Base/GeneratorPieces/BaseCorridorHatch.prefab");
        yield return request;
        if (!request.TryGetPrefab(out var baseCorridorHatch))
        {
            Plugin.Logger.LogError("Failed to load prefab with name BaseCorridorHatch!");
            yield break;
        }
        
        var model = Object.Instantiate(baseCorridorHatch, obj.transform);
        model.transform.localPosition = new Vector3(0f, 0f, -2.5f);
        model.transform.localRotation = new Quaternion(0f, 0f, 0f, 1f);
        model.SetActive(true);
        StripComponents(model);
        
        PrefabUtils.AddBasicComponents(obj, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Medium);

        prefab.Set(obj);
    }

    private static void StripComponents(GameObject obj)
    {
        AbandonedBaseUtils.StripComponents(obj, new Color(0.1f, 0f, 0f), false);
    }
}