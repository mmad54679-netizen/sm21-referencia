using UnityEngine;

public class CamFacingBillboard : MonoBehaviour
{
	public enum Axis
	{
		up,
		down,
		left,
		right,
		forward,
		back
	}

	private Camera renderCam;

	private bool getNewCam;

	public bool isVisible;

	public bool lockX;

	public bool lockY;

	public bool lockZ;

	public bool reverseFace;

	public Axis axis;

	private Vector3 localEuler;

	private Vector3 targetPos;

	private Vector3 targetOrientation;

	public Vector3 GetAxis(Axis refAxis)
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void LookAtCamera()
	{
		throw null;
	}

	public void SetVisible(bool visible)
	{
		throw null;
	}

	public CamFacingBillboard()
	{
		throw null;
	}
}
