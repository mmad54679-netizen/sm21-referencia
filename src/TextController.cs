using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;

public class TextController : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public TextController _003C_003E4__this;

		public float scale;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal bool _003CApplyTextPosition_003Eb__0(BillboardText x)
		{
			throw null;
		}
	}

	public Camera Camera;

	private Canvas mCanvas;

	private RectTransform mRect;

	private List<BillboardText> mText;

	public float PlaneDistance;

	private Vector3[] mPlaneCorners;

	private bool mInvalidated;

	private AnyChart mPrivateParent;

	private float mPrevScale;

	private bool OwnsCanvas;

	private GameObject mAddCanvasUnder;

	private float mInnerScale;

	internal List<BillboardText> Text
	{
		get
		{
			throw null;
		}
	}

	internal AnyChart mParent
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	private Canvas SafeCanvas
	{
		get
		{
			throw null;
		}
	}

	internal void SetInnerScale(float scale)
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	private void Canvas_willRenderCanvases()
	{
		throw null;
	}

	private void EnsureCanvas()
	{
		throw null;
	}

	private void OnDestory()
	{
		throw null;
	}

	public void DestroyAll()
	{
		throw null;
	}

	public void AddText(BillboardText billboard)
	{
		throw null;
	}

	private Camera EnsureCamera()
	{
		throw null;
	}

	private Camera AssignCamera(Camera camera)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private Vector3 ProjectPointOnPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 point)
	{
		throw null;
	}

	private void CalculatePlane(Camera cam, RectTransform transform, out Vector3 center, out Vector3 normal)
	{
		throw null;
	}

	public void ApplyTextPosition()
	{
		throw null;
	}

	private void LateUpdate()
	{
		throw null;
	}

	public TextController()
	{
		throw null;
	}
}
