using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationData : MonoBehaviour
{
	public enum CurveShape
	{
		SMOOTH,
		FLAT
	}

	[Serializable]
	public class ClipStorage
	{
		public ClipData[] clipArray;

		public ClipData CreateEmptyClip(bool addToClipArray = true)
		{
			throw null;
		}

		public void AddClip(ClipData addedClip)
		{
			throw null;
		}

		public void RemoveClipAt(int index)
		{
			throw null;
		}

		public bool HasClipData(ClipData clip)
		{
			throw null;
		}

		public bool HasClip(AnimationClip clip)
		{
			throw null;
		}

		public ClipData GetClipdata(AnimationClip clip)
		{
			throw null;
		}

		public ClipStorage()
		{
			throw null;
		}
	}

	[Serializable]
	public class ClipData
	{
		public bool editorClipExpanded;

		public bool hasRecordedData;

		public AnimationClip clipReference;

		public int clipHash;

		public AnimationName animName;

		public VectorCurve3D position;

		public VectorCurve3D rotation;

		public VectorCurve3D velocity;

		public AnimationCurve footWeight;

		public bool makesContact;

		public ContactPoint contactPoint;

		public AnimationCurve blendCurve;

		public float maxLayerWeight;

		public float playBackSpeed;

		public float previewTime;

		public ClipToBake bakeData;

		public ClipData()
		{
			throw null;
		}

		public void ClearRecordedData()
		{
			throw null;
		}
	}

	[Serializable]
	public class VectorCurve3D
	{
		public AnimationCurve x;

		public AnimationCurve y;

		public AnimationCurve z;

		private Vector3 evaulatedVector3;

		public VectorCurve3D()
		{
			throw null;
		}

		public int AddKeyFrame(float time, Vector3 value, CurveShape shape)
		{
			throw null;
		}

		public Vector3 GetVector3(float time, bool makeNew = false)
		{
			throw null;
		}
	}

	[Serializable]
	public class ContactPoint
	{
		public Vector3 contactPos;

		public Vector3 contactRot;

		public float contactTime;

		private bool editorContactExpanded;

		public bool EditorContactExpanded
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

		public ContactPoint()
		{
			throw null;
		}
	}

	[Serializable]
	public class ClipToBake
	{
		public AnimationClip clip;

		public GameObject recorderPlayerObject;

		public Animator recorderAnimator;

		public AnimRecorder recorder;

		public GameObject contactPlayerObject;

		public Animator contactAnimator;

		public ContactEditor contact;

		public GameObject previewPlayerObject;

		public Animator previewAnimator;

		public ContactEditor preview;

		public ClipToBake()
		{
			throw null;
		}
	}

	[Serializable]
	private class ClipWrapper
	{
		public List<ClipData> allClips;

		public ClipWrapper()
		{
			throw null;
		}
	}

	public enum AnimationName
	{
		Unknown = -1,
		Shoot,
		Volley,
		Foot_Control,
		Pass_Short,
		Pass_Long,
		Throw_In,
		Standing_Tackle,
		Slide_Tackle,
		Jump_Header,
		Knee_Control,
		Waist_Control,
		Chest_Control,
		Pass_Flat,
		Ball_Set_Stop,
		Chop,
		LaCroqueta,
		CrossBodyDrag,
		SingleFeint,
		DoubleFeint,
		High_Block,
		Overhead_Kick,
		Standing_Header,
		Goalkeeper_Punch,
		Pass_Curl,
		Pass_Cut,
		Pass_Slice,
		Pass_Straight,
		Pass_Sidefoot,
		Kick_Followthrough,
		Tackle_Reaction,
		GK_Jump_Catch,
		GK_Chest_Catch,
		GK_Scoop,
		Place_Ball,
		Touch_Side_Heel,
		DribbleLeft,
		DribbleRight,
		Dribble,
		Dribble2,
		ControlHighKick,
		ControlDropCush,
		ControlCushPass,
		FoulFallRoll,
		FoulFallKnees,
		FoulFallKneesProtest,
		TackleBarge,
		FoulDenyAngry,
		FoulDeny
	}

	private string clipDataProjectFilePath;

	private string clipDataArrayProjectFilePath;

	public GameObject playerPrefab;

	public GameObject ballPrefab;

	public RuntimeAnimatorController editableRuntimeController;

	public ClipStorage clipStorage;

	public static PlayerAnimationData instance;

	public KeeperDiveLength keeperDiveLength;

	public KeeperDiveLength keeperGetUpLength;

	private ClipData copiedClip;

	private AnimationName lookedUpName;

	public bool HasCopiedClip
	{
		get
		{
			throw null;
		}
	}

	public bool HasCopiedAllClips
	{
		get
		{
			throw null;
		}
	}

	public bool CanOverwriteClip(AnimationClip clipToCompare)
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void GenerateClipHashes()
	{
		throw null;
	}

	public int AddKeyframeToClip(ClipData clip, float time, Vector3 pos, Vector3 eulerRot, Vector3 vel, float footWeight, CurveShape shape = CurveShape.FLAT)
	{
		throw null;
	}

	public void CopyClip(ClipData dataBeingCopied)
	{
		throw null;
	}

	public void CopyAllClips()
	{
		throw null;
	}

	public void PasteClip()
	{
		throw null;
	}

	public void PasteAllClips()
	{
		throw null;
	}

	public void PasteClipInto(ref ClipData pasteDestination)
	{
		throw null;
	}

	public void RecordClip(ClipData clipToRecord)
	{
		throw null;
	}

	public void ClearRecording(ClipData clipToClear)
	{
		throw null;
	}

	public void VisualiseContact(ClipData clipToRecord)
	{
		throw null;
	}

	public void PreviewClip(ClipData clipToRecord)
	{
		throw null;
	}

	public AnimationName GetNameFromAnimationType(PlayerAnimation animationID)
	{
		throw null;
	}

	public ClipData GetClipDataReference(PlayerAnimation animationID)
	{
		throw null;
	}

	public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles)
	{
		throw null;
	}

	public PlayerAnimationData()
	{
		throw null;
	}

	static PlayerAnimationData()
	{
		throw null;
	}
}
