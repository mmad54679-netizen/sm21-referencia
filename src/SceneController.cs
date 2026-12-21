using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;

public class SceneController : DontDestroySingleton<SceneController>
{
	public enum QualitySetting
	{
		MENU,
		MANAGER_SELECT,
		MANAGER_SCREEN,
		STADIUM_SCREEN,
		FACILITIES,
		MATCH
	}

	private static bool runOnce;

	private bool eventsEnabled;

	public EventSystem events;

	public StandaloneInputModule input;

	public UniversalRenderPipelineAsset menuQuality;

	public UniversalRenderPipelineAsset managerSelectQuality;

	public UniversalRenderPipelineAsset facilitiesQuality;

	public UniversalRenderPipelineAsset stadiumScreenQuality;

	public UniversalRenderPipelineAsset matchQuality;

	private QualitySetting currentQuality;

	private bool cameraFound;

	private Camera mainCamera;

	public Camera MainCamera
	{
		get
		{
			throw null;
		}
	}

	private void Start()
	{
		throw null;
	}

	private void Init()
	{
		throw null;
	}

	private void InitialiseNotifications()
	{
		throw null;
	}

	public void ResetCameraPosition()
	{
		throw null;
	}

	public void ChangeQuality(QualitySetting setting)
	{
		throw null;
	}

	public void SetEventsEnabled(bool enabled)
	{
		throw null;
	}

	public SceneController()
	{
		throw null;
	}

	static SceneController()
	{
		throw null;
	}
}
