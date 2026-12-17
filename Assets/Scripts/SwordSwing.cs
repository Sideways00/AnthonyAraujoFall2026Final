using UnityEngine;
using System.Collections;

public class SwordSwing : MonoBehaviour
{
    public GameObject swordPrefab;
    public Transform leftPoint;
    public Transform rightPoint;

    public float windUpAngle = -50f;   // sword starts raised (negative = tilted up/back)
    public float swingAngle = 70f;     // where the swing ends (positive = pointing down)
    public float swingTime = 0.2f;
    public float cooldown = 0.5f;

    private bool nextIsLeft = true;
    private float nextSwingTime = 0f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextSwingTime)
        {
            Transform point = nextIsLeft ? leftPoint : rightPoint;
            nextIsLeft = !nextIsLeft;
            nextSwingTime = Time.time + cooldown;
            StartCoroutine(Swing(point));
        }
    }

    IEnumerator Swing(Transform point)
    {
        GameObject sword = Instantiate(swordPrefab, point);
        sword.transform.localPosition = Vector3.zero;

        Quaternion start = Quaternion.Euler(windUpAngle, 0f, 0f);
        Quaternion end = Quaternion.Euler(swingAngle, 0f, 0f);
        sword.transform.localRotation = start;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / swingTime;
            sword.transform.localRotation = Quaternion.Slerp(start, end, t);
            yield return null;
        }

        yield return new WaitForSeconds(0.1f); // brief hold at the end
        Destroy(sword);
    }
}
