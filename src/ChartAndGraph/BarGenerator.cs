using UnityEngine;

namespace ChartAndGraph;

public abstract class BarGenerator : MonoBehaviour, IBarGenerator
{
	public abstract void Generate(float normalizedSize, float scale);

	public abstract void Clear();

	protected BarGenerator()
	{
		throw null;
	}
}
