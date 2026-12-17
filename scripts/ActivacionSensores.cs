using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Gyro = UnityEngine.InputSystem.Gyroscope;

public class ActivacionSensores : MonoBehaviour {
  public TMP_Text sensorText;
  public GameObject sensorPanel;

  void OnEnable() {
    EnableIfAvailable(Accelerometer.current);
    EnableIfAvailable(Gyro.current);
    EnableIfAvailable(GravitySensor.current);
    EnableIfAvailable(AttitudeSensor.current);
    EnableIfAvailable(LinearAccelerationSensor.current);
    EnableIfAvailable(MagneticFieldSensor.current);
    EnableIfAvailable(LightSensor.current);
    EnableIfAvailable(PressureSensor.current);
    EnableIfAvailable(ProximitySensor.current);
    EnableIfAvailable(HumiditySensor.current);
    EnableIfAvailable(AmbientTemperatureSensor.current);
    EnableIfAvailable(StepCounter.current);
  }

  void OnDisable() {
    DisableIfAvailable(Accelerometer.current);
    DisableIfAvailable(Gyro.current);
    DisableIfAvailable(GravitySensor.current);
    DisableIfAvailable(AttitudeSensor.current);
    DisableIfAvailable(LinearAccelerationSensor.current);
    DisableIfAvailable(MagneticFieldSensor.current);
    DisableIfAvailable(LightSensor.current);
    DisableIfAvailable(PressureSensor.current);
    DisableIfAvailable(ProximitySensor.current);
    DisableIfAvailable(HumiditySensor.current);
    DisableIfAvailable(AmbientTemperatureSensor.current);
    DisableIfAvailable(StepCounter.current);
  }

  void Update() {
    if (sensorText == null || (sensorPanel != null && !sensorPanel.activeSelf)) {
      return;
    }

    StringBuilder sb = new StringBuilder();
    sb.AppendLine("<b>--- SENSORES ---</b>");

    AppendSensor(sb, "Accelerometer", Accelerometer.current,
      () => Accelerometer.current.acceleration.ReadValue().ToString("F2"));
    AppendSensor(sb, "Gyroscope", Gyro.current,
      () => Gyro.current.angularVelocity.ReadValue().ToString("F2"));
    AppendSensor(sb, "Gravity", GravitySensor.current,
      () => GravitySensor.current.gravity.ReadValue().ToString("F2"));
    AppendSensor(sb, "Attitude", AttitudeSensor.current,
      () => AttitudeSensor.current.attitude.ReadValue().eulerAngles.ToString("F1"));
    AppendSensor(sb, "LinearAccel", LinearAccelerationSensor.current,
      () => LinearAccelerationSensor.current.acceleration.ReadValue().ToString("F2"));
    AppendSensor(sb, "MagneticField", MagneticFieldSensor.current,
      () => MagneticFieldSensor.current.magneticField.ReadValue().ToString("F1") + " uT");
    AppendSensor(sb, "Light", LightSensor.current,
      () => LightSensor.current.lightLevel.ReadValue().ToString("F1") + " lux");
    AppendSensor(sb, "Pressure", PressureSensor.current,
      () => PressureSensor.current.atmosphericPressure.ReadValue().ToString("F1") + " hPa");
    AppendSensor(sb, "Proximity", ProximitySensor.current,
      () => ProximitySensor.current.distance.ReadValue().ToString("F1") + " cm");
    AppendSensor(sb, "Humidity", HumiditySensor.current,
      () => HumiditySensor.current.relativeHumidity.ReadValue().ToString("F1") + " %");
    AppendSensor(sb, "Temperature", AmbientTemperatureSensor.current,
      () => AmbientTemperatureSensor.current.ambientTemperature.ReadValue().ToString("F1") + " C");
    AppendSensor(sb, "StepCounter", StepCounter.current,
      () => StepCounter.current.stepCounter.ReadValue().ToString());

    sb.AppendLine();
    sb.AppendLine("<b>--- BRUJULA Y GPS ---</b>");
    sb.AppendLine($"Compass: {Input.compass.trueHeading:F1} deg");

    if (Input.location.status == LocationServiceStatus.Running) {
      LocationInfo loc = Input.location.lastData;
      sb.AppendLine($"Lat: {loc.latitude:F6}");
      sb.AppendLine($"Lon: {loc.longitude:F6}");
    } else {
      sb.AppendLine($"GPS: {Input.location.status}");
    }

    sensorText.text = sb.ToString();
  }

  public void TogglePanel() {
    if (sensorPanel != null) {
      sensorPanel.SetActive(!sensorPanel.activeSelf);
    }
  }

  void EnableIfAvailable(InputDevice device) {
    if (device != null && !device.enabled) {
      InputSystem.EnableDevice(device);
    }
  }

  void DisableIfAvailable(InputDevice device) {
    if (device != null && device.enabled) {
      InputSystem.DisableDevice(device);
    }
  }

  void AppendSensor(StringBuilder sb, string label, InputDevice device, System.Func<string> getValue) {
    if (device != null && device.enabled) {
      sb.AppendLine($"{label}: {getValue()}");
    } else {
      sb.AppendLine($"{label}: No disponible");
    }
  }
}
