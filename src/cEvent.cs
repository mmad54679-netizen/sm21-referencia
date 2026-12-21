public class cEvent
{
	public enum Type
	{
		NONE,
		MATCH,
		PERSON,
		BALL
	}

	public float time;

	public float creationTime;

	public Type type;

	public static cMatch match;

	public cEvent(float time, Type type)
	{
		throw null;
	}

	public virtual void update()
	{
		throw null;
	}

	static cEvent()
	{
		throw null;
	}
}
