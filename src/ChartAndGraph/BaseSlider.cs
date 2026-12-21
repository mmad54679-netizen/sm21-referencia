namespace ChartAndGraph;

public abstract class BaseSlider
{
	private double _003CDuration_003Ek__BackingField;

	private double _003CStartTime_003Ek__BackingField;

	public double Duration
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

	public double StartTime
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

	public abstract DoubleVector2 Max { get; }

	public abstract DoubleVector2 Min { get; }

	public abstract string Category { get; }

	public abstract int MinIndex { get; }

	public abstract bool Update();

	protected BaseSlider()
	{
		throw null;
	}
}
