public class cPlayerAnimation
{
	public PlayerAnimation animationID;

	public float time;

	public bool played;

	public v3d targetPos;

	public bool mirror;

	public bool hasClipData;

	public PlayerAnimationData.ClipData clipData;

	public v3d contactPos;

	public v3d startPos;

	public bool hasContactPos;

	public bool hasStartPos;

	public float speedMod;

	public int celebrationType;

	public float currentWeight;

	public cPlayerAnimation(PlayerAnimation animID, float timeToPlay)
	{
		throw null;
	}

	public cPlayerAnimation(PlayerAnimation animID, float timeToPlay, bool isMirrored, v3d target, float speed = 0f)
	{
		throw null;
	}

	public cPlayerAnimation(PlayerAnimation animID, float timeToPlay, int celebType)
	{
		throw null;
	}

	public void SetAnimation(PlayerAnimation animID)
	{
		throw null;
	}

	public void SetContactPoint(v3d contactPos)
	{
		throw null;
	}
}
