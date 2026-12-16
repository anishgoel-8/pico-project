using UnityEngine;
using System.Collections.Generic;

namespace Makework
{
    public class GearboxModel : MonoBehaviour
    {
        public Transform DriverGear { get; private set; }
        public Transform DrivenGear { get; private set; }

        private readonly List<Part> parts = new List<Part>();
        private Part driverPart, drivenPart, inputShaftPart, outputShaftPart, inputBearingPart, outputBearingPart;
        private Transform inputLabel, outputLabel;
        private MeshFilter driverFilter, drivenFilter;
        private MeshCollider driverCollider, drivenCollider;
        private Material driverMaterial, drivenMaterial;
        private int driverTeeth = 16, drivenTeeth = 28;
        private bool exploded;

        public void Build()
        {
            var steel = MakeworkBootstrap.MakeMaterial(new Color(.55f, .67f, .78f));
            var dark = MakeworkBootstrap.MakeMaterial(new Color(.12f, .18f, .25f));
            driverMaterial = MakeworkBootstrap.MakeMaterial(new Color(.10f, .58f, .88f));
            drivenMaterial = MakeworkBootstrap.MakeMaterial(new Color(1f, .48f, .16f));
            var teal = MakeworkBootstrap.MakeMaterial(new Color(.16f, .83f, .72f));

            AddPrimitive("Gearbox Base", PrimitiveType.Cube, new Vector3(0, -.38f, 0), new Vector3(1.95f, .12f, .9f), dark, new Vector3(0, -.8f, 0));
            AddPrimitive("Rear Plate", PrimitiveType.Cube, new Vector3(0, 0, -.36f), new Vector3(1.95f, .8f, .09f), steel, new Vector3(0, 0, -.8f));
            AddPrimitive("Top Cover", PrimitiveType.Cube, new Vector3(0, .43f, 0), new Vector3(1.95f, .10f, .9f), steel, new Vector3(0, .9f, 0));

            driverPart = AddGear("Input Gear", driverTeeth, driverMaterial, new Vector3(-.385f, .02f, .02f), new Vector3(-.65f, .15f, .7f));
            drivenPart = AddGear("Output Gear", drivenTeeth, drivenMaterial, new Vector3(.385f, .02f, .02f), new Vector3(.65f, -.15f, .7f));
            DriverGear = driverPart.Transform;
            DrivenGear = drivenPart.Transform;

            inputShaftPart = AddPrimitive("Input Shaft", PrimitiveType.Cylinder, new Vector3(-.385f, .02f, -.20f), new Vector3(.075f, .34f, .075f), teal, new Vector3(-.7f, 0, -.8f), Quaternion.Euler(90, 0, 0));
            outputShaftPart = AddPrimitive("Output Shaft", PrimitiveType.Cylinder, new Vector3(.385f, .02f, -.20f), new Vector3(.075f, .34f, .075f), teal, new Vector3(.7f, 0, -.8f), Quaternion.Euler(90, 0, 0));
            inputBearingPart = AddPrimitive("Input Bearing", PrimitiveType.Cylinder, new Vector3(-.385f, .02f, -.27f), new Vector3(.13f, .07f, .13f), steel, new Vector3(-.85f, -.2f, -.7f));
            outputBearingPart = AddPrimitive("Output Bearing", PrimitiveType.Cylinder, new Vector3(.385f, .02f, -.27f), new Vector3(.13f, .07f, .13f), steel, new Vector3(.85f, .2f, -.7f));
            inputLabel = AddLabel("INPUT", new Vector3(-.385f, .62f, .05f), driverMaterial);
            outputLabel = AddLabel("OUTPUT", new Vector3(.385f, .62f, .05f), drivenMaterial);
        }

        private Part AddGear(string name, int teeth, Material material, Vector3 position, Vector3 offset)
        {
            var go = new GameObject(name + " · " + teeth + "T");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = position;
            var mesh = GearMeshFactory.Create(teeth, teeth * .0175f, .13f);
            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            var collider = go.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            var part = new Part(go.transform, position, offset);
            parts.Add(part);
            if (name == "Input Gear") { driverFilter = filter; driverCollider = collider; }
            else { drivenFilter = filter; drivenCollider = collider; }
            return part;
        }

        private Part AddPrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, Vector3 offset, Quaternion? rotation = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            if (rotation.HasValue) go.transform.localRotation = rotation.Value;
            go.GetComponent<Renderer>().sharedMaterial = material;
            var part = new Part(go.transform, position, offset);
            parts.Add(part);
            return part;
        }

        private Transform AddLabel(string value, Vector3 position, Material material)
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
            return go.transform;
        }

        public void SetExploded(bool value)
        {
            exploded = value;
            ApplyPartPositions();
        }

        public void SetGearTeeth(int driver, int driven)
        {
            driverTeeth = driver;
            drivenTeeth = driven;
            float driverRadius = driverTeeth * .0175f;
            float drivenRadius = drivenTeeth * .0175f;
            float halfCenterDistance = (driverRadius + drivenRadius) * .5f;

            ReplaceGearMesh(driverFilter, driverCollider, driverTeeth, driverRadius);
            ReplaceGearMesh(drivenFilter, drivenCollider, drivenTeeth, drivenRadius);
            driverPart.Original = new Vector3(-halfCenterDistance, .02f, .02f);
            drivenPart.Original = new Vector3(halfCenterDistance, .02f, .02f);
            inputShaftPart.Original = new Vector3(-halfCenterDistance, .02f, -.20f);
            outputShaftPart.Original = new Vector3(halfCenterDistance, .02f, -.20f);
            inputBearingPart.Original = new Vector3(-halfCenterDistance, .02f, -.27f);
            outputBearingPart.Original = new Vector3(halfCenterDistance, .02f, -.27f);
            inputLabel.localPosition = new Vector3(-halfCenterDistance, .62f, .05f);
            outputLabel.localPosition = new Vector3(halfCenterDistance, .62f, .05f);
            DriverGear.name = "Input Gear · " + driverTeeth + "T";
            DrivenGear.name = "Output Gear · " + drivenTeeth + "T";
            ApplyPartPositions();
        }

        private void ReplaceGearMesh(MeshFilter filter, MeshCollider collider, int teeth, float radius)
        {
            var mesh = GearMeshFactory.Create(teeth, radius, .13f);
            collider.sharedMesh = null;
            filter.sharedMesh = mesh;
            collider.sharedMesh = mesh;
        }

        private void ApplyPartPositions()
        {
            foreach (var part in parts)
                part.Transform.localPosition = exploded ? part.Original + part.Offset : part.Original;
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
                float x = Mathf.Cos(a) * radius, y = Mathf.Sin(a) * radius;
                vertices[i] = new Vector3(x, y, -thickness * .5f);
                vertices[i + count] = new Vector3(x, y, thickness * .5f);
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