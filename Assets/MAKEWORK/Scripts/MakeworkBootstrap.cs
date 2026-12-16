using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Makework
{
    public class MakeworkBootstrap : MonoBehaviour
    {
        private GearboxModel model;
        private GearboxSimulation simulation;
        private Text statusText, statsText;
        private bool exploded, running;
        private bool rightPrimary, rightSecondary, leftPrimary, leftSecondary;
        private float refreshTimer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void CreateAtLaunch()
        {
            if (FindObjectOfType<MakeworkBootstrap>() != null) return;
            new GameObject("MAKEWORK Runtime").AddComponent<MakeworkBootstrap>();
        }

        private void Start()
        {
            RenderSettings.ambientLight = new Color(.36f, .40f, .48f);
            var lightObject = new GameObject("MAKEWORK Key Light");
            lightObject.transform.rotation = Quaternion.Euler(45, -30, 0);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;

            Camera camera = Camera.main;
            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
                cameraObject.transform.position = new Vector3(0, 1.6f, -3.4f);
            }

            Vector3 target = camera.transform.TransformPoint(new Vector3(0, -.05f, 2.1f));
            var root = new GameObject("MAKEWORK Gearbox Lab");
            root.transform.position = target;
            // Local +Z faces the viewer so the rear plate sits behind the gears.
            root.transform.rotation = Quaternion.LookRotation(camera.transform.position - root.transform.position, Vector3.up);
            model = root.AddComponent<GearboxModel>();
            model.Build();
            simulation = root.AddComponent<GearboxSimulation>();
            simulation.Initialize(model);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Lab Floor";
            floor.transform.position = new Vector3(target.x, target.y - 1.15f, target.z + .2f);
            floor.transform.localScale = new Vector3(2.5f, 1, 2.5f);
            floor.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(.055f, .075f, .11f));
            CreateWorldUI(camera.transform);
            RefreshUI();
        }

        private void Update()
        {
            if (model == null) return;
            if (Input.GetKeyDown(KeyCode.E)) ToggleExplode();
            if (Input.GetKeyDown(KeyCode.R)) Assemble();
            if (Input.GetKeyDown(KeyCode.Space)) ToggleSimulation();
            if (Input.GetKeyDown(KeyCode.LeftArrow)) simulation.ChangeDriverTeeth(-1);
            if (Input.GetKeyDown(KeyCode.RightArrow)) simulation.ChangeDriverTeeth(1);
            if (Input.GetKeyDown(KeyCode.DownArrow)) simulation.ChangeDrivenTeeth(-1);
            if (Input.GetKeyDown(KeyCode.UpArrow)) simulation.ChangeDrivenTeeth(1);
            ReadXRInput();
            if (running) simulation.Step(Time.deltaTime);
            refreshTimer += Time.deltaTime;
            if (refreshTimer > .12f) { refreshTimer = 0; RefreshUI(); }
        }

        private void ReadXRInput()
        {
            var devices = new List<UnityEngine.XR.InputDevice>();
            UnityEngine.XR.InputDevices.GetDevicesAtXRNode(UnityEngine.XR.XRNode.RightHand, devices);
            foreach (var device in devices)
            {
                bool value;
                if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out value) && value && !rightPrimary) ToggleExplode();
                if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out value) && value && !rightSecondary) ToggleSimulation();
                device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out rightPrimary);
                device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out rightSecondary);
            }
            devices.Clear();
            UnityEngine.XR.InputDevices.GetDevicesAtXRNode(UnityEngine.XR.XRNode.LeftHand, devices);
            foreach (var device in devices)
            {
                bool value;
                if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out value) && value && !leftPrimary) simulation.ChangeDriverTeeth(-1);
                if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out value) && value && !leftSecondary) simulation.ChangeDriverTeeth(1);
                device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out leftPrimary);
                device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out leftSecondary);
            }
        }

        private void CreateWorldUI(Transform cameraTransform)
        {
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasObject = new GameObject("MAKEWORK Control Panel", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = cameraTransform.GetComponent<Camera>();
            canvasObject.transform.SetParent(cameraTransform, false);
            canvasObject.transform.localPosition = new Vector3(0, -.48f, 1.25f);
            canvasObject.transform.localScale = Vector3.one * .0014f;
            canvasObject.GetComponent<RectTransform>().sizeDelta = new Vector2(900, 300);

            var panel = UIObject("Panel", canvasObject.transform, new Vector2(900, 300), Vector2.zero);
            var panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(.025f, .045f, .075f, .96f);
            var title = MakeText("MAKEWORK  /  WHAT IF LAB", panel.transform, 32, new Vector2(850, 55), new Vector2(0, 112));
            title.fontStyle = FontStyle.Bold;
            title.color = new Color(.45f, .86f, 1);
            statusText = MakeText("", panel.transform, 22, new Vector2(850, 38), new Vector2(0, 66));
            statusText.color = Color.white;
            statsText = MakeText("", panel.transform, 20, new Vector2(850, 38), new Vector2(0, 24));
            statsText.color = new Color(.75f, .84f, .94f);
            var hint = MakeText("E: explode  |  R: reassemble  |  SPACE: run  |  arrows: change gear teeth", panel.transform, 16, new Vector2(850, 30), new Vector2(0, -22));
            hint.color = new Color(.55f, .67f, .78f);
            MakeButton("EXPLODE", panel.transform, new Vector2(-280, -92), ToggleExplode);
            MakeButton("REASSEMBLE", panel.transform, new Vector2(-90, -92), Assemble);
            MakeButton("RUN / PAUSE", panel.transform, new Vector2(100, -92), ToggleSimulation);
            MakeButton("RESET", panel.transform, new Vector2(290, -92), ResetExperiment);
        }

        private GameObject UIObject(string name, Transform parent, Vector2 size, Vector2 position)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return go;
        }

        private Text MakeText(string value, Transform parent, int size, Vector2 dimensions, Vector2 position)
        {
            var text = UIObject("Text", parent, dimensions, position).AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private void MakeButton(string label, Transform parent, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            var go = UIObject(label, parent, new Vector2(170, 54), position);
            var image = go.AddComponent<Image>();
            image.color = new Color(.08f, .34f, .52f, 1);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            var text = MakeText(label, go.transform, 18, new Vector2(160, 48), Vector2.zero);
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
        }

        private void ToggleExplode() { exploded = !exploded; model.SetExploded(exploded); RefreshUI(); }
        private void Assemble() { exploded = false; model.SetExploded(false); RefreshUI(); }
        private void ToggleSimulation() { running = !running; simulation.SetRunning(running); RefreshUI(); }
        private void ResetExperiment()
        {
            running = false; exploded = false; simulation.Reset(); model.SetExploded(false); RefreshUI();
        }
        private void RefreshUI()
        {
            if (statusText == null || simulation == null) return;
            statusText.text = (exploded ? "EXPLODED VIEW" : "ASSEMBLED VIEW") + "  //  " + (running ? "SIMULATION RUNNING" : "PAUSED");
            statsText.text = simulation.GetReadout();
        }

        public static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}