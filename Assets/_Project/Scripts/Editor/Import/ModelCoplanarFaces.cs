using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace FeverDream.EditorTools.Import
{
    /// <summary>
    /// The kit builds its models from overlapping primitives, and a detail often lies exactly on the face it decorates
    /// (light strips on a post, a dark kick plate on a cabinet, a guard on a handle). Two faces of different materials
    /// in one plane fight for the same pixels and flicker as a jagged pattern. On import, the smaller face of every such
    /// pair is lifted a few millimetres along its normal so it always draws on top, within a mesh and between the parts
    /// of one model. The source file is not changed.
    /// </summary>
    public sealed class ModelCoplanarFaces : AssetPostprocessor
    {
        private const string ModelsRoot = "Assets/_Project/Art/Models/";
        /// <summary>Faces closer than this along their normal count as one plane.</summary>
        private const float PlaneTolerance = 0.0015f;
        /// <summary>Overlaps thinner than this are faces that only touch at an edge.</summary>
        private const float MinOverlap = 0.002f;
        /// <summary>Per layer: a detail on a detail is lifted twice as far.</summary>
        private const float Lift = 0.004f;
        private const int MaxPasses = 4;
        private const int SharedVertex = -2;

        /// <summary>One mesh of the model, with its placement in the model's root space.</summary>
        private sealed class Part
        {
            public Mesh Mesh;
            public Matrix4x4 ToRoot;
            public Matrix4x4 FromRoot;
            public string[] Materials;
            public Vector3[] Vertices;
            public int[][] Triangles;
            /// <summary>Per vertex: the one sub-mesh that uses it, or <see cref="SharedVertex"/>.</summary>
            public int[] Owner;
        }

        private sealed class Face
        {
            public Part Part;
            public int SubMesh;
            /// <summary>Position of the first corner in its sub-mesh's index list.</summary>
            public int Index;
            public string Material;
            public Vector3 Normal;
            public float Distance;
            public float Area;
            public Vector2[] Flat;
            public float PlaneArea;
            public int Layer;
        }

        public override uint GetVersion() => 6;

        /// <summary>After <see cref="ModelGeometryCuts"/>, so cut faces are not lifted.</summary>
        public override int GetPostprocessOrder() => 10;

        private void OnPostprocessModel(GameObject root)
        {
            if (!assetPath.StartsWith(ModelsRoot))
            {
                return;
            }

            var parts = new List<Part>();
            var seen = new HashSet<Mesh>();
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                Mesh mesh = renderer is SkinnedMeshRenderer skinned
                    ? skinned.sharedMesh
                    : renderer.GetComponent<MeshFilter>() != null ? renderer.GetComponent<MeshFilter>().sharedMesh : null;
                // A mesh used twice would be lifted for one placement only, and blend shapes would lose their match.
                if (mesh == null || !seen.Add(mesh) || mesh.blendShapeCount > 0)
                {
                    continue;
                }
                Matrix4x4 toRoot = root.transform.worldToLocalMatrix * renderer.transform.localToWorldMatrix;
                var part = new Part
                {
                    Mesh = mesh,
                    ToRoot = toRoot,
                    FromRoot = toRoot.inverse,
                    Materials = new string[mesh.subMeshCount],
                };
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < part.Materials.Length; i++)
                {
                    Material material = i < materials.Length ? materials[i] : null;
                    part.Materials[i] = material != null ? material.name : mesh.name + "#" + i;
                }
                parts.Add(part);
            }

            // A lifted detail can land in the plane of another one, so repeat until every plane is clean.
            for (int pass = 0; pass < MaxPasses && Separate(parts); pass++)
            {
            }
        }

        /// <summary>Returns whether anything was lifted.</summary>
        private static bool Separate(List<Part> parts)
        {
            var planes = new Dictionary<Vector3Int, List<Face>>();
            foreach (Part part in parts)
            {
                Read(part);
                for (int subMesh = 0; subMesh < part.Triangles.Length; subMesh++)
                {
                    int[] list = part.Triangles[subMesh];
                    for (int i = 0; i < list.Length; i += 3)
                    {
                        Face face = MakeFace(part, subMesh, i);
                        if (face == null)
                        {
                            continue;
                        }
                        var key = Vector3Int.RoundToInt(face.Normal * 50f);
                        if (!planes.TryGetValue(key, out List<Face> faces))
                        {
                            planes[key] = faces = new List<Face>();
                        }
                        faces.Add(face);
                    }
                }
            }

            var lifted = new List<Face>();
            foreach (List<Face> faces in planes.Values)
            {
                faces.Sort((x, y) => x.Distance.CompareTo(y.Distance));
                MeasurePlanes(faces);
                LayerOverlaps(faces);
                SpreadLayers(faces);
                lifted.AddRange(faces.FindAll(face => face.Layer > 0));
            }
            if (lifted.Count == 0)
            {
                return false;
            }

            foreach (Part part in parts)
            {
                List<Face> own = lifted.FindAll(face => face.Part == part);
                if (own.Count > 0)
                {
                    Apply(part, own);
                }
            }
            return true;
        }

        private static void Read(Part part)
        {
            Mesh mesh = part.Mesh;
            part.Vertices = mesh.vertices;
            part.Triangles = new int[mesh.subMeshCount][];
            part.Owner = new int[part.Vertices.Length];
            for (int i = 0; i < part.Owner.Length; i++)
            {
                part.Owner[i] = -1;
            }
            for (int subMesh = 0; subMesh < mesh.subMeshCount; subMesh++)
            {
                int[] list = part.Triangles[subMesh] = mesh.GetTriangles(subMesh);
                foreach (int vertex in list)
                {
                    int owner = part.Owner[vertex];
                    part.Owner[vertex] = owner == -1 || owner == subMesh ? subMesh : SharedVertex;
                }
            }
        }

        private static Face MakeFace(Part part, int subMesh, int index)
        {
            int[] list = part.Triangles[subMesh];
            Vector3 a = part.ToRoot.MultiplyPoint3x4(part.Vertices[list[index]]);
            Vector3 b = part.ToRoot.MultiplyPoint3x4(part.Vertices[list[index + 1]]);
            Vector3 c = part.ToRoot.MultiplyPoint3x4(part.Vertices[list[index + 2]]);
            Vector3 cross = Vector3.Cross(b - a, c - a);
            float area = cross.magnitude * 0.5f;
            if (area < 1e-6f)
            {
                return null;
            }
            Vector3 normal = cross.normalized;
            Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            Vector3 v = Vector3.Cross(normal, u);
            return new Face
            {
                Part = part,
                SubMesh = subMesh,
                Index = index,
                Material = part.Materials[subMesh],
                Normal = normal,
                Distance = Vector3.Dot(normal, a),
                Area = area,
                Flat = new[]
                {
                    new Vector2(Vector3.Dot(a, u), Vector3.Dot(a, v)),
                    new Vector2(Vector3.Dot(b, u), Vector3.Dot(b, v)),
                    new Vector2(Vector3.Dot(c, u), Vector3.Dot(c, v)),
                },
            };
        }

        /// <summary>How much of each material lies in a face's plane: the larger one is the surface, the smaller the detail.</summary>
        private static void MeasurePlanes(List<Face> faces)
        {
            for (int i = 0; i < faces.Count; i++)
            {
                for (int j = i; j < faces.Count && faces[j].Distance - faces[i].Distance < PlaneTolerance; j++)
                {
                    if (faces[i].Material != faces[j].Material)
                    {
                        continue;
                    }
                    faces[i].PlaneArea += faces[j].Area;
                    if (j != i)
                    {
                        faces[j].PlaneArea += faces[i].Area;
                    }
                }
            }
        }

        /// <summary>A face is lifted one layer for every larger material it overlaps in its plane.</summary>
        private static void LayerOverlaps(List<Face> faces)
        {
            for (int i = 0; i < faces.Count; i++)
            {
                var under = new HashSet<string>();
                for (int dir = -1; dir <= 1; dir += 2)
                {
                    for (int j = i + dir; j >= 0 && j < faces.Count
                        && Mathf.Abs(faces[j].Distance - faces[i].Distance) < PlaneTolerance; j += dir)
                    {
                        Face other = faces[j];
                        if (other.Material == faces[i].Material || !Below(other, faces[i])
                            || under.Contains(other.Material) || !Overlap(faces[i].Flat, other.Flat))
                        {
                            continue;
                        }
                        under.Add(other.Material);
                    }
                }
                faces[i].Layer = under.Count;
            }
        }

        /// <summary>The larger material stays down; of two equal ones, the first by name.</summary>
        private static bool Below(Face other, Face face)
        {
            float difference = other.PlaneArea - face.PlaneArea;
            return difference > 1e-6f
                || (difference >= -1e-6f && string.CompareOrdinal(other.Material, face.Material) < 0);
        }

        /// <summary>
        /// Lifts the whole detail, not only its overlapping triangles: a face split between two heights would show a
        /// crease where its triangles meet.
        /// </summary>
        private static void SpreadLayers(List<Face> faces)
        {
            for (int i = 0; i < faces.Count; i++)
            {
                for (int j = i + 1; j < faces.Count && faces[j].Distance - faces[i].Distance < PlaneTolerance; j++)
                {
                    if (faces[i].Material == faces[j].Material)
                    {
                        int layer = Mathf.Max(faces[i].Layer, faces[j].Layer);
                        faces[i].Layer = faces[j].Layer = layer;
                    }
                }
            }
        }

        private static void Apply(Part part, List<Face> lifted)
        {
            // Unity welds equal corners of different materials into one vertex. A lifted detail gets its own copy,
            // or it would drag the face under it along.
            var copies = new Dictionary<long, int>();
            var sources = new List<int>();
            var lifts = new Dictionary<int, Vector3>();
            foreach (Face face in lifted)
            {
                int[] list = part.Triangles[face.SubMesh];
                Vector3 lift = part.FromRoot.MultiplyVector(face.Normal * (Lift * face.Layer));
                for (int k = face.Index; k < face.Index + 3; k++)
                {
                    int vertex = list[k];
                    if (part.Owner[vertex] == SharedVertex)
                    {
                        long key = (long)vertex * 1024 + face.SubMesh;
                        if (!copies.TryGetValue(key, out int copy))
                        {
                            copy = part.Vertices.Length + sources.Count;
                            copies[key] = copy;
                            sources.Add(vertex);
                        }
                        list[k] = copy;
                    }
                    AddLift(lifts, list[k], lift);
                }
            }

            Mesh mesh = part.Mesh;
            if (sources.Count > 0)
            {
                AppendCopies(mesh, sources);
            }
            var positions = new List<Vector3>();
            mesh.GetVertices(positions);
            foreach (KeyValuePair<int, Vector3> lift in lifts)
            {
                positions[lift.Key] += lift.Value;
            }
            mesh.SetVertices(positions);
            for (int subMesh = 0; subMesh < part.Triangles.Length; subMesh++)
            {
                mesh.SetTriangles(part.Triangles[subMesh], subMesh, false);
            }
            mesh.RecalculateBounds();
        }

        /// <summary>A vertex shared by faces in different planes takes each plane's lift once.</summary>
        private static void AddLift(Dictionary<int, Vector3> lifts, int vertex, Vector3 lift)
        {
            if (!lifts.TryGetValue(vertex, out Vector3 current))
            {
                lifts[vertex] = lift;
                return;
            }
            Vector3 direction = lift.normalized;
            float along = Vector3.Dot(current, direction);
            if (along < lift.magnitude)
            {
                lifts[vertex] = current + direction * (lift.magnitude - along);
            }
        }

        /// <summary>
        /// Appends a copy of each source vertex with all its attributes. Every attribute is read before the vertex
        /// count changes, because Unity resizes the others when the positions are set.
        /// </summary>
        private static void AppendCopies(Mesh mesh, List<int> sources)
        {
            var positions = new List<Vector3>();
            mesh.GetVertices(positions);
            List<Vector3> normals = null;
            if (mesh.HasVertexAttribute(VertexAttribute.Normal))
            {
                mesh.GetNormals(normals = new List<Vector3>());
            }
            List<Vector4> tangents = null;
            if (mesh.HasVertexAttribute(VertexAttribute.Tangent))
            {
                mesh.GetTangents(tangents = new List<Vector4>());
            }
            List<Color> colors = null;
            if (mesh.HasVertexAttribute(VertexAttribute.Color))
            {
                mesh.GetColors(colors = new List<Color>());
            }
            var uvs = new List<Vector4>[8];
            var uvDimensions = new int[8];
            for (int channel = 0; channel < uvs.Length; channel++)
            {
                if (mesh.HasVertexAttribute(VertexAttribute.TexCoord0 + channel))
                {
                    uvDimensions[channel] = mesh.GetVertexAttributeDimension(VertexAttribute.TexCoord0 + channel);
                    mesh.GetUVs(channel, uvs[channel] = new List<Vector4>());
                }
            }
            BoneWeight[] weights = mesh.HasVertexAttribute(VertexAttribute.BlendWeight) ? mesh.boneWeights : null;

            if (positions.Count + sources.Count > 65535)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }
            mesh.SetVertices(Appended(positions, sources));
            if (normals != null)
            {
                mesh.SetNormals(Appended(normals, sources));
            }
            if (tangents != null)
            {
                mesh.SetTangents(Appended(tangents, sources));
            }
            if (colors != null)
            {
                mesh.SetColors(Appended(colors, sources));
            }
            for (int channel = 0; channel < uvs.Length; channel++)
            {
                if (uvs[channel] == null)
                {
                    continue;
                }
                List<Vector4> values = Appended(uvs[channel], sources);
                if (uvDimensions[channel] == 2)
                {
                    mesh.SetUVs(channel, values.ConvertAll(value => (Vector2)value));
                }
                else if (uvDimensions[channel] == 3)
                {
                    mesh.SetUVs(channel, values.ConvertAll(value => (Vector3)value));
                }
                else
                {
                    mesh.SetUVs(channel, values);
                }
            }
            if (weights != null)
            {
                mesh.boneWeights = Appended(new List<BoneWeight>(weights), sources).ToArray();
            }
        }

        private static List<T> Appended<T>(List<T> values, List<int> sources)
        {
            foreach (int source in sources)
            {
                values.Add(values[source]);
            }
            return values;
        }

        /// <summary>Separating-axis test that ignores contact thinner than <see cref="MinOverlap"/>.</summary>
        private static bool Overlap(Vector2[] p, Vector2[] q)
        {
            return !Separated(p, q) && !Separated(q, p);
        }

        private static bool Separated(Vector2[] p, Vector2[] q)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector2 edge = p[(i + 1) % 3] - p[i];
                Vector2 axis = new Vector2(-edge.y, edge.x).normalized;
                float pMin = float.MaxValue, pMax = float.MinValue, qMin = float.MaxValue, qMax = float.MinValue;
                for (int k = 0; k < 3; k++)
                {
                    float dp = Vector2.Dot(p[k], axis);
                    float dq = Vector2.Dot(q[k], axis);
                    pMin = Mathf.Min(pMin, dp);
                    pMax = Mathf.Max(pMax, dp);
                    qMin = Mathf.Min(qMin, dq);
                    qMax = Mathf.Max(qMax, dq);
                }
                if (Mathf.Min(pMax, qMax) - Mathf.Max(pMin, qMin) < MinOverlap)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
