using UnityEngine;

public class Billboard : MonoBehaviour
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

	public Camera renderCamera;

	private bool getNewCam;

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

	private void Update()
	{
		throw null;
	}

	public void LookAtCamera()
	{
		throw null;
	}

	public Billboard()
	{
		throw null;
	}
}
