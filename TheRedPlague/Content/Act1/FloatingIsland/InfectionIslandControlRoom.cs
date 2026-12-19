using System;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using TheRedPlague.Framework.Behaviour.Fixes;
using TheRedPlague.Framework.Migration;
using UnityEngine;

namespace TheRedPlague.Content.Act1.FloatingIsland;

[Obsolete("This prefab was made obsolete in Act 3. The old instance will be automatically deleted (by ID).")]
[PrefabClass]
public static class InfectionIslandControlRoom
{
    [PrefabRegistration]
    private static void Register()
    {
        var infectionControlRoomPrefab = new CustomPrefab(PrefabInfo.WithTechType("InfectionControlRoom")
            .WithFolderPath(TrpPrefabFolders.Precursor));
        var infectionControlRoomTemplate =
            new CloneTemplate(infectionControlRoomPrefab.Info, "963fa3a3-9192-4912-8c8d-d0d98f22ed13");
        infectionControlRoomTemplate.ModifyPrefab += go =>
        {
            go.transform.GetChild(0).gameObject.SetActive(false);
            go.transform.GetChild(3).gameObject.SetActive(false);
            var colliders = go.transform.Find("Control_Room_Collision/Cube").GetComponents<Collider>();
            var colliderIndicesToDisable = new int[] { 11, 12, 19, 49 };
            foreach (var index in colliderIndicesToDisable)
            {
                colliders[index].enabled = false;
            }

            var modelParent = go.transform.Find("Precursor_Gun_ControlRoom");
            var modelIndicesToDisable = new[] { 66, 67, 69, 70, 78, 100, 110, 111, 112, 113 };
            foreach (var index in modelIndicesToDisable)
            {
                modelParent.GetChild(index).gameObject.SetActive(false);
            }

            go.AddComponent<StupidAssInfectionControlRoomFix>();
            go.AddComponent<DestroyIfIdMatches>().ids = ["0cd6763e-59f6-49bd-ae15-3b99856e5572"];
        };
        infectionControlRoomPrefab.SetGameObject(infectionControlRoomTemplate);
        infectionControlRoomPrefab.Register();
    }
}