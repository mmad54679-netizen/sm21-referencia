using System.Collections.Generic;

public class cBall
{
	public cMatch match;

	private List<p3d> sections;

	public p3d currentP3d;

	public float kickTime;

	public v3d[] posList;

	public int posListLength;

	public cPlayer player;

	public v3d angVel;

	public v3d currentPos;

	public v3d startPosition;

	public v3d stateEndPosition;

	public cBall(cMatch match)
	{
		throw null;
	}

	public void initState()
	{
		throw null;
	}

	public float getStartTime()
	{
		throw null;
	}

	private p3d findSection(float t)
	{
		throw null;
	}

	public v3d getPositionAbs(float time)
	{
		throw null;
	}

	public v3d getPosition(float time = 0f, v3d dest = null)
	{
		throw null;
	}

	public v3d getVelocity(float time = 0f)
	{
		throw null;
	}

	public cPlayer getPlayerAbs(float time)
	{
		throw null;
	}

	public cPlayer getPlayer(float time = 0f)
	{
		throw null;
	}

	public void setPlayer(cPlayer player)
	{
		throw null;
	}

	public void kickP3d(v3d pos, v3d vel, bool checkGoal = false, bool checkSides = false)
	{
		throw null;
	}

	public void kick(p3d projectile, bool checkGoal = false, bool checkSides = false)
	{
		throw null;
	}

	public void move(v3d pos)
	{
		throw null;
	}

	public void stop()
	{
		throw null;
	}

	public bool chopStart(float time)
	{
		throw null;
	}

	public void chopEnd(float time)
	{
		throw null;
	}

	public float maxHeight(float time)
	{
		throw null;
	}
}
