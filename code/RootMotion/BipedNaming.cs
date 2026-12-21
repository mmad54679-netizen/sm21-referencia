// namespace: RootMotion
// kind: class
// source: dump.cs lines 422087-422185

public static class BipedNaming // TypeDefIndex: 7814
{
	// Fields
	public static string[] typeLeft; // 0x0
	public static string[] typeRight; // 0x8
	public static string[] typeSpine; // 0x10
	public static string[] typeHead; // 0x18
	public static string[] typeArm; // 0x20
	public static string[] typeLeg; // 0x28
	public static string[] typeTail; // 0x30
	public static string[] typeEye; // 0x38
	public static string[] typeExclude; // 0x40
	public static string[] typeExcludeSpine; // 0x48
	public static string[] typeExcludeHead; // 0x50
	public static string[] typeExcludeArm; // 0x58
	public static string[] typeExcludeLeg; // 0x60
	public static string[] typeExcludeTail; // 0x68
	public static string[] typeExcludeEye; // 0x70
	public static string[] pelvis; // 0x78
	public static string[] hand; // 0x80
	public static string[] foot; // 0x88

	// Methods

	// RVA: 0x1EAFFCC Offset: 0x1EAFFCC VA: 0x1EAFFCC
	public static Transform[] GetBonesOfType(BipedNaming.BoneType boneType, Transform[] bones) { }

	// RVA: 0x1EB02CC Offset: 0x1EB02CC VA: 0x1EB02CC
	public static Transform[] GetBonesOfSide(BipedNaming.BoneSide boneSide, Transform[] bones) { }

	// RVA: 0x1EB051C Offset: 0x1EB051C VA: 0x1EB051C
	public static Transform[] GetBonesOfTypeAndSide(BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide, Transform[] bones) { }

	// RVA: 0x1EB05A0 Offset: 0x1EB05A0 VA: 0x1EB05A0
	public static Transform GetFirstBoneOfTypeAndSide(BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide, Transform[] bones) { }

	// RVA: 0x1EB064C Offset: 0x1EB064C VA: 0x1EB064C
	public static Transform GetNamingMatch(Transform[] transforms, string[][] namings) { }

	// RVA: 0x1EB017C Offset: 0x1EB017C VA: 0x1EB017C
	public static BipedNaming.BoneType GetBoneType(string boneName) { }

	// RVA: 0x1EB047C Offset: 0x1EB047C VA: 0x1EB047C
	public static BipedNaming.BoneSide GetBoneSide(string boneName) { }

	// RVA: 0x1EB0E8C Offset: 0x1EB0E8C VA: 0x1EB0E8C
	public static Transform GetBone(Transform[] transforms, BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide = 0, string[][] namings) { }

	// RVA: 0x1EB0CA4 Offset: 0x1EB0CA4 VA: 0x1EB0CA4
	private static bool isLeft(string boneName) { }

	// RVA: 0x1EB0D98 Offset: 0x1EB0D98 VA: 0x1EB0D98
	private static bool isRight(string boneName) { }

	// RVA: 0x1EB086C Offset: 0x1EB086C VA: 0x1EB086C
	private static bool isSpine(string boneName) { }

	// RVA: 0x1EB0920 Offset: 0x1EB0920 VA: 0x1EB0920
	private static bool isHead(string boneName) { }

	// RVA: 0x1EB09D4 Offset: 0x1EB09D4 VA: 0x1EB09D4
	private static bool isArm(string boneName) { }

	// RVA: 0x1EB0A88 Offset: 0x1EB0A88 VA: 0x1EB0A88
	private static bool isLeg(string boneName) { }

	// RVA: 0x1EB0B3C Offset: 0x1EB0B3C VA: 0x1EB0B3C
	private static bool isTail(string boneName) { }

	// RVA: 0x1EB0BF0 Offset: 0x1EB0BF0 VA: 0x1EB0BF0
	private static bool isEye(string boneName) { }

	// RVA: 0x1EB10A0 Offset: 0x1EB10A0 VA: 0x1EB10A0
	private static bool isTypeExclude(string boneName) { }

	// RVA: 0x1EB0780 Offset: 0x1EB0780 VA: 0x1EB0780
	private static bool matchesNaming(string boneName, string[] namingConvention) { }

	// RVA: 0x1EB1010 Offset: 0x1EB1010 VA: 0x1EB1010
	private static bool excludesNaming(string boneName, string[] namingConvention) { }

	// RVA: 0x1EB1110 Offset: 0x1EB1110 VA: 0x1EB1110
	private static bool matchesLastLetter(string boneName, string[] namingConvention) { }

	// RVA: 0x1EB11E8 Offset: 0x1EB11E8 VA: 0x1EB11E8
	private static bool LastLetterIs(string boneName, string letter) { }

	// RVA: 0x1EB0F94 Offset: 0x1EB0F94 VA: 0x1EB0F94
	private static string firstLetter(string boneName) { }

	// RVA: 0x1EB0F1C Offset: 0x1EB0F1C VA: 0x1EB0F1C
	private static string lastLetter(string boneName) { }

	// RVA: 0x1EB1228 Offset: 0x1EB1228 VA: 0x1EB1228
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
