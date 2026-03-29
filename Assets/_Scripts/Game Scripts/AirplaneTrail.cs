using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class AirplaneTrail : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private Transform _plane;

    [Header("Curve Settings")]
    [SerializeField, Tooltip("Number of points in the curve")] private int _curveResolution = 20;
    [SerializeField, Tooltip("Screen distance for converting screen to world coordinates")] private float screenDistance = 10f;

    [Header("Bend Parameters")]
    [SerializeField, Tooltip("Bend at the bottom (normalized = 0)")] private float bottomBend = 2f;
    [SerializeField, Tooltip("Bend at the middle (normalized = 0.5)")] private float middleBend = -2f;
    [SerializeField, Tooltip("Bend at the top (normalized = 1)")] private float topBend = 6f;

    [Header("Start Point Rise Settings")]
    [SerializeField, Tooltip("Horizontal distance for max start point rise")] private float startPointRiseDistance = 10f;
    [SerializeField, Tooltip("Maximum vertical rise for the start point")] private float maxStartPointRise = 5f;

    [Header("Appearance")]
    [SerializeField, Tooltip("Начальный цвет градиента")] private Color startColor = Color.red;
    [SerializeField, Tooltip("Конечный цвет градиента")] private Color endColor = Color.blue;

    private Vector3 _startPoint;
    private Vector3 _bottomPoint;
    private List<Vector3> _curvePoints = new List<Vector3>();
    private Mesh _mesh;
    private MeshFilter _meshFilter;
    private MeshRenderer _meshRenderer;

    void Start() => Initialize();
    void OnEnable() => Initialize();

    void Initialize()
    {
        if (Camera.main != null)
        {
            _startPoint = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, screenDistance));
            _bottomPoint = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, screenDistance));
        }
        else
        {
            _startPoint = _bottomPoint = Vector3.zero;
        }
        _startPoint.z = _bottomPoint.z = 0f;

        if (_lineRenderer != null)
        {
            _lineRenderer.positionCount = _curveResolution;
            
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(startColor, 0f),
                    new GradientColorKey(endColor, 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(startColor.a, 0f),
                    new GradientAlphaKey(endColor.a, 1f)
                }
            );
            _lineRenderer.colorGradient = gradient;

            if (_lineRenderer.sharedMaterial == null)
                _lineRenderer.sharedMaterial = new Material(Shader.Find("Unlit/Color"));
        }
        else Debug.LogWarning("LineRenderer is not assigned!", this);

        _meshFilter = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();

        if (_mesh == null)
            _mesh = new Mesh();
        if (_meshFilter != null)
            _meshFilter.mesh = _mesh;
        else Debug.LogWarning("MeshFilter not found!", this);

        if (_meshRenderer != null)
        {
            if (_meshRenderer.sharedMaterial == null)
                _meshRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            _meshRenderer.sharedMaterial.color = Color.white; 
        }
        else Debug.LogWarning("MeshRenderer not found!", this);
    }

    void Update()
    {
        UpdateCurve();
        UpdateMesh();
    }
    
    Vector3 GetEffectiveStartPoint()
    {
        if (_plane == null) return _startPoint;
        float horizontalDist = _plane.position.x - _startPoint.x;
        float t = Mathf.Clamp01(horizontalDist / startPointRiseDistance);
        float rise = Mathf.Lerp(0f, maxStartPointRise, t);
        return _startPoint + Vector3.up * rise;
    }

    void UpdateCurve()
    {
        if (_plane == null)
        {
            Debug.LogWarning("Plane transform is not assigned!", this);
            return;
        }

        Vector3 effectiveStart = GetEffectiveStartPoint();
        Vector3 targetPos = _plane.position;
        if (targetPos.y < _bottomPoint.y)
            targetPos.y = _bottomPoint.y;

        Vector3 topPoint = _bottomPoint;
        if (Camera.main != null)
            topPoint = Camera.main.ScreenToWorldPoint(new Vector3(0, Screen.height, screenDistance));

        float normalized = Mathf.InverseLerp(_bottomPoint.y, topPoint.y, _plane.position.y);
        float a = 2f * (topBend + bottomBend - 2f * middleBend);
        float b = 4f * middleBend - topBend - 3f * bottomBend;
        float c = bottomBend;
        float bezierHeight = a * normalized * normalized + b * normalized + c;

        _curvePoints.Clear();
        _curvePoints.Add(effectiveStart);
        for (int i = 1; i < _curveResolution - 1; i++)
        {
            float tVal = i / (float)(_curveResolution - 1);
            _curvePoints.Add(BezierPoint(effectiveStart, targetPos, tVal, bezierHeight));
        }
        _curvePoints.Add(targetPos);

        if (_lineRenderer != null)
            _lineRenderer.SetPositions(_curvePoints.ToArray());
    }

    Vector3 BezierPoint(Vector3 start, Vector3 end, float t, float bezierHeight)
    {
        Vector3 control = new Vector3((start.x + end.x) / 2f, (start.y + end.y) / 2f + bezierHeight, 0f);
        return Mathf.Pow(1f - t, 2) * start + 2f * (1f - t) * t * control + Mathf.Pow(t, 2) * end;
    }

    void UpdateMesh()
    {
        if (_mesh == null) Initialize();

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> bottomPoints = new List<Vector3>();

        for (int i = 0; i < _curvePoints.Count; i++)
            bottomPoints.Add(new Vector3(_curvePoints[i].x, _bottomPoint.y, 0f));

        vertices.AddRange(bottomPoints);
        vertices.AddRange(_curvePoints);

        int count = _curveResolution;
        for (int i = 0; i < count - 1; i++)
        {
            int a = i, b = i + 1, c = i + count, d = i + count + 1;
            triangles.Add(a); triangles.Add(c); triangles.Add(b);
            triangles.Add(b); triangles.Add(c); triangles.Add(d);
        }

        Color[] colors = new Color[vertices.Count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            Color lerpedColor = Color.Lerp(startColor, endColor, t);
            colors[i] = lerpedColor;     
            colors[i + count] = lerpedColor;      
        }

        _mesh.Clear();
        _mesh.vertices = vertices.ToArray();
        _mesh.triangles = triangles.ToArray();
        _mesh.colors = colors;
        _mesh.RecalculateNormals();
    }
}
