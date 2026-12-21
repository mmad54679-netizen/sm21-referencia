// namespace: (global)
// kind: enum
// source: dump.cs lines 421011-421024

private enum DeflaterManaged.DeflaterState // TypeDefIndex: 7784
{
	// Fields
	public int value__; // 0x0
	public const DeflaterManaged.DeflaterState NotStarted = 0;
	public const DeflaterManaged.DeflaterState SlowDownForIncompressible1 = 1;
	public const DeflaterManaged.DeflaterState SlowDownForIncompressible2 = 2;
	public const DeflaterManaged.DeflaterState StartingSmallData = 3;
	public const DeflaterManaged.DeflaterState CompressThenCheck = 4;
	public const DeflaterManaged.DeflaterState CheckingForIncompressible = 5;
	public const DeflaterManaged.DeflaterState HandlingSmallData = 6;
}

// Namespace: Unity.IO.Compression
