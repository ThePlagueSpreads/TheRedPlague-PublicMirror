using System.Collections.Generic;
using UnityEngine;
using WorldStreaming;

namespace TheRedPlague.Framework.Environment;

public class CutHoleInTerrain : MonoBehaviour
{
    public float holeRadius;
    public float holeColliderRadius;
    
    public bool disableRenderers;
    public bool disableColliders;
    public bool disableGrass;

    private readonly HashSet<IVoxelandChunk2> _handledChunks = new();
    private readonly HashSet<GameObject> _disabledLayers = new();

    private Vector3 GetHoleCenterPosition()
    {
        return transform.position;
    }

    private void Start()
    {
        InvokeRepeating(nameof(LazyUpdate), Random.value, 0.6f);
    }

    private void LazyUpdate()
    {
        if (!isActiveAndEnabled) return;
        
        var disableRadiusSqr = holeRadius * holeRadius;
        var disableColliderRadiusSqr = holeColliderRadius * holeColliderRadius;
        var levels = LargeWorld.main.streamer.streamerV2.clipmapStreamer.levels;

        foreach (var level in levels)
        {
            foreach (ClipmapCell cell in level.cells)
            {
                if (cell.chunk == null) continue;

                IVoxelandChunk2 voxelandChunk = cell.chunk;
            
                if (disableRenderers)
                {
                    foreach (var layer in voxelandChunk.hiRenders)
                    {
                        if (layer == null) continue;
                        HandleLayerObject(layer.gameObject, disableRadiusSqr);
                    }   
                }

                if (disableColliders && voxelandChunk.collision != null)
                {
                    HandleColliderObject(voxelandChunk.collision, disableColliderRadiusSqr);
                }
        
                if (disableGrass)
                {
                    foreach (var layer in voxelandChunk.grassRenders)
                    {
                        if (layer == null) continue;
                        HandleLayerObject(layer.gameObject, disableRadiusSqr);
                    }   
                }
            }
        }
    }
    
    private void HandleLayerObject(GameObject layer, float radiusSqr)
    {
        var active = Vector3.SqrMagnitude(layer.transform.position - GetHoleCenterPosition()) > radiusSqr;
        if (active && _disabledLayers.Contains(layer))
        {
            layer.SetActive(true);
            _disabledLayers.Remove(layer);
        }
        else if (!active)
        {
            layer.SetActive(false);
            _disabledLayers.Add(layer);
        }
    }
    
    private void HandleColliderObject(Collider terrainCollider, float radiusSqr) 
    {
        Vector3 closestPointOnBounds = terrainCollider.bounds.ClosestPoint(GetHoleCenterPosition());
        bool isInsideHole = Vector3.SqrMagnitude(closestPointOnBounds - GetHoleCenterPosition()) <= radiusSqr;

        if (isInsideHole)
        {
            terrainCollider.gameObject.SetActive(false);
            _disabledLayers.Add(terrainCollider.gameObject);
        }
    }

    private void OnDisable()
    {
        foreach (var layer in _disabledLayers)
        {
            if (layer == null) continue;
            layer.gameObject.SetActive(true);
        }
        _disabledLayers.Clear();
        _handledChunks.Clear();
    }
}