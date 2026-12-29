using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [Header("Laser Settings")]
    public float defLineDistance = 20;
    public LayerMask layerMask;
    public LayerMask goalMask;
    public Vector2 direction;

    [Header("Safety (Kade)")]
    public int maxInteractions = 25;

    [Header("Animation (Tyler)")]
    public Texture2D[] frames;
    public float minInterval = 0.08f;
    public float maxInterval = 0.25f;

    private LineRenderer lineRenderer;
    private readonly List<Vector3> points = new List<Vector3>();

    // Extra line pieces used after the laser goes through a portal (Kade)
    private readonly List<LineRenderer> segmentRenderers = new List<LineRenderer>();

    private Material mat;
    private float timer;
    private float currentInterval;
    private int index;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.25f;
        lineRenderer.endWidth = 0.25f;
        segmentRenderers.Add(lineRenderer);

        mat = lineRenderer.material;
        currentInterval = Random.Range(minInterval, maxInterval);
        if (frames != null && frames.Length > 0)
        {
            mat.mainTexture = frames[0];
        }
    }

    void Update()
    {
        ShootLaser();
        AnimateTexture();
    }

    // Cycles the laser texture through Tyler's frames at random intervals
    void AnimateTexture()
    {
        if (frames == null || frames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= currentInterval)
        {
            timer -= currentInterval;
            index = (index + 1) % frames.Length;
            mat.mainTexture = frames[index];
            currentInterval = Random.Range(minInterval, maxInterval);
        }
    }

    void ShootLaser()
    {
        // Rays that start inside a collider ignore it (so the laser can leave a portal tile)
        bool startInColliders = Physics2D.queriesStartInColliders;
        Physics2D.queriesStartInColliders = false;

        int usedRendererCount = 0;

        points.Clear();
        Vector2 origin = transform.position;
        Vector2 dir = direction;

        points.Add(origin);

        for (int interaction = 0; interaction < maxInteractions; interaction++)
        {
            RaycastHit2D hit = Physics2D.Raycast(origin, dir, defLineDistance, layerMask);
            if (hit.collider == null)
            {
                CheckGoals(origin, dir, defLineDistance);
                points.Add(origin + dir * defLineDistance);
                break;
            }
            
            CheckGoals(origin, dir, hit.distance);
            points.Add(hit.point);

            HalfMirror oneWay = hit.collider.GetComponent<HalfMirror>(); 

            if (oneWay != null)
            {
                if (Vector2.Dot(hit.normal, oneWay.WorldNormal) > 0.99f)
                {
                    dir = Vector2.Reflect(dir, hit.normal);
                    origin = hit.point + hit.normal * 0.01f;
                }
                else
                {
                    break;
                }
            }
            else if (hit.collider.CompareTag("Mirror"))
            {
                // Mirror's face normal (the collider runs along local (1,-1), so the normal is local (1,1))
                Transform m = hit.collider.transform;
                Vector2 n = ((Vector2)(m.right + m.up)).normalized;

                // Move the hit point from the front face onto the mirror's centerline
                Vector2 p = hit.point;
                float denom = Vector2.Dot(dir, n);
                if (Mathf.Abs(denom) > 1e-4f)
                {
                    float t = Vector2.Dot((Vector2)m.position - origin, n) / denom;
                    if (t > 0f) p = origin + dir * t;
                }
                float faceDist = Vector2.Distance(p, hit.point);
                points[points.Count - 1] = p;   // replaces the front-face point added above

                dir = Vector2.Reflect(dir, n);
                origin = p + dir * (faceDist + 0.01f);
            }
            else if (hit.collider.CompareTag("Portal"))
            {
                // Kade's portal: end this line at the entrance, start a new one at the paired exit
                PortalEndpoint entrance = hit.collider.GetComponentInParent<PortalEndpoint>();

                if (entrance == null || entrance.pairedPortal == null)
                {
                    break;
                }

                DrawSegment(usedRendererCount++, points);

                PortalEndpoint exitPortal = entrance.pairedPortal;
                dir = exitPortal.GetExitDirection().normalized;
                origin = exitPortal.GetExitPosition() + dir * 0.05f;

                points.Clear();
                points.Add(origin);
            }
            else
            {
                // Obstacles and anything else stop the laser
                break;
            }
        }

        DrawSegment(usedRendererCount++, points);
        HideUnusedRenderers(usedRendererCount);

        Physics2D.queriesStartInColliders = startInColliders;
    }

    // Kade's helpers for drawing the laser in more than one piece
    void DrawSegment(int segmentIndex, List<Vector3> segmentPoints)
    {
        LineRenderer renderer = GetSegmentRenderer(segmentIndex);
        renderer.positionCount = segmentPoints.Count;
        renderer.SetPositions(segmentPoints.ToArray());
    }

    LineRenderer GetSegmentRenderer(int segmentIndex)
    {
        if (segmentIndex < segmentRenderers.Count)
        {
            return segmentRenderers[segmentIndex];
        }

        GameObject segmentObject = new GameObject("Portal Laser Segment");
        segmentObject.transform.SetParent(transform);

        LineRenderer renderer = segmentObject.AddComponent<LineRenderer>();
        renderer.useWorldSpace = true;
        renderer.sharedMaterial = mat;   // same material, so Tyler's flicker shows on every piece
        renderer.startColor = lineRenderer.startColor;
        renderer.endColor = lineRenderer.endColor;
        renderer.startWidth = lineRenderer.startWidth;
        renderer.endWidth = lineRenderer.endWidth;
        renderer.textureMode = lineRenderer.textureMode;
        renderer.textureScale = lineRenderer.textureScale;
        renderer.alignment = lineRenderer.alignment;
        renderer.sortingLayerID = lineRenderer.sortingLayerID;
        renderer.sortingOrder = lineRenderer.sortingOrder;
        renderer.numCapVertices = lineRenderer.numCapVertices;
        renderer.numCornerVertices = lineRenderer.numCornerVertices;

        segmentRenderers.Add(renderer);
        return renderer;
    }

    void HideUnusedRenderers(int usedRendererCount)
    {
        for (int i = usedRendererCount; i < segmentRenderers.Count; i++)
        {
            segmentRenderers[i].positionCount = 0;
        }
    }


    // Turns on all goals that are hit by the laser
    void CheckGoals(Vector2 from, Vector2 dir, float distance)
    {    
        RaycastHit2D[] hits = Physics2D.RaycastAll(from, dir, distance, goalMask);

        foreach (RaycastHit2D h in hits)
        {
            Goal goal = h.collider.GetComponent<Goal>();
            if (goal != null) goal.Hit();
        }
    }
}
