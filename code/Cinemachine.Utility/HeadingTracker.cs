// namespace: Cinemachine.Utility
// kind: class
// source: dump.cs lines 361313-361356

public class HeadingTracker // TypeDefIndex: 6293
{
	// Fields
	private HeadingTracker.Item[] mHistory; // 0x10
	private int mTop; // 0x18
	private int mBottom; // 0x1C
	private int mCount; // 0x20
	private Vector3 mHeadingSum; // 0x24
	private float mWeightSum; // 0x30
	private float mWeightTime; // 0x34
	private Vector3 mLastGoodHeading; // 0x38
	private static float mDecayExponent; // 0x0

	// Properties
	public int FilterSize { get; }

	// Methods

	// RVA: 0x27F4E94 Offset: 0x27F4E94 VA: 0x27F4E94
	public void .ctor(int filterSize) { }

	// RVA: 0x27F5008 Offset: 0x27F5008 VA: 0x27F5008
	public int get_FilterSize() { }

	// RVA: 0x27F4F8C Offset: 0x27F4F8C VA: 0x27F4F8C
	private void ClearHistory() { }

	// RVA: 0x27F5024 Offset: 0x27F5024 VA: 0x27F5024
	private static float Decay(float time) { }

	// RVA: 0x27F50A4 Offset: 0x27F50A4 VA: 0x27F50A4
	public void Add(Vector3 velocity) { }

	// RVA: 0x27F5268 Offset: 0x27F5268 VA: 0x27F5268
	private void PopBottom() { }

	// RVA: 0x27F53F8 Offset: 0x27F53F8 VA: 0x27F53F8
	public void DecayHistory() { }

	// RVA: 0x27F54E0 Offset: 0x27F54E0 VA: 0x27F54E0
	public Vector3 GetReliableHeading() { }
}

// Namespace: 
