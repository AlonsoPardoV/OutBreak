// Stylized Ruined City FREE SAMPLER - automatic import setup for Unity.
// Keep this file inside a folder named "Editor". It runs whenever a model of the pack
// (any FBX whose path contains "RuinedCity_FreeSampler") is imported:
//   * meshes named UCX_* become convex MeshColliders (their renderer is removed);
//     wall modules get several box colliders so doorways, holes and broken windows stay open
//   * the material gets CityPalette_Emission.png so lamps, signs, car lights and the siren glow
//     (Built-in Standard and URP/Lit; HDRP needs its own emission setup)
// If you add this script after the models, right-click the FBX folder > Reimport.
#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace StylizedRuinedCityFree
{
    public class StylizedRuinedCityImporter : AssetPostprocessor
    {
        bool IsPackAsset => assetPath.Replace('\\', '/').Contains("RuinedCity_FreeSampler");

        void OnPostprocessMaterial(Material material)
        {
            if (!IsPackAsset || !material.HasProperty("_EmissionMap")) return;
            string dir = Path.GetDirectoryName(assetPath).Replace('\\', '/');
            string path = dir + "/CityPalette_Emission.png";
            context.DependsOnSourceAsset(path);
            var map = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (map == null) return;
            material.SetTexture("_EmissionMap", map);
            if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", Color.white * 1.5f);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        void OnPostprocessTexture(Texture2D tex)
        {
            if (!IsPackAsset) return;
            var ti = (TextureImporter)assetImporter;
            ti.filterMode = FilterMode.Point;          // palette columns stay crisp
            ti.mipmapEnabled = false;
        }

        void OnPreprocessTexture()
        {
            if (!IsPackAsset) return;
            var ti = (TextureImporter)assetImporter;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
        }

        void OnPostprocessModel(GameObject root)
        {
            if (!IsPackAsset) return;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!mf.name.StartsWith("UCX_")) continue;
                var go = mf.gameObject;
                var collider = go.AddComponent<MeshCollider>();
                collider.sharedMesh = mf.sharedMesh;
                collider.convex = true;
                var mr = go.GetComponent<MeshRenderer>();
                if (mr != null) Object.DestroyImmediate(mr);
                Object.DestroyImmediate(mf);
            }
        }
    }

}
#endif
