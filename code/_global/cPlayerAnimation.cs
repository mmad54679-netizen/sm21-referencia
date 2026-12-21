// namespace: (global)
// kind: class
// source: dump.cs lines 454984-455020

public class cPlayerAnimation // TypeDefIndex: 8765
{
	// Fields
	public PlayerAnimation animationID; // 0x10
	public float time; // 0x14
	public bool played; // 0x18
	public v3d targetPos; // 0x20
	public bool mirror; // 0x28
	public bool hasClipData; // 0x29
	public PlayerAnimationData.ClipData clipData; // 0x30
	public v3d contactPos; // 0x38
	public v3d startPos; // 0x40
	public bool hasContactPos; // 0x48
	public bool hasStartPos; // 0x49
	public float speedMod; // 0x4C
	public int celebrationType; // 0x50
	public float currentWeight; // 0x54

	// Methods

	// RVA: 0x108DDA8 Offset: 0x108DDA8 VA: 0x108DDA8
	public void .ctor(PlayerAnimation animID, float timeToPlay) { }

	// RVA: 0x108DE8C Offset: 0x108DE8C VA: 0x108DE8C
	public void .ctor(PlayerAnimation animID, float timeToPlay, bool isMirrored, v3d target, float speed = 0) { }

	// RVA: 0x108DEF4 Offset: 0x108DEF4 VA: 0x108DEF4
	public void .ctor(PlayerAnimation animID, float timeToPlay, int celebType) { }

	// RVA: 0x108DDEC Offset: 0x108DDEC VA: 0x108DDEC
	public void SetAnimation(PlayerAnimation animID) { }

	// RVA: 0x108DF48 Offset: 0x108DF48 VA: 0x108DF48
	public void SetContactPoint(v3d contactPos) { }
}

// Namespace: 
