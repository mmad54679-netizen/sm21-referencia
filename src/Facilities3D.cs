using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Facilities3D : MonoBehaviour
{
	private sealed class _003CChangeScreenAfterTime_003Ed__79 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float seconds;

		public byte screen;

		public byte options;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CChangeScreenAfterTime_003Ed__79(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CChangeScreenAfterTime_003Ed__80 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float seconds;

		public byte screen;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CChangeScreenAfterTime_003Ed__80(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	public FacilitiesOverviewScreen overviewScreen;

	public GameObject origin;

	private Vector3 defaultOriginRotation;

	public Camera cameraRef;

	public Camera overlayCameraRef;

	public Transform cameraTransform;

	public GameObject facilityLabels;

	public float rotation;

	public float northStandRotationOffset;

	private float targetRotation;

	private float rotationDelta;

	private float acceleration;

	public const float maxSpeed = 0.3f;

	private const int swipeLimit = 30;

	private float sensitivity;

	public Vector2 prevMousePos;

	private Vector2 startMousePos;

	public Vector2 mouseDelta;

	private bool isSwiping;

	public bool isModalActive;

	private bool needsSmoothing;

	private bool needsSnapping;

	public float moveTime;

	public float zoomSpeed;

	public float curZoom;

	public float zoomCap;

	public float zoomDist;

	public bool needsReset;

	public bool enableZoom;

	private bool movingCamera;

	private float cameraLerp;

	private float cameraLerpPow;

	private float cameraLerpRot;

	private float lerpPow;

	private float lerpRot;

	private float lerpRotOverview;

	public AnimationCurve lerpCurvePosition;

	public AnimationCurve lerpCurveRotation;

	public AnimationCurve lerpCurveOverview;

	public Camera[] cameraLocations;

	public FacilitySection.Type currentFacility;

	public FacilitySection.Type nextFacility;

	private Vector3 lerpStartPos;

	private Vector3 lerpEndPos;

	private Quaternion lerpStartRot;

	private Quaternion lerpEndRot;

	private float lerpStartFOV;

	private float lerpEndFOV;

	private Vector3 hitPos;

	public bool hasHitPos;

	public float offsetX;

	public float offsetZ;

	private RaycastHit hit;

	public float mouseWheelMod;

	public float prevMouseWheelMod;

	private bool isZooming;

	private bool lockGamecanvas;

	private StadiumGenerator.StadiumPos stadiumTarget;

	public GameObject trees;

	public GameObject extraBuildings;

	private float delayAfterInhibiting;

	public bool PreventScreenChange
	{
		get
		{
			throw null;
		}
	}

	private bool ChangingFacility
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

	private void Start()
	{
		throw null;
	}

	public void TranslateHeadings()
	{
		throw null;
	}

	public void SetStadiumExtraLevels(int level)
	{
		throw null;
	}

	public void SetStadiumExtras()
	{
		throw null;
	}

	public void CheckForUpdatedModels()
	{
		throw null;
	}

	public void UpdateHeadings()
	{
		throw null;
	}

	private int GetTreeIDFromSection(FacilitySection section)
	{
		throw null;
	}

	private bool IsNavigationAllowed()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void MoveCamera()
	{
		throw null;
	}

	private void StartCameraMoving()
	{
		throw null;
	}

	private void FinishCameraMoving()
	{
		throw null;
	}

	private void SetGameCanvasAsStatic()
	{
		throw null;
	}

	private IEnumerator ChangeScreenAfterTime(byte screen, byte options, float seconds)
	{
		throw null;
	}

	private IEnumerator ChangeScreenAfterTime(byte screen, float seconds)
	{
		throw null;
	}

	public void ResetStadiumSettings()
	{
		throw null;
	}

	public void ResetCamera()
	{
		throw null;
	}

	public void SmoothCameraMovement()
	{
		throw null;
	}

	public void SnapCameraToStand()
	{
		throw null;
	}

	private void DrawAllRoads()
	{
		throw null;
	}

	public void ChangeFacility(FacilitySection.Type facility)
	{
		throw null;
	}

	public void InstantlyJumpToPosition(FacilitySection.Type type)
	{
		throw null;
	}

	private void ClampRotation(ref float value)
	{
		throw null;
	}

	public Facilities3D()
	{
		throw null;
	}
}
