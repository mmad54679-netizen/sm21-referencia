using UnityEngine;

public class AnimRecorder : MonoBehaviour
{
	private Animator playerAnimator;

	public PlayerAnimationData.ClipData clipData;

	public PlayerAnimationData.CurveShape curveShape;

	private PlayerAnimationData playerAnimData;

	public bool inProgress;

	private float numPoints;

	private float pointsAdded;

	private Vector3 rootMotion;

	private Vector3 eulerRootRotation;

	private float footWeight;

	private float highestNrmTime;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public virtual void OnAnimatorMove()
	{
		throw null;
	}

	private float AddNewKeyframe(AnimationCurve curve, float time, float value)
	{
		throw null;
	}

	public AnimRecorder()
	{
		throw null;
	}
}
