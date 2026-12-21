public class cPerson
{
	public enum RotationMethod
	{
		VELOCITY,
		BALL,
		POINT,
		PLAYER,
		REFEREE,
		TARGET,
		GOAL
	}

	public class RotationData
	{
		public RotationMethod method;

		public cPerson facingPlayer;

		public v3d point;

		public bool yourGoal;

		public RotationData()
		{
			throw null;
		}

		public RotationData(RotationData copy)
		{
			throw null;
		}
	}

	private cMatchList indyList;

	public runStates runState;

	public personTypes personType;

	public static int collisionCount;

	public cPersonCollisionInfo collisionInfo;

	public int debugRotFlags;

	public cNewRun newRun;

	public cNewRot newRot;

	public cRun run;

	public cRot rot;

	public cMatch match;

	public v3d startPosition;

	public v3d startVelocity;

	public v3d livePosition;

	private bool moved;

	public cRun oldRun;

	public bool runFromFormation;

	public float maxiAccel;

	public float maxiSpeed;

	public float tempInterceptDist;

	public float effort;

	public float walkSpeed;

	public float jogSpeed;

	public float sprintSpeed;

	public float walkRange;

	public float jogRange;

	public RotationData currRotationData;

	public RotationData prevRotationData;

	public bool debugPositionHack;

	public v3d debugPositionHackPos;

	public v3d debugPrevPositionHackPos;

	private v3d interceptDiff;

	public cPerson()
	{
		throw null;
	}

	public virtual void update(float time, cPersonEvent ev)
	{
		throw null;
	}

	public cPersonState saveState()
	{
		throw null;
	}

	public void loadState(cPersonState state)
	{
		throw null;
	}

	public virtual v3d getVelocity(float interval = 0f)
	{
		throw null;
	}

	public virtual v3d getPosition(float interval = 0f)
	{
		throw null;
	}

	public virtual float getRotation(float interval = 0f)
	{
		throw null;
	}

	public void setRun(cRun run)
	{
		throw null;
	}

	public void removeRun()
	{
		throw null;
	}

	public bool hasRun()
	{
		throw null;
	}

	public float appendRun(v3d v, int transition = 0, float exactSpeed = 9f, float time = 0f, float stopAtEnd = 0f, float accelMul = 1f)
	{
		throw null;
	}

	public cRun avoidGoal(cGoal goal, v3d start, v3d end, float speed)
	{
		throw null;
	}

	public float move(v3d v, int transition = 0, float exactSpeed = 9f, float time = 0f, float stopAtEnd = 0f, float accelMul = 1f)
	{
		throw null;
	}

	public bool interceptPoint(v3d ballPos, float t, float tolerance, float interval = 0f, v3d pos = null, v3d vel = null)
	{
		throw null;
	}

	public bool interceptPointNew(v3d ballPos, float t, float tolerance, float interval = 0f, v3d pos = null, v3d vel = null)
	{
		throw null;
	}

	public float moveTo(v3d pos, float topSpeed = 9f)
	{
		throw null;
	}

	public float moveToX(v3d pos, float endSpeed = 0f, float topSpeed = 9f)
	{
		throw null;
	}

	public float moveToTime(v3d pos, float time)
	{
		throw null;
	}

	public float runToPos(v3d endPos, float speed = 0f, float dist = 0f)
	{
		throw null;
	}

	public void updateEffort(float speed)
	{
		throw null;
	}

	public float headFor(v3d pos, float interval, float speed = 0f)
	{
		throw null;
	}

	public float standAt()
	{
		throw null;
	}

	public float moveAndRotate(v3d v, int transition = 0, float exactSpeed = 9f, float time = 0f, float stopAtEnd = 0f, float accelMul = 1f)
	{
		throw null;
	}

	public float getRunEndTime()
	{
		throw null;
	}

	public float standStill()
	{
		throw null;
	}

	public float leavePitch(string type, int dirIndex = 0)
	{
		throw null;
	}

	public virtual bool isPOB()
	{
		throw null;
	}

	public virtual bool isNextPOB()
	{
		throw null;
	}

	public float getRotationToFaceBall(float time, bool updateRotType = true)
	{
		throw null;
	}

	public float getRotationFromVel(float time)
	{
		throw null;
	}

	public float getRotationToFacePlayer(cPerson player, float time)
	{
		throw null;
	}

	public void syncToLiveTime(float liveTime)
	{
		throw null;
	}

	public v3d getBallPos(float time)
	{
		throw null;
	}

	public v3d getBallVel(float time)
	{
		throw null;
	}

	public virtual void alert(alerts type, float liveTime)
	{
		throw null;
	}

	public static void sendAlert(alerts type, float liveTime)
	{
		throw null;
	}

	public static void syncPersonsToTime(float liveTime)
	{
		throw null;
	}

	public void playerMoved(bool val)
	{
		throw null;
	}

	public bool isIndependent(float time = 0f)
	{
		throw null;
	}

	public indyTypes getIndyType(float time = 0f)
	{
		throw null;
	}

	public void setIndependent(indyTypes type, float start = 0f, float end = 0f)
	{
		throw null;
	}

	public void purifyIndependent(float time)
	{
		throw null;
	}

	public void syncToState()
	{
		throw null;
	}

	public void debugTag()
	{
		throw null;
	}

	public virtual int getPlayerNum()
	{
		throw null;
	}

	public virtual cTeam getTeam()
	{
		throw null;
	}

	static cPerson()
	{
		throw null;
	}
}
