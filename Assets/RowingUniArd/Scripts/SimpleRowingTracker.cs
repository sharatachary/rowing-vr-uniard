using UnityEngine;
using UnityEngine.UI;
using System.IO.Ports; // Re-added for when you're ready to plug the Arduino back in

public class SimpleRowingTracker : MonoBehaviour {
    public Transform controllerTransform;
    public Slider slider;

    [Header("Inertia Settings")]
    public float sensitivity = 150f;
    public float decayRate = 50f;
    public float maxSpeed = 200f;

    private float lastZPos;
    private float currentInertiaSpeed = 0f;
    private SerialPort stream; 

    void Start() {
        lastZPos = controllerTransform.position.z;
        if (slider != null) {
            slider.minValue = 0;
            slider.maxValue = maxSpeed;
        }

        // To re-enable Arduino, uncomment the lines below:
        // stream = new SerialPort("COM3", 9600);
        // stream.Open();
    }

    void Update() {
        // 1. CALCULATE INERTIA (Every Frame for smoothness)
        float currentZ = controllerTransform.position.z;
        float deltaZ = currentZ - lastZPos;

        if (deltaZ < 0) {
            currentInertiaSpeed += Mathf.Abs(deltaZ) * sensitivity;
        }

        if (currentInertiaSpeed > 0) {
            currentInertiaSpeed -= decayRate * Time.deltaTime;
        }

        currentInertiaSpeed = Mathf.Clamp(currentInertiaSpeed, 0, maxSpeed);
        lastZPos = currentZ;

        // 2. UI UPDATE (Every Frame for visual responsiveness)
        if (slider != null) {
            slider.value = currentInertiaSpeed;
        }
    }
}