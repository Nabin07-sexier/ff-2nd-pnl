using UnityEngine;

public class AimAssistPanel : MonoBehaviour
{
    bool showPanel, aimOn, aimHead = true, checkWalls = true;
    float fov = 30f, speed = 10f, range = 100f;

    // 0 = enemy centre, 1 = top of the collider
    [Range(0f, 1f)] public float headHeight = 0.8f;
    // Layers that can block sight. Leave the player's own layer unticked.
    public LayerMask sightMask = ~0;

    void Awake()
    {
        // Works only in the Editor and Development Builds
        if (!Debug.isDebugBuild) enabled = false;
    }

    void LateUpdate()
    {
        if (!aimOn) return;

        Vector3 best = Vector3.zero;
        float bestAngle = fov;
        bool found = false;

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Collider col = FindBodyCollider(enemy);
            if (col == null) continue;

            Vector3 point = col.bounds.center;
            if (aimHead) point += Vector3.up * (col.bounds.extents.y * headHeight);

            Vector3 dir = point - transform.position;
            float angle = Vector3.Angle(transform.forward, dir);
            if (dir.magnitude > range || angle > bestAngle) continue;

            // Skip enemies behind walls; trigger zones don't count as walls
            if (checkWalls
                && Physics.Linecast(transform.position, point, out RaycastHit hit,
                                    sightMask, QueryTriggerInteraction.Ignore)
                && !hit.collider.transform.IsChildOf(enemy.transform)) continue;

            best = point;
            bestAngle = angle;
            found = true;
        }

        if (found)
        {
            Quaternion look = Quaternion.LookRotation(best - transform.position);
            float t = 1f - Mathf.Exp(-speed * Time.deltaTime); // same feel at any frame rate
            transform.rotation = Quaternion.Slerp(transform.rotation, look, t);
        }
    }

    // First solid collider, so detection spheres and other triggers are ignored
    static Collider FindBodyCollider(GameObject enemy)
    {
        foreach (Collider c in enemy.GetComponentsInChildren<Collider>())
            if (c.enabled && !c.isTrigger) return c;
        return null;
    }

    void OnGUI()
    {
        float s = Screen.height / 600f; // scale for phones
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));

        if (GUI.Button(new Rect(10, 10, 70, 40), "AIM")) showPanel = !showPanel;
        if (!showPanel) return;

        GUILayout.BeginArea(new Rect(10, 60, 220, 260), "TEST PANEL", GUI.skin.window);
        aimOn = GUILayout.Toggle(aimOn, "Aimbot");
        aimHead = GUILayout.Toggle(aimHead, "Aim at head");
        checkWalls = GUILayout.Toggle(checkWalls, "Check walls");
        GUILayout.Label("FOV (from centre): " + fov.ToString("0"));
        fov = GUILayout.HorizontalSlider(fov, 5, 180);
        GUILayout.Label("Speed: " + speed.ToString("0"));
        speed = GUILayout.HorizontalSlider(speed, 1, 30);
        GUILayout.Label("Range: " + range.ToString("0"));
        range = GUILayout.HorizontalSlider(range, 10, 500);
        GUILayout.EndArea();
    }
}
