using System;

namespace ChartAndGraph;

[Serializable]
internal class ChartAdancedSettings
{
	private static ChartAdancedSettings mInstance;

	private static string[] FractionDigits;

	public int ValueFractionDigits;

	public int AxisFractionDigits;

	public static ChartAdancedSettings Instance
	{
		get
		{
			throw null;
		}
	}

	private string InnerFormat(string format, double val)
	{
		throw null;
	}

	private string getFormat(int value)
	{
		throw null;
	}

	public string FormatFractionDigits(int digits, double val)
	{
		throw null;
	}

	public ChartAdancedSettings()
	{
		throw null;
	}

	static ChartAdancedSettings()
	{
		throw null;
	}
}
