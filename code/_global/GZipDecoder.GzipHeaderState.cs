// namespace: (global)
// kind: enum
// source: dump.cs lines 421271-421295

internal enum GZipDecoder.GzipHeaderState // TypeDefIndex: 7791
{
	// Fields
	public int value__; // 0x0
	public const GZipDecoder.GzipHeaderState ReadingID1 = 0;
	public const GZipDecoder.GzipHeaderState ReadingID2 = 1;
	public const GZipDecoder.GzipHeaderState ReadingCM = 2;
	public const GZipDecoder.GzipHeaderState ReadingFLG = 3;
	public const GZipDecoder.GzipHeaderState ReadingMMTime = 4;
	public const GZipDecoder.GzipHeaderState ReadingXFL = 5;
	public const GZipDecoder.GzipHeaderState ReadingOS = 6;
	public const GZipDecoder.GzipHeaderState ReadingXLen1 = 7;
	public const GZipDecoder.GzipHeaderState ReadingXLen2 = 8;
	public const GZipDecoder.GzipHeaderState ReadingXLenData = 9;
	public const GZipDecoder.GzipHeaderState ReadingFileName = 10;
	public const GZipDecoder.GzipHeaderState ReadingComment = 11;
	public const GZipDecoder.GzipHeaderState ReadingCRC16Part1 = 12;
	public const GZipDecoder.GzipHeaderState ReadingCRC16Part2 = 13;
	public const GZipDecoder.GzipHeaderState Done = 14;
	public const GZipDecoder.GzipHeaderState ReadingCRC = 15;
	public const GZipDecoder.GzipHeaderState ReadingFileSize = 16;
}

// Namespace: 
[FlagsAttribute] // RVA: 0xE2BAA4 Offset: 0xE2BAA4 VA: 0xE2BAA4
