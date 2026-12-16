using UnityEngine;

namespace Makework
{
    public class GearboxSimulation : MonoBehaviour
    {
        private GearboxModel model;
        private int driverTeeth = 16, drivenTeeth = 28;
        private float inputRpm = 120f, inputTorque = 8f, angle;
        private bool running;

        public void Initialize(GearboxModel gearbox)
        {
            model = gearbox;
            model.SetGearTeeth(driverTeeth, drivenTeeth);
        }

        public void SetRunning(bool value) { running = value; }

        public void Step(float deltaTime)
        {
            if (!running || model == null) return;
            angle += inputRpm * 6f * deltaTime;
            float ratio = (float)driverTeeth / drivenTeeth;
            model.RotateGears(angle, -angle * ratio);
        }

        public void ChangeDriverTeeth(int delta)
        {
            driverTeeth = Mathf.Clamp(driverTeeth + delta, 10, 24);
            model.SetGearTeeth(driverTeeth, drivenTeeth);
        }

        public void ChangeDrivenTeeth(int delta)
        {
            drivenTeeth = Mathf.Clamp(drivenTeeth + delta, 18, 40);
            model.SetGearTeeth(driverTeeth, drivenTeeth);
        }

        public void Reset()
        {
            running = false; driverTeeth = 16; drivenTeeth = 28; angle = 0;
            model.SetGearTeeth(driverTeeth, drivenTeeth);
            model.RotateGears(0, 0);
        }

        public string GetReadout()
        {
            float ratio = (float)driverTeeth / drivenTeeth;
            float outputRpm = inputRpm * ratio;
            float outputTorque = inputTorque / ratio;
            return "INPUT " + driverTeeth + "T  →  OUTPUT " + drivenTeeth + "T   |   RATIO " +
                ratio.ToString("0.00") + ":1   |   OUTPUT " + outputRpm.ToString("0") +
                " RPM   |   IDEAL TORQUE " + outputTorque.ToString("0.0") + " Nm";
        }
    }
}