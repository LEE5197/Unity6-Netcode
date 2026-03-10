using UnityEngine;

public class PlayerDetectObject : MonoBehaviour
{
	[Header("Raycast setting")]
	public float rayDist = 1.4f;
	public float rayHeight = 0.5f;
	public Vector3 boxSize = new Vector3(2f, 2f, 2f);

    [SerializeField] private LayerMask detectLayer;

    public enum detectedObject
    {
        none, package, vehicle, trunk
    }
    public detectedObject detectOB;
    public GameObject highlightTargetUI;
    public GameObject currentTarget { get; private set; }

    private void Awake()
	{
        highlightTargetUI = GameObject.Find("HighlightTarget");
	}


    public void UpdateTarget()
	{
        Vector3 origin = transform.position + transform.forward * rayDist + transform.up * rayHeight;
        Vector3 halfExtents = boxSize / 2f;

        Collider[] target = Physics.OverlapBox(origin, halfExtents, transform.rotation, detectLayer);
        float minDist = float.MaxValue;
        currentTarget = null;

        foreach(var col in target)
		{
            float dist = Vector3.Distance(gameObject.transform.position, col.transform.position);
			if (dist < minDist)
			{
                minDist = dist;
                currentTarget = col.gameObject;
			}
		}

		if (currentTarget == null)
		{
            detectOB = detectedObject.none;
            return;
		}
        if (currentTarget.layer == LayerMask.NameToLayer("Package"))
        {
            detectOB = detectedObject.package;
            return;
        }
        if (currentTarget.layer == LayerMask.NameToLayer("Vehicle"))
        {
            detectOB = detectedObject.vehicle;
            return;
        }
        if (currentTarget.layer == LayerMask.NameToLayer("Trunk"))
        {
            detectOB = detectedObject.trunk;
            return;
        }
    }

    public void HighlightTarget(Transform cam)
	{
        if (highlightTargetUI == null) return;
        if (currentTarget == null)
        {
            highlightTargetUI.SetActive(false);
            return;
        }

        highlightTargetUI.SetActive(true);

        highlightTargetUI.transform.position = currentTarget.transform.position;
        highlightTargetUI.transform.LookAt(cam.forward + highlightTargetUI.transform.position);
	}

    private void OnDrawGizmos()
	{
		Vector3 origin = transform.position + transform.forward * rayDist + transform.up * rayHeight;
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(origin, boxSize);
	}
}
