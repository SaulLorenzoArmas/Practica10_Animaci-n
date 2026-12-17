using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class ControlSensores : MonoBehaviour {
  public float moveSpeed = 5f;
  public float rotationSpeed = 5f;
  public float compassOffset = 90f;
  public float deadZone = 0.1f;
  public float jumpThreshold = 1.2f;
  public float jumpForce = 6f;
  public float gravity = 18f;

  public float minLat = 28.4800f;
  public float maxLat = 28.4850f;
  public float minLon = -16.3250f;
  public float maxLon = -16.3200f;
  public float secondsToDie = 5f;
  public bool simulateOutOfRange = false;

  private Animator animator;
  private float outTimer;
  private bool isDead;
  private float lastAccelY;
  private float nextJumpTime;
  private float simHeading;
  private float verticalVelocity;

  void Start() {
    Screen.orientation = ScreenOrientation.LandscapeLeft;
    animator = GetComponent<Animator>();
    nextJumpTime = Time.time + 1f;

    #if UNITY_ANDROID
    if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation)) {
      Permission.RequestUserPermission(Permission.FineLocation);
    }
    #endif

    if (Accelerometer.current != null) {
      InputSystem.EnableDevice(Accelerometer.current);
      lastAccelY = Accelerometer.current.acceleration.ReadValue().y;
    }

    Input.location.Start();
    Input.compass.enabled = true;
  }

  void Update() {
    ApplyJumpPhysics();

    if (IsOutOfRange()) {
      animator.SetFloat("MoveX", 0f);
      animator.SetFloat("MoveZ", 0f);
      outTimer += Time.deltaTime;
      if (outTimer >= secondsToDie && !isDead) {
        isDead = true;
        animator.SetBool("IsDead", true);
      }
      return;
    }

    outTimer = 0f;
    if (isDead) {
      isDead = false;
      animator.SetBool("IsDead", false);
    }

    RotateNorth();
    Move();
    CheckActions();
  }

  void ApplyJumpPhysics() {
    if (transform.position.y > 0f || verticalVelocity > 0f) {
      verticalVelocity -= gravity * Time.deltaTime;
      Vector3 pos = transform.position;
      pos.y += verticalVelocity * Time.deltaTime;
      if (pos.y <= 0f) {
        pos.y = 0f;
        verticalVelocity = 0f;
      }
      transform.position = pos;
    }
  }

  bool IsOutOfRange() {
    if (simulateOutOfRange) return true;
    if (Input.location.status != LocationServiceStatus.Running) return false;

    LocationInfo loc = Input.location.lastData;
    return loc.latitude < minLat || loc.latitude > maxLat ||
           loc.longitude < minLon || loc.longitude > maxLon;
  }

  void RotateNorth() {
    float heading = Input.compass.trueHeading;

    #if UNITY_EDITOR
    if (Keyboard.current != null) {
      if (Keyboard.current.qKey.isPressed) simHeading -= 90f * Time.deltaTime;
      if (Keyboard.current.eKey.isPressed) simHeading += 90f * Time.deltaTime;
      heading = simHeading;
    }
    #endif

    Quaternion target = Quaternion.Euler(0f, -(heading + compassOffset), 0f);
    transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
  }

  void Move() {
    float x = 0f;
    float z = 0f;

    if (Accelerometer.current != null && Accelerometer.current.enabled) {
      Vector3 accel = Accelerometer.current.acceleration.ReadValue();
      x = accel.x;
      z = -accel.z;
    }
    #if UNITY_EDITOR
    else if (Keyboard.current != null) {
      if (Keyboard.current.aKey.isPressed) x = -1f;
      if (Keyboard.current.dKey.isPressed) x = 1f;
      if (Keyboard.current.wKey.isPressed) z = 1f;
      if (Keyboard.current.sKey.isPressed) z = -1f;
    }
    #endif

    if (Mathf.Abs(x) < deadZone) x = 0f;
    if (Mathf.Abs(z) < deadZone) z = 0f;

    transform.Translate(new Vector3(x, 0f, z) * moveSpeed * Time.deltaTime, Space.World);
    animator.SetFloat("MoveX", Mathf.Clamp(x * 2f, -1f, 1f));
    animator.SetFloat("MoveZ", Mathf.Clamp(z * 2f, -1f, 1f));
  }

  void CheckActions() {
    bool attack = false;
    bool jump = false;

    if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) {
      int id = Touchscreen.current.primaryTouch.touchId.ReadValue();
      if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject(id)) {
        attack = true;
      }
    }

    if (Accelerometer.current != null && Accelerometer.current.enabled) {
      float y = Accelerometer.current.acceleration.ReadValue().y;
      if (Mathf.Abs(y - lastAccelY) > jumpThreshold && Time.time >= nextJumpTime) {
        jump = true;
        nextJumpTime = Time.time + 0.6f;
      }
      lastAccelY = y;
    }

    #if UNITY_EDITOR
    if (Keyboard.current != null) {
      if (Keyboard.current.fKey.wasPressedThisFrame) attack = true;
      if (Keyboard.current.spaceKey.wasPressedThisFrame) jump = true;
    }
    #endif

    if (attack) animator.SetTrigger("Attack");

    if (jump && transform.position.y <= 0.01f) {
      animator.SetTrigger("Jump");
      verticalVelocity = jumpForce;
    }
  }
}