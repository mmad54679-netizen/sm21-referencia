using UnityEngine;

namespace ChartAndGraph;

internal class TextDirection : MonoBehaviour
{
	public Material PointMaterial;

	public Material LineMaterial;

	public float Length;

	public float Gap;

	public float Thickness;

	public float PointSize;

	public CanvasLines Lines;

	public CanvasLines Point;

	public MonoBehaviour Text;

	private Transform relativeTo;

	private Transform relativeFrom;

	private TextController controller;

	public void Start()
	{
		throw null;
	}

	public void SetTextController(TextController control)
	{
		throw null;
	}

	public void SetRelativeTo(Transform from, Transform to)
	{
		throw null;
	}

	public void LateUpdate()
	{
		throw null;
	}

	public void SetDirection(float angle)
	{
		throw null;
	}

	private void SetDirection(Vector3 dir)
	{
		throw null;
	}

	public TextDirection()
	{
		throw null;
	}
}
