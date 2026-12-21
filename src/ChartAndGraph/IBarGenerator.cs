namespace ChartAndGraph;

internal interface IBarGenerator
{
	void Generate(float normalizedSize, float scale);

	void Clear();
}
