using UnityEngine;

public class SeguimientoCamara : MonoBehaviour {
  public Transform target;
  public Vector3 offset = new Vector3(0f, 5f, -6f);

  void LateUpdate() {
    transform.position = target.position + offset;
  }
}
