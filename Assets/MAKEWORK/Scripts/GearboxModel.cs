using UnityEngine;
using System.Collections.Generic;

namespace Makework
{
    public class GearboxModel : MonoBehaviour
    {
        public Transform DriverGear { get; private set; }
        public Transform DrivenGear { get; private set; }
        private readonly List<Part> parts = new List<Part>();

        public void Build()
        {
            var steel = MakeworkBootstrap.MakeMaterial(new Color(.55f, .67f, .78f));
            var dark = MakeworkBootstrap.MakeMaterial(new Color(.12f, .18f, .25f));
            var blue = MakeworkBootstrap.MakeMaterial(new Color(.10f, .58f, .88f));
            var orange = MakeworkBootstrap.MakeMaterial(new Color(1f, .48f, .16f));
            var teal = MakeworkBootstrap.MakeMaterial(new Color(.16f, .83f, .72f));

            AddPrimitive("Gearbox Base", PrimitiveType.Cube, new Vector3(0, -.38f, 0), new Vector3(1.95f, .12f, .9f), dark, new Vector3(0, -.8f, 0));
            AddPrimitive("Rear Plate", PrimitiveType.Cube, new Vector3(0, 0, -.36f), new Vector3(1.95f, .8f, .09f), steel, new Vector3(0, 0, -.8f));
            AddPrimitive("Top Cover", PrimitiveType.Cube, new Vector3(0, .43f, 0), new Vector3(1.95f, .10f, .9f), steel, new Vector3(0, .9f, 0));

            DriverGear = AddGear("Input Gear · 16T", 16, .28f, blue, new Vector3(-.39f, .02f, .02f), new Vector3(-.65f, .15f, .7f));
            DrivenGear = AddGear("Output Gear · 28T", 28, .49f, orange, new Vector3(.39f, .02f, .02f), new Vector3(.65f, -.15f, .7f));
            AddPrimitive("Input Shaft", PrimitiveType.Cylinder, new Vector3(-.39f, .02f, -.20f), new Vector3(.075f, .34f, .075f), teal, new Vector3(-.7f, 0, -.8f), Quaternion.Euler(90, 0, 0));
            AddPrimitive("Output Shaft", PrimitiveType.Cylinder, new Vector3(.39f, .02f, -.20f), new Vector3(.075f, .34f, .075f), teal, new Vector3(.7f, 0, -.8f), Quaternion.Euler(90, 0, 0));
            AddPrimitive("Input Bearing", PrimitiveType.Cylinder, new Vector3(-.39f, .02f, -.27f), new Vector3(.13f, .07f, .13f), steel, new Vector3(-.85f, -.2f, -.7f));
            AddPrimitive("Output Bearing", PrimitiveType.Cylinder, new Vector3(.39f, .02f, -.27f), new Vector3(.13f, .07f, .13f), steel, new Vector3(.85f, .2f, -.7f));
            AddLabel("INPUT", new Vector3(-.39f, .62f, .05f), blue);
            AddLabel("OUTPUT", new Vector3(.39f, .62f, .05f), orange);
        }

        private Transform AddGear(string name, int teeth, float pitchRadius, Material material, Vector3 position, Vector3 offset)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = position;
            var mesh = GearMeshFactory.Create(teeth, pitchRadius, .13f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
            parts.Add(new Part(go.transform, position, offset));
            return go.transform;
        }

        private void AddPrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, Vector3 offset, Quaternion? rotation = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            if (rotation.HasValue) go.transform.localRotation = rotation.Value;
            go.GetComponent<Renderer>().sharedMaterial = material;
            parts.Add(new Part(go.transform, position, offset));
        }

        private void AddLabel(string value, Vector3 position, Material material)
        {
            var go = new GameObject(value + " Label");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = position;
            var label = go.AddComponent<TextMesh>();
            label.text = value;
            label.fontSize = 48;
            label.characterSize = .035f;
            label.anchor = TextAnchor.MiddleCenter;
            label.color = material.color;
        }

        public void SetExploded(bool value)
        {
            foreach (var part in parts)
                part.Transform.localPosition = value ? part.Original + part.Offset : part.Original;
        }

        public void SetGearTeeth(int driver, int driven)
        {
            DriverGear.name = "Input Gear · " + driver + "T";
            DrivenGear.name = "Output Gear · " + driven + "T";
        }

        public void RotateGears(float driverDegrees, float drivenDegrees)
        {
            DriverGear.localRotation = Quaternion.Euler(0, 0, driverDegrees);
            DrivenGear.localRotation = Quaternion.Euler(0, 0, drivenDegrees);
        }

        private class Part
        {
            public Transform Transform;
            public Vector3 Original, Offset;
            public Part(Transform transform, Vector3 original, Vector3 offset)
            { Transform = transform; Original = original; Offset = offset; }
        }
    }

    public static class GearMeshFactory
    {
        public static Mesh Create(int teeth, float pitchRadius, float thickness)
        {
            int count = teeth * 4;
            var vertices = new Vector3[count * 2 + 2];
            var triangles = new List<int>();
            float root = pitchRadius - .035f, outer = pitchRadius + .035f;
            for (int i = 0; i < count; i++)
            {
                int tooth = i / 4, step = i % 4;
                float angle = tooth * Mathf.PI * 2f / teeth;
                float radius = (step == 1 || step == 2) ? outer : root;
                float a = angle + (step - 1.5f) * (Mathf.PI * 2f / teeth) * .19f;
                var point = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, thickness * .5f);
                vertices[i] = new Vector3(point.x, point.y, -thickness * .5f);
                vertices[i + count] = point;
            }
            int front = count * 2, back = front + 1;
            vertices[front] = new Vector3(0, 0, thickness * .5f);
            vertices[back] = new Vector3(0, 0, -thickness * .5f);
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                triangles.Add(i); triangles.Add(next); triangles.Add(next + count);
                triangles.Add(i); triangles.Add(next + count); triangles.Add(i + count);
                triangles.Add(front); triangles.Add(i + count); triangles.Add(next + count);
                triangles.Add(back); triangles.Add(next); triangles.Add(i);
            }
            var mesh = new Mesh { name = teeth + " Tooth Gear" };
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}