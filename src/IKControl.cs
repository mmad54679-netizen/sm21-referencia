using RootMotion.FinalIK;
using UnityEngine;

public class IKControl : MonoBehaviour
{
	public enum LimbIKComponent
	{
		RIGHT_ARM,
		LEFT_ARM,
		RIGHT_LEG,
		LEFT_LEG
	}

	public enum SavingHand
	{
		LEFT,
		RIGHT,
		BOTH
	}

	public enum IKLookTarget
	{
		BALL,
		REFEREE,
		MARKER,
		CELEBRATOR,
		CROWD
	}

	public bool onBall;

	public bool isGoalkeeper;

	public bool isLinesman;

	public bool isReferee;

	private bool setupComplete;

	private cPlayer currentPlayer;

	private LookAtIK lookIK;

	public bool useLeftHand;

	public LimbIK[] limbIKs;

	public SavingHand handToUse;

	private SeController seController;

	private bool isFlagHandLocked;

	private Transform flagHandLockTarget;

	public bool isFlagging;

	private bool isLookingAtBall;

	private IKLookTarget currentIKLookTarget;

	public LookAtIK LookIK
	{
		get
		{
			throw null;
		}
	}

	public IKLookTarget lookTarget
	{
		get
		{
			throw null;
		}
	}

	public void SetPlayerReference(cPlayer player)
	{
		throw null;
	}

	public void SetupIKController(SeController.PlayerVisuals visual)
	{
		throw null;
	}

	public void SetLookTarget(IKLookTarget targetType, Transform newLookTarget)
	{
		throw null;
	}

	private void LateUpdate()
	{
		throw null;
	}

	public void Delay()
	{
		throw null;
	}

	public IKControl()
	{
		throw null;
	}
}
