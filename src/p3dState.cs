using System.Collections.Generic;

public class p3dState
{
	public v3d vInitPosition;

	public v3d vInitVelocity;

	public v3d vForce;

	public int maxBounces;

	public float[] bounceRatios;

	public float friction;

	public float airFriction;

	public float mass;

	public List<cCurveSection> curveSections;

	public int numSections;

	public cPlayer player;

	public p3dState()
	{
		throw null;
	}
}
