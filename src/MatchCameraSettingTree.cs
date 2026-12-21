using UnityEngine;

public class MatchCameraSettingTree : MonoBehaviour
{
	public static MatchCameraSettingTree instance;

	private MatchCameraSetting[] matchCameraSettingNodes;

	public Vector2 targetPos;

	private MatchCameraSetting blendedCameraData;

	public MatchCameraSetting cameraData
	{
		get
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	public void UpdateWeights()
	{
		throw null;
	}

	private void UpdateClosestPoints()
	{
		throw null;
	}

	public MatchCameraSettingTree()
	{
		throw null;
	}
}
