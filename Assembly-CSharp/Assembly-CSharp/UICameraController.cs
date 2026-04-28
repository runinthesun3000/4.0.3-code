using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class UICameraController : MonoBehaviour
{
	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060001E0 RID: 480 RVA: 0x000090D4 File Offset: 0x000072D4
	public static UICameraController Instance
	{
		get
		{
			return UICameraController._instance;
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060001E1 RID: 481 RVA: 0x000090DC File Offset: 0x000072DC
	public MapManager.Class SelectedClass
	{
		get
		{
			return this._selectedClass;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060001E2 RID: 482 RVA: 0x000090E4 File Offset: 0x000072E4
	public bool IsRaceHit
	{
		get
		{
			return this._raceHit;
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x000090EC File Offset: 0x000072EC
	private void Awake()
	{
		UICameraController._instance = this;
		this._audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		foreach (object obj in Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)))
		{
			CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY = (CarDB.VISUAL_UPGRADE_CATEGORY)((int)obj);
			if (visual_UPGRADE_CATEGORY != CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL && visual_UPGRADE_CATEGORY != CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL && visual_UPGRADE_CATEGORY != CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL_REAR)
			{
				this._visualUpgradeLocatorList[visual_UPGRADE_CATEGORY] = Util.GetObjectExactMatch(base.gameObject, "Locator_" + visual_UPGRADE_CATEGORY.ToString());
			}
		}
		DirectorInformation.Paused = false;
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x000091C4 File Offset: 0x000073C4
	private IEnumerator Start()
	{
		while (Assets.IsLoadingScene)
		{
			yield return 1;
		}
		this.Setup();
		base.StartCoroutine(this.Setup2());
		yield break;
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x000091E0 File Offset: 0x000073E0
	private IEnumerator Setup2()
	{
		while (MapManager.Instance == null)
		{
			yield return 1;
		}
		MapManager.Instance.ShowMap(false);
		this._classMapIcons.Add(MapManager.GetClass("e_story_01"), MapManager.Instance.FindChild("e_story_01"));
		this._classMapIcons.Add(MapManager.GetClass("d_story_01"), MapManager.Instance.FindChild("d_story_01"));
		this._classMapIcons.Add(MapManager.GetClass("c_story_01"), MapManager.Instance.FindChild("c_story_01"));
		this._classMapIcons.Add(MapManager.GetClass("b_story_01"), MapManager.Instance.FindChild("b_story_01"));
		this._classMapIcons.Add(MapManager.GetClass("a_story_01"), MapManager.Instance.FindChild("a_story_01"));
		this._classMapIcons.Add(MapManager.GetClass("z_ladder_racewars_01"), MapManager.Instance.FindChild("z_ladder_racewars_01"));
		this._selectedClass = MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass);
		global::EB.Sequence.Component.Activate(null, "OnUICameraControllerSetupComplete", typeof(SequenceEvent_GameEvent));
		yield break;
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060001E6 RID: 486 RVA: 0x000091FC File Offset: 0x000073FC
	public float CameraTransitionProgress
	{
		get
		{
			return this._progress;
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060001E7 RID: 487 RVA: 0x00009204 File Offset: 0x00007404
	public float ZoomProgress
	{
		get
		{
			return this._zoomProgress;
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000920C File Offset: 0x0000740C
	public bool IsReadyForNewTrackPiece
	{
		get
		{
			return this._isReadyForNewTrackPiece;
		}
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00009214 File Offset: 0x00007414
	private void Setup()
	{
		this._homePosition = GameObject.Find(this.Screens[0].TriggerName + "_LOCATOR").transform.position;
		this._homeFocus = GameObject.Find(this.Screens[0].TriggerName + "_FOCUS").transform;
		this._currentDegreesOfFreedom = this.Screens[0].DegreesOfFreedom;
		this._currentFocus = GameObject.Find("CameraContainer").transform;
		this._currentFocus.position = this._homeFocus.position;
		this._targetFocus = this._homeFocus.position;
		this._targetPosition = this._homePosition;
		this._mainCamera = GameObject.Find("Main Camera");
		this._mainCamera.transform.parent = this._currentFocus;
		this._mainCamera.transform.position = this._targetPosition;
		this._mainCamera.transform.LookAt(this._currentFocus);
		this._mainCamera.GetComponentInChildren<CameraRotation>().UI = this;
		this._currentSelection = this.Screens[0].TriggerName;
		this._progress = 1f;
		this._mapMaterials = GameObject.Find("LOCATOR_MAP").GetComponentsInChildren<Renderer>();
		this._locator_player = GameObject.Find("LOCATOR_PLAYER");
		this._locatorStart = GameObject.Find("LOCATOR_START");
		this.CurrentScreen = UICameraController.ScreenType.GarageMain;
		this._mainCamera.camera.fov = 40f;
		this._locator_garage = GameObject.Find("LOCATOR_GARAGE").transform.GetChild(0).gameObject;
		this._initialized = true;
	}

	// Token: 0x060001EA RID: 490 RVA: 0x000093C8 File Offset: 0x000075C8
	private void Update()
	{
		if (this._raceLoading)
		{
			return;
		}
		if (this._mainCamera != null && this._initialized)
		{
			if (this._progress < 1f)
			{
				if (this.CurrentScreen == UICameraController.ScreenType.Visual)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 5f;
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, this._targetPosition, this._progress);
					this._mainCamera.transform.LookAt(this._currentFocus);
					if (this._progress > 1f)
					{
						this.ProgressComplete();
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map && this._raceHit)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 1.5f;
					foreach (Renderer renderer in this._mapMaterials)
					{
						foreach (Material material in renderer.materials)
						{
							if (material.HasProperty("_TintColor"))
							{
								material.SetColor("_TintColor", new Color(material.GetColor("_TintColor").r, material.GetColor("_TintColor").g, material.GetColor("_TintColor").b, 1f - this._progress));
							}
						}
					}
					if (this._progress > 1f)
					{
						global::EB.Debug.Log("UICameraController Update: MapUI.Instance.LoadRace", new object[0]);
						if (MapUI.Instance != null)
						{
							MapUI.Instance.LoadRace();
							this._raceLoading = true;
							this._inputEnabled = false;
						}
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map && !this._newMapFocus)
				{
					if (this._progress == 0f)
					{
						this._startingCameraPosition = this._mainCamera.transform.position;
						GameObject.Find("TopBarUI").GetComponent<TopBarUI>().ToggleEnableBackButton(false);
					}
					if (this._previousSelection == "MY_CARS" || this._previousSelection == "PERFORMANCE")
					{
						this.StopCameraMovement();
						if (MapManager.Instance.gameObject != null)
						{
							MapManager.Instance.ShowMap(true);
						}
						this.ProgressComplete();
						this._newMapFocus = false;
						if (this._previousSelection == "PERFORMANCE")
						{
							this._previousSelection = "HOME";
						}
					}
					else if (this._progress < 0.25f)
					{
						this._progress += global::UnityEngine.Time.deltaTime * 0.5f;
						this._mainCamera.transform.position = Vector3.Lerp(this._startingCameraPosition, new Vector3(0f, 6f, -1f), this._progress * 4f);
						this._mainCamera.transform.LookAt(this._currentFocus);
						if (this._progress > 0.25f)
						{
							this._startingCameraPosition = this._mainCamera.transform.position;
							global::EB.Debug.Log("UICameraController Update: GO TO MAP", new object[0]);
							if (MapManager.Instance.gameObject != null)
							{
								MapManager.Instance.ShowMap(true);
							}
							GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
							if (objectExactMatch != null)
							{
								objectExactMatch.SetActive(false);
							}
							if (this._locator_garage != null)
							{
								this._locator_garage.SetActive(false);
							}
						}
					}
					else
					{
						this._progress += global::UnityEngine.Time.deltaTime * 0.5f;
						Vector3 vector = Vector3.Lerp(new Vector3(0f, this.MAP_MIN_CAMERA_HEIGHT * 2f, -1f), new Vector3(this._currentFocus.position.x, this.MAP_MIN_CAMERA_HEIGHT, this._currentFocus.position.z - 750f), (this._progress - 0.25f) / 0.75f);
						this._mainCamera.transform.position = Vector3.Lerp(this._startingCameraPosition, vector, (this._progress - 0.25f) / 0.75f);
						this._mainCamera.transform.eulerAngles = new Vector3(45f, 0f, 0f);
						this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, (this._progress - 0.25f) / 0.75f);
						if (this._progress > 1f)
						{
							this.ProgressComplete();
							global::EB.Debug.Log("UICameraController Update: UpdateMapUI", new object[0]);
							this.SetDefaultPositions();
							if (Profile.Instance.Recipe != null)
							{
								int num = (int)(Profile.Instance.Recipe.CarClass + 1);
								int @class = (int)MapManager.GetClass(Profile.Instance.CurrentMapId);
								bool flag = RaceDB.RACE_MODE.RACE_WARS == RaceDB.GetRaceMode(Profile.Instance.CurrentMapId);
								if ((num != @class || flag) && Profile.Instance != null && Profile.Instance.CurrentMapId != null)
								{
									string text = string.Empty;
									if (RaceWarsManager.Instance.RWChallengeInfo.challengeActive)
									{
										MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(RaceWarsManager.Instance.RWChallengeInfo.carClass);
										text = MapManager.GetClassPrefix(raceClassFromCarClass) + "_racewars_01";
									}
									else if (CarManager.Instance.OwnedCars.Count > 0)
									{
										if (Profile.Instance.Recipe.CarClass > CarClass.CAR_CLASS.FIVE)
										{
											text = this._classMapIcons[MapManager.Class.SIX]._mapId;
										}
										else
										{
											text = MapManager.GetClassPrefix((MapManager.Class)num) + "_story_01";
										}
										global::EB.Debug.Log(string.Concat(new object[]
										{
											"UICameraController Update: carTier = ",
											num,
											", currentMissionTier = ",
											@class,
											", Changing CurrentMapId from ",
											Profile.Instance.CurrentMapId,
											" to ",
											text
										}), new object[0]);
										Profile.Instance.CurrentMapId = text;
									}
								}
								if (MapManager.Instance.gameObject != null)
								{
									MapManager.Class class2 = MapManager.GetClass(Profile.Instance.CurrentMapId);
									this.SetMapFocus(this._classMapIcons[class2].transform, true);
									MapDBObject.MapInfo mapInfo = MapManager.Instance.MapDB.GetMapInfo(Profile.Instance.CurrentMapId);
									MapElement mapElement;
									if (mapInfo == null)
									{
										mapElement = this._classMapIcons[class2];
										Profile.Instance.CurrentMapId = this._classMapIcons[class2]._mapId;
									}
									else
									{
										mapElement = mapInfo.mapElement.GetComponent<MapElement>();
									}
									if (mapElement != null)
									{
										this.UpdateMapUI(mapElement, false);
									}
								}
							}
						}
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map && this._newMapFocus)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 1.5f;
					this._currentFocus.position = Vector3.Lerp(this._currentFocus.position, this._targetFocus, this._progress * this._progress);
					this.ProcessInput();
					if (this._progress > 1f)
					{
						this.ProgressComplete();
						global::EB.Debug.Log("UICameraController Update: MAP SELECTION MADE", new object[0]);
						this._newMapFocus = false;
					}
				}
				else if ((this._previousSelection == "MAP" || this._previousSelection == "MY_CARS" || this._previousSelection == "PERFORMANCE") && this.CurrentScreen == UICameraController.ScreenType.GarageMain)
				{
					global::EB.Debug.Log("UICameraController Update: RETURN TO GARAGE FROM MAP", new object[0]);
					this.StopCameraMovement();
					if (MapManager.Instance.gameObject != null)
					{
						MapManager.Instance.ShowMap(false);
					}
					GameObject objectExactMatch2 = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
					if (objectExactMatch2 != null)
					{
						objectExactMatch2.SetActive(true);
					}
					if (this._locator_garage != null)
					{
						this._locator_garage.SetActive(true);
					}
					this._mainCamera.camera.fov = this._targetFOV;
					this._mainCamera.transform.position = this._targetPosition;
					this._currentFocus.position = this._targetFocus;
					this._mainCamera.transform.LookAt(this._currentFocus);
					this._newMapFocus = false;
					this._progress = 1f;
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.CameraMode)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 2f;
					this._deltaPosition = Vector2.zero;
					this.SetupTargetsForCameraMode();
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.localPosition = Vector3.Lerp(this._mainCamera.transform.localPosition, this._targetPosition, this._progress);
					this._currentFocus.transform.position = Vector3.Lerp(this._currentFocus.transform.position, this._targetFocus, this._progress);
					this._mainCamera.transform.LookAt(this._currentFocus.position + new Vector3(0f, (this._mainCamera.transform.localPosition.y >= 1.5f) ? 0f : (Mathf.Clamp01(Mathf.Pow(1f - this._mainCamera.transform.localPosition.y / 1.5f, 2f)) * 0.5f)));
					if (this._progress > 1f)
					{
						this.ProgressComplete();
						global::EB.Debug.Log("UICameraController Update: CAMERA MODE SELECTION", new object[0]);
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 0.75f;
					this._currentFocus.position = Vector3.Lerp(this._currentFocus.position, this._targetFocus, this._progress);
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, this._targetPosition, this._progress);
					this._mainCamera.transform.eulerAngles = new Vector3(45f, 0f, 0f);
					if (this._progress > 1f)
					{
						this.ProgressComplete();
						global::EB.Debug.Log("UICameraController Update: MAP SELECTION", new object[0]);
					}
				}
				else
				{
					this._progress += global::UnityEngine.Time.deltaTime;
					this._currentFocus.position = Vector3.Lerp(this._currentFocus.position, this._targetFocus, this._progress);
					this._currentFocus.transform.rotation = Quaternion.Euler(Vector3.zero);
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, this._targetPosition, this._progress);
					this._mainCamera.transform.LookAt(this._currentFocus);
					if (this._progress >= 1f)
					{
						if (this.CurrentScreen != UICameraController.ScreenType.GarageMain)
						{
							this.ProgressComplete();
						}
						else
						{
							this._progress = 1f;
						}
						global::EB.Debug.Log("UICameraController Update: OTHER SELECTION", new object[0]);
					}
				}
			}
			else
			{
				if (!this._positionSet)
				{
					this.SetDefaultPositions();
				}
				this.ProcessInput();
			}
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000A0C8 File Offset: 0x000082C8
	public void MoveCameraToVisualUpgradeLocator(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL || visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL || visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL_REAR)
		{
			return;
		}
		this._targetPosition = this._visualUpgradeLocatorList[visualUpgradeCategory].transform.position;
		this._mainCamera.transform.LookAt(this._currentFocus);
		if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY)
		{
			this._targetFOV = 30f;
		}
		else
		{
			this._targetFOV = 40f;
		}
		this.ResetProgress();
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000A148 File Offset: 0x00008348
	private void SetDefaultPositions()
	{
		if (!(this._currentSelection == "PERFORMANCE") || !(this._previousSelection == "MAP"))
		{
			global::EB.Debug.LogWarning("Setting default position", new object[0]);
			this._currentFocus.transform.eulerAngles = Vector3.zero;
			this._mainCamera.transform.parent = this._currentFocus;
			this._defaultCamPosition = this._mainCamera.transform.localPosition;
		}
		else
		{
			this._progress = 1f;
		}
		this._positionSet = true;
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000A1E8 File Offset: 0x000083E8
	private void ProcessInput()
	{
		if (!this._inputEnabled || Camera.main == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		Vector3 vector = Vector3.zero;
		if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			vector = Input.GetTouch(0).position;
			flag = true;
		}
		else if (Input.GetMouseButtonDown(0))
		{
			vector = Input.mousePosition;
			flag = true;
		}
		else if (FastGamepad.ActivateButtonPressed())
		{
			vector = ControllerCursor.CursorPosition;
			flag = true;
		}
		if (Input.GetMouseButton(0) || Input.touchCount >= 1)
		{
			flag2 = true;
		}
		if (flag)
		{
			if (this.CurrentScreen != UICameraController.ScreenType.Map)
			{
				Ray ray = Camera.main.ScreenPointToRay(vector);
				this.MakeSelection(ray);
			}
			else if (vector.y > Util.ScreenSize.y * 0.3f && vector.y < Util.ScreenSize.y * 0.9f)
			{
				if (vector.x < this._mapPrevButtonPositionX || vector.x > this._mapNextButtonPositionX || (vector.y > Util.ScreenSize.y * 0.36f && this._isRaceSelectorUp))
				{
					Ray ray2 = Camera.main.ScreenPointToRay(vector);
					this.MakeSelection(ray2);
				}
				else if (!this._isRaceSelectorUp)
				{
					Ray ray3 = Camera.main.ScreenPointToRay(vector);
					this.MakeSelection(ray3);
				}
			}
		}
		if (this._positionSet)
		{
			if (Input.touchCount > 0)
			{
				if (Input.GetTouch(0).phase == TouchPhase.Began)
				{
					this._touchDownPosition = Input.GetTouch(0).position;
					this._lastPosition = Input.GetTouch(0).position;
				}
				if (!this._zoomingIn && !this._zoomingOut && !this._newMapFocus)
				{
					this._deltaPosition = Input.GetTouch(0).deltaPosition / (float)Screen.height;
					if (Input.GetTouch(0).deltaTime > 0f)
					{
						this._deltaPosition *= global::UnityEngine.Time.deltaTime / Input.GetTouch(0).deltaTime;
					}
					this._currentPosition = Input.GetTouch(0).position;
					this._lastPosition = Input.GetTouch(0).position;
				}
			}
			else if (FastGamepad.ActivateButtonDown())
			{
				if (FastGamepad.ActivateButtonPressed())
				{
					this._touchDownPosition = vector;
					this._lastPosition = vector;
				}
				if (!this._zoomingIn && !this._zoomingOut && !this._newMapFocus)
				{
					this._deltaPosition = (ControllerCursor.CursorPosition - this._lastPosition) / (float)Screen.height;
					global::EB.Debug.Log("Delta " + this._deltaPosition, new object[0]);
					this._currentPosition = ControllerCursor.CursorPosition;
					this._lastPosition = ControllerCursor.CursorPosition;
				}
			}
			else
			{
				this._lastPosition = Vector3.zero;
				this._deltaPosition = Vector3.zero;
				this._currentPosition = Vector3.zero;
			}
			switch (this.CurrentScreen)
			{
			case UICameraController.ScreenType.GarageMain:
			case UICameraController.ScreenType.MyCars:
			case UICameraController.ScreenType.Customize:
			case UICameraController.ScreenType.Performance:
			case UICameraController.ScreenType.MyCrew:
				if (this._previousSelection != "MAP")
				{
					if (this._lastPosition != Vector2.zero && this._touchDownPosition != Vector2.zero)
					{
						this._heightToAdd = Mathf.Lerp(this._heightToAdd, this._currentDegreesOfFreedom * Mathf.Clamp(-(this._lastPosition.y - this._touchDownPosition.y) / (float)Screen.height * 0.5f, -0.25f, 1f), global::UnityEngine.Time.deltaTime);
						this._sideAmountToMove = Mathf.Lerp(this._sideAmountToMove, this._currentDegreesOfFreedom * Mathf.Clamp(-(this._lastPosition.x - this._touchDownPosition.x) / (float)Screen.width * 0.5f, -1f, 1f), global::UnityEngine.Time.deltaTime);
					}
					else
					{
						this._heightToAdd = Mathf.Lerp(this._heightToAdd, 0f, global::UnityEngine.Time.deltaTime);
						this._sideAmountToMove = Mathf.Lerp(this._sideAmountToMove, 0f, global::UnityEngine.Time.deltaTime);
					}
					this._mainCamera.transform.localPosition = this._defaultCamPosition + this._mainCamera.transform.right * this._sideAmountToMove;
					this._mainCamera.transform.localPosition += new Vector3(0f, this._heightToAdd, 0f);
					this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, 0.1f, 10f), this._mainCamera.transform.position.z);
					this._mainCamera.transform.LookAt(this._currentFocus);
				}
				break;
			case UICameraController.ScreenType.Map:
				if (!this._inputEnabled)
				{
					return;
				}
				if (!this._zoomingIn && !this._zoomingOut && !this._scrolling && !this._clickingIcon)
				{
					if (this._lastPosition.y > Util.ScreenSize.y * 0.43f && this._mainCamera.transform.position.y < this.MAP_MAX_CAMERA_HEIGHT && this._deltaPosition != Vector2.zero)
					{
						this._translationAmount = new Vector3(-1000f * this._deltaPosition.x, 0f, -1000f * this._deltaPosition.y);
					}
					this._translationAmount = Vector3.Lerp(this._translationAmount, Vector3.zero, global::UnityEngine.Time.deltaTime * this.Damping);
					this._currentScrollDisplacement += this._translationAmount.x;
					if (Mathf.Abs(this._currentScrollDisplacement) > this._maxScrollDisplacement)
					{
						MapManager.Class @class = this._selectedClass;
						if (this._currentScrollDisplacement > this._maxScrollDisplacement)
						{
							@class++;
						}
						else if (this._currentScrollDisplacement < -this._maxScrollDisplacement)
						{
							@class--;
						}
						if (MapManager.Instance.IsUnlocked(@class))
						{
							GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
							if (screen != null)
							{
								MapTopBarUI componentInChildren = screen.GetComponentInChildren<MapTopBarUI>();
								if (componentInChildren != null)
								{
									componentInChildren.OnClassSelected(@class, true, true);
									return;
								}
							}
						}
					}
					Vector3 vector2 = this._currentFocus.position + this._translationAmount;
					Bounds mapBounds = MapManager.Instance.GetMapBounds();
					if (vector2.x < mapBounds.min.x)
					{
						this._translationAmount.x = Mathf.Max(0f, this._translationAmount.x);
					}
					else if (vector2.x > mapBounds.max.x)
					{
						this._translationAmount.x = Mathf.Min(0f, this._translationAmount.x);
					}
					if (vector2.z < mapBounds.min.z)
					{
						this._translationAmount.z = Mathf.Max(0f, this._translationAmount.z);
					}
					else if (vector2.z > mapBounds.max.z)
					{
						this._translationAmount.z = Mathf.Min(0f, this._translationAmount.z);
					}
					this._translationAmount.z = 0f;
					this._targetFocus += this._translationAmount;
					this._currentFocus.position += this._translationAmount;
					if (this._positionSet && !this._zoomingIn && !this._zoomingOut)
					{
						this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, new Vector3(this._currentFocus.position.x, this._mainCamera.transform.position.y, this._currentFocus.position.z - 750f), global::UnityEngine.Time.deltaTime * 8f);
						this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, this.MAP_MIN_CAMERA_HEIGHT, this.MAP_MAX_CAMERA_HEIGHT), this._mainCamera.transform.position.z);
						this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
						this._mainCamera.transform.eulerAngles = new Vector3(45f, 0f, 0f);
					}
					if (!flag2 && Mathf.Abs(this._currentScrollDisplacement) > this._minSpringDisplacement)
					{
						base.StartCoroutine(this.ScrollToClass(this._selectedClass));
					}
				}
				break;
			case UICameraController.ScreenType.CameraMode:
			{
				if (this._deltaPosition.x != 0f)
				{
					this._rotationAmount = this._deltaPosition.x * 50f;
				}
				else
				{
					this._rotationAmount = Mathf.Lerp(this._rotationAmount, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
				}
				if (this._deltaPosition.y != 0f)
				{
					this._cameraHeightToAdd = -this._deltaPosition.y * 5f;
				}
				else
				{
					this._cameraHeightToAdd = Mathf.Lerp(this._cameraHeightToAdd, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
				}
				if (this.UpdateFOV())
				{
					this._rotationAmount = 0f;
					this._cameraHeightToAdd = 0f;
				}
				this._mainCamera.transform.position += new Vector3(0f, this._cameraHeightToAdd, 0f);
				this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, -this.CAMERA_MODE_PULLED_OUT_DISTANCE - this.CAMERA_MODE_AMOUNT_TO_PULL_IN * (1f - (this._mainCamera.camera.fov - this._camera_min_used_fov) / (this._camera_max_used_fov - this._camera_min_used_fov)));
				this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, this.CAMERA_MODE_MIN_HEIGHT, this.CAMERA_MODE_MAX_HEIGHT), this._mainCamera.transform.position.z);
				this._currentFocus.Rotate(new Vector3(0f, this._rotationAmount, 0f));
				if (this._locator_player == null)
				{
					this._locator_player = GameObject.Find("LOCATOR_PLAYER");
				}
				float num = 0f;
				if (this._locator_player != null)
				{
					float num2 = this._locator_player.transform.eulerAngles.y + 360f - this._currentFocus.transform.eulerAngles.y;
					num2 %= 360f;
					if (num2 < 90f)
					{
						float num3;
						if (num2 < 90f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = num2 / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						else
						{
							num3 = (90f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
					else if (num2 < 180f)
					{
						float num3;
						if (num2 < 90f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = (num2 - 90f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						else
						{
							num3 = (180f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
					else if (num2 < 270f)
					{
						float num3;
						if (num2 < 270f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = (num2 - 180f) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						else
						{
							num3 = (270f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
					else if (num2 < 360f)
					{
						float num3;
						if (num2 < 270f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = (num2 - 270f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						else
						{
							num3 = (360f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
				}
				this._currentFocus.transform.position = this._locator_player.transform.position + Vector3.Scale(new Vector3(num, num, num), this._locator_player.transform.forward);
				this._currentFocus.transform.position = new Vector3(this._currentFocus.transform.position.x, 0.5f, this._currentFocus.transform.position.z);
				this._mainCamera.transform.LookAt(this._currentFocus.position + new Vector3(0f, (this._mainCamera.transform.localPosition.y >= 1.5f) ? 0f : (Mathf.Clamp01(Mathf.Pow(1f - this._mainCamera.transform.localPosition.y / 1.5f, 2f)) * 0.5f)));
				this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, 0.1f, 10f), this._mainCamera.transform.position.z);
				break;
			}
			}
		}
		else
		{
			this._heightToAdd = 0f;
			this._sideAmountToMove = 0f;
		}
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000B290 File Offset: 0x00009490
	public IEnumerator ScrollToClass(MapManager.Class mapClass)
	{
		if (this._classMapIcons[mapClass] != null)
		{
			if (this._scrolling)
			{
				yield break;
			}
			this._scrolling = true;
			GameObject mapScreenObj = ScreenManager.Instance.GetScreen("MapUI");
			if (mapScreenObj != null)
			{
				MapUI mapUI = mapScreenObj.GetComponent<MapUI>();
				MapDBObject.MapInfo mapInfo = MapManager.Instance.MapDB.GetMapInfo(this._classMapIcons[mapClass]._mapId);
				RaceDB.RaceData nextStoryRace = mapUI.GetCurrentRace(mapInfo, null);
				bool shouldStartRaceWarsFTE = RaceWarsManager.Instance.RaceWarsOn && !RaceWarsManager.Instance.RWChallengeInfo.challengeActive && Profile.Instance.IsRaceWon("e_story_06") && Profile.Instance.OnlineFuel > 0 && !RaceWarsManager.Instance.CompletedFTE;
				if (shouldStartRaceWarsFTE || RaceWarsManager.Instance.RWChallengeInfo.challengeActive)
				{
					mapInfo = MapManager.Instance.MapDB.GetMapInfo(MapManager.GetMapId(MapManager.GetRaceClassFromCarClass(RaceWarsManager.Instance.RWChallengeInfo.carClass), RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG));
					if (shouldStartRaceWarsFTE)
					{
						global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsFTEStart", typeof(SequenceEvent_GameEvent));
					}
				}
				else if (RaceDB.IsPIRequirementMet(nextStoryRace) && RaceDB.IsSuspensionRequirementMet(nextStoryRace))
				{
					mapInfo = MapManager.Instance.MapDB.GetMapInfo(MapManager.GetMapId(nextStoryRace.raceClass, nextStoryRace.raceMode, RaceDB.RACE_TYPE.DRAG));
				}
				else
				{
					mapInfo = MapManager.Instance.MapDB.GetMapInfo(Profile.Instance.CurrentMapId);
				}
				if (mapInfo != null)
				{
					MapElement mElement = mapInfo.mapElement.GetComponent<MapElement>();
					MapIcon mIcon = mElement.GetComponentInChildren<MapIcon>();
					this._lastMapIconClicked = mIcon;
					bool collapsible = mIcon._isCollapsible;
					if (collapsible)
					{
						this.SetMapFocus(mElement.transform, true);
					}
					else
					{
						this.SetMapFocus(this._classMapIcons[mapClass].transform, true);
					}
					mIcon.IsSelected = true;
					MapTopBarUI topBarMap = mapScreenObj.GetComponentInChildren<MapTopBarUI>();
					if (topBarMap != null)
					{
						topBarMap.ToggleInput(false);
					}
					while (Mathf.Abs(this._classMapIcons[mapClass].transform.position.x - this._mainCamera.transform.position.x) > this._minSpringDisplacement)
					{
						yield return null;
					}
					this.UpdateMapUI(mElement, false);
					if (topBarMap != null)
					{
						topBarMap.ToggleInput(true);
					}
				}
			}
		}
		this._selectedClass = mapClass;
		this._currentScrollDisplacement = 0f;
		this._scrolling = false;
		yield break;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000B2BC File Offset: 0x000094BC
	private void MakeSelection(Ray ray)
	{
		this._clickingIcon = true;
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 10000f))
		{
			if (raycastHit.collider.gameObject.tag == MapElement.GetTag())
			{
				MapIcon mapIcon = raycastHit.collider.gameObject.GetComponent<MapIcon>();
				if (mapIcon._isCollapsible)
				{
					if (mapIcon.IsSelected)
					{
						mapIcon = this._classMapIcons[this._selectedClass].GetComponentInChildren<MapIcon>();
						this.UpdateMapUI(mapIcon.Parent, true);
					}
					else
					{
						mapIcon.Select(true);
						this.SetMapFocus(mapIcon.transform, true);
					}
				}
				else
				{
					this.UpdateMapUI(mapIcon.Parent, false);
				}
				this._lastMapIconClicked = mapIcon;
			}
			else if (raycastHit.collider.gameObject.tag == "MapSubIcon")
			{
				raycastHit.collider.gameObject.GetComponent<MapSubIcon>().OnSubIconClicked(raycastHit.collider.gameObject, true);
			}
			else
			{
				foreach (UICameraController.ScreenInfo screenInfo in this.Screens)
				{
					if (raycastHit.collider.gameObject.name == screenInfo.TriggerName)
					{
						this.SelectionMade(screenInfo.TriggerName);
					}
				}
			}
		}
		else
		{
			bool flag = this._lastMapIconClicked != null && this._lastMapIconClicked._isCollapsible;
			if (this.CurrentScreen == UICameraController.ScreenType.Map && flag)
			{
				this._lastMapIconClicked.Select(false);
				this.UpdateMapUI(this._classMapIcons[this._selectedClass], true);
			}
			this._clickingIcon = false;
		}
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000B484 File Offset: 0x00009684
	public void RaceHit()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
		if (objectExactMatch != null)
		{
			objectExactMatch.SetActive(true);
		}
		else
		{
			global::EB.Debug.LogWarning("Cannot find player locator!", new object[0]);
		}
		this._raceHit = true;
		this._locatorStart.transform.position = new Vector3(this._targetFocus.x, 0f, this._targetFocus.z);
		this._locatorStart.transform.eulerAngles = this._trackRotation;
		this.ResetProgress();
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000B524 File Offset: 0x00009724
	private bool PinkSlipDone()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP && (global::EB.Time.Now >= Profile.Instance.GetBossPinkSlipExpiryTime(MapManager.GetClass(Profile.Instance.CurrentMapId)) || Profile.Instance.IsRaceWon(RaceDB.GetRaceIds(RaceDB.GetClass(Profile.Instance.CurrentMapId), RaceDB.RACE_MODE.BOSS_PINK_SLIP)[0]));
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000B594 File Offset: 0x00009794
	private bool DailyRaceDone()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.DAILY && DailyRaceManager.Instance.TodaysRacesComplete();
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000B5C4 File Offset: 0x000097C4
	private bool LadderDone(MapElement selectedME)
	{
		if (RaceDB.GetRaceMode(selectedME._mapId) == RaceDB.RACE_MODE.LADDER)
		{
			MapManager.Instance.SelectedMapId = selectedME._mapId;
			MapDBObject.MapInfo selectedMapInfo = MapManager.Instance.SelectedMapInfo;
			if (selectedMapInfo != null && selectedMapInfo.raceIDList.Count > 0)
			{
				string text = selectedMapInfo.raceIDList[selectedMapInfo.raceIDList.Count - 1];
				if (Profile.Instance.IsRaceWon(text))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000B640 File Offset: 0x00009840
	private bool TestTrackOff(MapElement selectedMap)
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.TEST_TRACK && !selectedMap.Visible && (TournamentManager.Instance.Latest == null || (!TournamentManager.Instance.Latest.isTestTrackEvent || (TournamentManager.Instance.Latest.isTestTrackEvent && !TournamentManager.Instance.Latest.IsActive())));
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000B6C0 File Offset: 0x000098C0
	private bool OnlineRaceOff()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.ONLINE && (RaceWarsManager.Instance != null && RaceWarsManager.Instance.RaceWarsOn && Profile.Instance.IsRaceWon("e_story_06"));
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000B71C File Offset: 0x0000991C
	public void RefreshMap()
	{
		this.UpdateMapUI(MapManager.Instance.FindChild(Profile.Instance.CurrentMapId), true);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000B744 File Offset: 0x00009944
	public void UpdateMapUI(MapElement selectedMap, bool updateCamera)
	{
		if (selectedMap == null || this.CurrentScreen != UICameraController.ScreenType.Map)
		{
			return;
		}
		if (MapManager.Instance == null)
		{
			global::EB.Debug.LogWarning("MapManager is null!", new object[0]);
			return;
		}
		if (!ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			global::EB.Debug.LogWarning("MapUI is closed!", new object[0]);
			return;
		}
		if (Hub.Instance.State != HubState.Connected)
		{
			return;
		}
		if (this.PinkSlipDone() || this.DailyRaceDone() || this.TestTrackOff(selectedMap) || this.OnlineRaceOff())
		{
			RaceDB.RACE_MODE race_MODE = RaceDB.RACE_MODE.STORY;
			MapManager.Class @class = MapManager.GetClass(Profile.Instance.CurrentMapId);
			if (@class == MapManager.Class.SIX)
			{
				race_MODE = RaceDB.RACE_MODE.LADDER;
			}
			Profile.Instance.CurrentMapId = MapManager.GetMapId(@class, race_MODE, RaceDB.RACE_TYPE.DRAG);
			MapManager.Instance.SelectedMapId = Profile.Instance.CurrentMapId;
			if (Profile.Instance.CurrentMapId != null)
			{
				global::EB.Debug.Log("MAP ID RIGHT NOW IS " + Profile.Instance.CurrentMapId, new object[0]);
			}
			selectedMap = MapManager.Instance.FindChild(Profile.Instance.CurrentMapId);
			if (selectedMap == null)
			{
				global::EB.Debug.Log("CANNOT FIND THE MAP ID! THIS IS A PROBLEM!", new object[0]);
			}
		}
		else if (selectedMap != null)
		{
			MapManager.Instance.SelectedMapId = selectedMap._mapId;
			Profile.Instance.CurrentMapId = selectedMap._mapId;
		}
		if (selectedMap != null)
		{
			foreach (MapElement mapElement in MapManager.Instance.gameObject.GetComponentsInChildren<MapElement>())
			{
				if (mapElement._mapId != selectedMap._mapId)
				{
					mapElement.GetComponentInChildren<MapIcon>().Select(false);
				}
				else
				{
					mapElement.GetComponentInChildren<MapIcon>().Select(true);
				}
			}
		}
		if (MapUI.Instance != null)
		{
			if (MapManager.Instance.SelectedMapInfo != null)
			{
				MapUI.Instance.UpdateInfoPanel(MapManager.Instance.SelectedMapInfo, null);
			}
			else
			{
				global::EB.Debug.LogError("SelectedMapInfo is null!", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("MapUI.Instance is null!", new object[0]);
		}
		if (updateCamera)
		{
			this.SetMapFocus(selectedMap.transform, true);
		}
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000B9A0 File Offset: 0x00009BA0
	private void StopCameraMovement()
	{
		base.StopCoroutine("Zoom");
		base.StopCoroutine("Pan");
		this._deltaPosition = Vector2.zero;
		this._translationAmount = Vector3.zero;
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000B9DC File Offset: 0x00009BDC
	private IEnumerator DoZoom(MapManager.Class _class)
	{
		this.StopCameraMovement();
		GameObject.Find("TopBarUI").GetComponent<TopBarUI>().ToggleEnableBackButton(false);
		this._zoomProgress = 0f;
		if (this._zoomingOut)
		{
			AnimatePosition.Do(this._currentFocus.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(100f, 0f, 280f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			AnimateRotation.Do(this._mainCamera, EZAnimation.ANIM_MODE.To, new Vector3(90f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			while (this._zoomProgress < 1f)
			{
				this._zoomProgress += global::UnityEngine.Time.deltaTime;
				this._mainCamera.transform.localPosition = Vector3.Lerp(this._mainCamera.transform.localPosition, new Vector3(0f, this.MAP_MAX_CAMERA_HEIGHT - this._currentFocus.position.y, 0f), Mathf.Pow(this._zoomProgress, 2f));
				this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
				if (this._zoomProgress > 0.5f)
				{
					MapManager.Instance.LerpRegionColors(true, (this._zoomProgress - 0.5f) / 0.5f);
				}
				yield return new WaitForEndOfFrame();
			}
		}
		else if (this._zoomingIn)
		{
			MapElement _selectedMapElement = null;
			if (_class != MapManager.Class.SIX)
			{
				MapDBObject.MapInfo mapInfo = MapManager.Instance.MapDB.GetMapInfo(MapManager.GetClassPrefix(_class) + "_story_01");
				if (mapInfo != null)
				{
					_selectedMapElement = mapInfo.mapElement.GetComponent<MapElement>();
				}
			}
			else
			{
				MapDBObject.MapInfo mapInfo2 = MapManager.Instance.MapDB.GetMapInfo(MapManager.GetClassPrefix(_class) + "_drag_challenge_01");
				if (mapInfo2 != null)
				{
					_selectedMapElement = mapInfo2.mapElement.GetComponent<MapElement>();
				}
			}
			if (_selectedMapElement == null)
			{
				global::EB.Debug.LogError("We may have bad data, unable to find a map element to zoom in on!", new object[0]);
				this._zoomProgress = 1f;
				this.ProgressComplete();
				yield break;
			}
			bool _updatedInfoPanel = false;
			AnimatePosition.Do(this._currentFocus.gameObject, EZAnimation.ANIM_MODE.To, _selectedMapElement.transform.position, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			AnimateRotation.Do(this._mainCamera, EZAnimation.ANIM_MODE.To, new Vector3(45f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			while (this._zoomProgress < 1f)
			{
				this._zoomProgress += global::UnityEngine.Time.deltaTime;
				this._mainCamera.transform.localPosition = Vector3.Lerp(this._mainCamera.transform.localPosition, new Vector3(0f, this.MAP_MIN_CAMERA_HEIGHT - this._currentFocus.position.y, -750f), this._zoomProgress);
				this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
				MapManager.Instance.LerpRegionColors(false, this._zoomProgress);
				if (this._zoomProgress > 0.5f && !_updatedInfoPanel)
				{
					_updatedInfoPanel = true;
				}
				yield return new WaitForEndOfFrame();
			}
			this.UpdateMapUI(_selectedMapElement, false);
			this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
			this._zoomingIn = false;
			this._zoomingOut = false;
		}
		this._zoomProgress = 1f;
		this.ProgressComplete();
		yield break;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000BA08 File Offset: 0x00009C08
	private void UpdateMapZoom()
	{
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000BA0C File Offset: 0x00009C0C
	public void SetMapFocus(Transform newFocus, bool playAudio = true)
	{
		if (this.CurrentScreen == UICameraController.ScreenType.Map)
		{
			this.StopCameraMovement();
			this._targetPosition = new Vector3(newFocus.position.x, 400f, newFocus.position.z - 750f);
			this._targetFocus = newFocus.position;
			this._trackRotation = newFocus.transform.eulerAngles;
			if (playAudio)
			{
				this._audioEmitter.Play(this._cameraMapTransit);
			}
		}
		this._progress = 0f;
		this._newMapFocus = true;
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000BAA4 File Offset: 0x00009CA4
	private void ResetProgress()
	{
		this._progress = 0f;
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null)
		{
			gameObject.GetComponent<TopBarUI>().ToggleEnableBackButton(false);
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000BAE0 File Offset: 0x00009CE0
	private void ProgressComplete()
	{
		this._progress = 1f;
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null && TutorialManager.Instance.IsTutorialCompleted())
		{
			gameObject.GetComponent<TopBarUI>().ToggleEnableBackButton(true);
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000BB2C File Offset: 0x00009D2C
	public void ZoomIn(MapManager.Class _class)
	{
		this._zoomingIn = true;
		this._zoomingOut = false;
		this._zoomTime = 0f;
		base.StartCoroutine(this.DoZoom(_class));
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000BB58 File Offset: 0x00009D58
	public void ZoomOut()
	{
		this._zoomingIn = false;
		this._zoomingOut = true;
		this._zoomTime = 0f;
		base.StartCoroutine(this.DoZoom(MapManager.Class.ONE));
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000BB84 File Offset: 0x00009D84
	private bool UpdateFOV()
	{
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			if (Input.touchCount == 2)
			{
				if (Input.GetTouch(1).phase == TouchPhase.Began)
				{
					this._startTouchDistance = Vector3.Magnitude(Input.GetTouch(0).position - Input.GetTouch(1).position);
					this._startingFOV = this._mainCamera.camera.fov;
				}
				this._currentTouchApartDistance = Vector3.Magnitude(Input.GetTouch(0).position - Input.GetTouch(1).position);
				this._fovChange = (this._camera_max_used_fov - this._camera_min_used_fov) * (this._currentTouchApartDistance - this._startTouchDistance) / (float)Screen.height;
			}
			else
			{
				this._fovChange = 0f;
				this._currentTouchApartDistance = 0f;
				this._lastTouchApartDistance = 0f;
				this._deltaTouchApartDistance = 0f;
				this._startingFOV = this._mainCamera.camera.fov;
			}
			this._targetFOV = Mathf.Clamp(this._startingFOV + this._fovChange, this._camera_min_used_fov, this._camera_max_used_fov);
			this._mainCamera.camera.fov = this._targetFOV;
			return this._fovChange != 0f;
		}
		return false;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000BD00 File Offset: 0x00009F00
	public void SetNewCameraPosition(Vector3 newPosition)
	{
		this._targetPosition = new Vector3(newPosition.x, this._mainCamera.transform.position.y, newPosition.z);
		this._isReadyForNewTrackPiece = false;
		this._movingToNewTrackPiece = true;
		this.ResetProgress();
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000BD54 File Offset: 0x00009F54
	public void SelectionMade(string objectName)
	{
		if (this._currentSelection == objectName)
		{
			return;
		}
		if (this._currentSelection == "VISUAL" || this._currentSelection == "MY_CARS" || this._currentSelection == "CAMERA" || this._currentSelection == "MY_CREW")
		{
			return;
		}
		if (objectName != "HOME")
		{
			this._selectionLevel++;
		}
		this._previousSelection = this._currentSelection;
		this._currentSelection = objectName;
		this._positionSet = false;
		foreach (UICameraController.ScreenInfo screenInfo in this.Screens)
		{
			if (screenInfo.TriggerName == objectName)
			{
				if (objectName == "MY_CARS")
				{
					GameObject gameObject = GameObject.Find(screenInfo.TriggerName + "_LOCATOR");
					if (!(gameObject != null))
					{
						global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_LOCATOR", new object[0]);
						return;
					}
					this._targetPosition = gameObject.transform.position;
					Transform transform = GameObject.Find(screenInfo.TriggerName + "_FOCUS").transform;
					if (!(transform != null))
					{
						global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_FOCUS", new object[0]);
						return;
					}
					this._targetFocus = transform.position;
				}
				this._currentDegreesOfFreedom = screenInfo.DegreesOfFreedom;
				if (screenInfo.TargetFOV == 0f)
				{
					this._targetFOV = 40f;
				}
				else
				{
					this._targetFOV = screenInfo.TargetFOV;
				}
				this._mainCamera.transform.parent = null;
			}
		}
		this.ResetProgress();
		if (objectName == "HOME")
		{
			this.ProgressComplete();
			this.CurrentScreen = UICameraController.ScreenType.GarageMain;
		}
		else if (objectName == "MY_CARS")
		{
			this.ProgressComplete();
			this.CurrentScreen = UICameraController.ScreenType.MyCars;
		}
		else if (objectName == "MAP")
		{
			this.CurrentScreen = UICameraController.ScreenType.Map;
			this._zoomingOut = false;
			this._zoomingIn = false;
		}
		else if (objectName == "MY_CREW")
		{
			ScreenManager.Instance.OpenScreen("MyCrewUI", false);
			this.CurrentScreen = UICameraController.ScreenType.MyCrew;
		}
		else if (objectName == "CUSTOMIZE")
		{
			if (this._previousSelection == "HOME")
			{
				ScreenManager.Instance.OpenScreen("CustomizeUI", false);
			}
			this.CurrentScreen = UICameraController.ScreenType.Customize;
		}
		else if (objectName == "PERFORMANCE")
		{
			this.ProgressComplete();
			if (this._previousSelection == "CUSTOMIZE")
			{
				ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
			}
			this.CurrentScreen = UICameraController.ScreenType.Performance;
		}
		else if (objectName == "VISUAL")
		{
			if (this._previousSelection == "CUSTOMIZE")
			{
				ScreenManager.Instance.OpenScreen("VisualUpgradeUI", false);
			}
			this.CurrentScreen = UICameraController.ScreenType.Visual;
		}
		else if (objectName == "CAMERA")
		{
			this.CurrentScreen = UICameraController.ScreenType.CameraMode;
			this._collider = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Collider");
			float z = this._collider.transform.localScale.z;
			this._camera_min_used_fov = this.CAMERA_MIN_FOV - (5.3f - z) * 10f;
			this._camera_max_used_fov = this.CAMERA_MAX_FOV - (5.3f - z) * 12.5f;
			global::EB.Debug.Log(string.Concat(new object[] { "MIN FOV: ", this._camera_min_used_fov, " ... MAX FOV: ", this._camera_max_used_fov }), new object[0]);
		}
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000C170 File Offset: 0x0000A370
	private void SetupTargetsForCameraMode()
	{
		this._mainCamera.transform.parent = this._currentFocus;
		if (this._deltaPosition.x != 0f)
		{
			this._rotationAmount = this._deltaPosition.x * 50f;
		}
		else
		{
			this._rotationAmount = Mathf.Lerp(this._rotationAmount, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
		}
		if (this._deltaPosition.y != 0f)
		{
			this._cameraHeightToAdd = -this._deltaPosition.y * 5f;
		}
		else
		{
			this._cameraHeightToAdd = Mathf.Lerp(this._cameraHeightToAdd, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
		}
		this._rotationAmount = 0f;
		this._cameraHeightToAdd = 0f;
		this._rotationAmount = 0f;
		this._cameraHeightToAdd = 0f;
		this._targetPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, -this.CAMERA_MODE_PULLED_OUT_DISTANCE - this.CAMERA_MODE_AMOUNT_TO_PULL_IN * (1f - (this._mainCamera.camera.fov - this._camera_min_used_fov) / (this._camera_max_used_fov - this._camera_min_used_fov)));
		this._targetPosition += new Vector3(0f, this._cameraHeightToAdd, 0f);
		this._targetPosition = new Vector3(this._targetPosition.x, Mathf.Clamp(this._targetPosition.y, this.CAMERA_MODE_MIN_HEIGHT, this.CAMERA_MODE_MAX_HEIGHT), this._targetPosition.z);
		this._currentFocus.Rotate(new Vector3(0f, this._rotationAmount, 0f));
		if (this._locator_player == null)
		{
			this._locator_player = GameObject.Find("LOCATOR_PLAYER");
		}
		float num = 0f;
		if (this._locator_player != null)
		{
			float num2 = this._locator_player.transform.eulerAngles.y + 360f - this._currentFocus.transform.eulerAngles.y;
			num2 %= 360f;
			if (num2 < 90f)
			{
				float num3;
				if (num2 < 90f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = num2 / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				else
				{
					num3 = (90f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
			else if (num2 < 180f)
			{
				float num3;
				if (num2 < 90f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = (num2 - 90f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				else
				{
					num3 = (180f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
			else if (num2 < 270f)
			{
				float num3;
				if (num2 < 270f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = (num2 - 180f) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				else
				{
					num3 = (270f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
			else if (num2 < 360f)
			{
				float num3;
				if (num2 < 270f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = (num2 - 270f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				else
				{
					num3 = (360f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
		}
		this._targetFocus = this._locator_player.transform.position + Vector3.Scale(new Vector3(num, num, num), this._locator_player.transform.forward);
		this._targetFocus = new Vector3(this._targetFocus.x, 0.5f, this._targetFocus.z);
		this._targetPosition = new Vector3(this._targetPosition.x, Mathf.Clamp(this._targetPosition.y, 0.1f, 10f), this._targetPosition.z);
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000C63C File Offset: 0x0000A83C
	private void NextSelected()
	{
		this.SelectionMade("MAP");
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000C64C File Offset: 0x0000A84C
	private void BackSelectedParam(object opts)
	{
		this._backSelectedOptions = opts;
		this.BackSelected();
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000C65C File Offset: 0x0000A85C
	private void BackSelected()
	{
		if (this._progress < 1f)
		{
			return;
		}
		this._selectionLevel--;
		Hashtable hashtable = null;
		if (this._backSelectedOptions != null)
		{
			hashtable = this._backSelectedOptions as Hashtable;
		}
		bool flag = hashtable != null && hashtable.ContainsKey("CarSelected") && (bool)hashtable["CarSelected"];
		if (this.CurrentScreen != UICameraController.ScreenType.Map && !flag && ScreenManager.Instance.IsScreenOpen("MapUI") && this.CurrentScreen != UICameraController.ScreenType.Performance)
		{
			if (this._previousSelection == "MAP")
			{
				return;
			}
			if (this._previousSelection == "HOME")
			{
				this._currentSelection = "MAP";
			}
		}
		else if (this.CurrentScreen == UICameraController.ScreenType.MyCars && this._previousSelection == "MAP")
		{
			this._selectionLevel = 0;
			this._previousSelection = "MY_CARS";
			this._currentSelection = "HOME";
		}
		else if (this.CurrentScreen == UICameraController.ScreenType.Performance && this._previousSelection == "MAP")
		{
			this._previousSelection = "PERFORMANCE";
			this._currentSelection = "MAP";
			MapUI.Instance.UpdateInfoPanel(MapManager.Instance.SelectedMapInfo, null);
		}
		else
		{
			string currentSelection = this._currentSelection;
			this._currentSelection = this._previousSelection;
			this._previousSelection = currentSelection;
		}
		foreach (UICameraController.ScreenInfo screenInfo in this.Screens)
		{
			if (screenInfo.TriggerName == this._currentSelection)
			{
				GameObject gameObject = GameObject.Find(screenInfo.TriggerName + "_LOCATOR");
				if (!(gameObject != null))
				{
					global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_LOCATOR", new object[0]);
					return;
				}
				this._targetPosition = gameObject.transform.position;
				Transform transform = GameObject.Find(screenInfo.TriggerName + "_FOCUS").transform;
				if (!(transform != null))
				{
					global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_FOCUS", new object[0]);
					return;
				}
				this._targetFocus = transform.position;
				this._currentDegreesOfFreedom = screenInfo.DegreesOfFreedom;
				if (screenInfo.TargetFOV == 0f)
				{
					this._targetFOV = 40f;
				}
				else
				{
					this._targetFOV = screenInfo.TargetFOV;
				}
				this._mainCamera.transform.parent = null;
			}
		}
		if (this._currentSelection == "HOME")
		{
			this.CurrentScreen = UICameraController.ScreenType.GarageMain;
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableInput");
			}
		}
		else if (this._currentSelection == "MY_CARS")
		{
			this.CurrentScreen = UICameraController.ScreenType.MyCars;
		}
		else if (this._currentSelection == "MAP")
		{
			this.CurrentScreen = UICameraController.ScreenType.Map;
		}
		else if (this._currentSelection == "MY_CREW")
		{
			this.CurrentScreen = UICameraController.ScreenType.MyCrew;
		}
		else if (this._currentSelection == "CUSTOMIZE")
		{
			this.CurrentScreen = UICameraController.ScreenType.Customize;
		}
		else if (this._currentSelection == "PERFORMANCE")
		{
			this.CurrentScreen = UICameraController.ScreenType.Performance;
		}
		else if (this._currentSelection == "VISUAL")
		{
			this.CurrentScreen = UICameraController.ScreenType.Visual;
		}
		this._backSelectedOptions = null;
		this._positionSet = false;
		this.ResetProgress();
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000CA3C File Offset: 0x0000AC3C
	public void ToggleEnableInput(bool enableTouch)
	{
		this._inputEnabled = enableTouch;
	}

	// Token: 0x040000EA RID: 234
	private static UICameraController _instance;

	// Token: 0x040000EB RID: 235
	public float Damping = 1f;

	// Token: 0x040000EC RID: 236
	public float MAP_MAX_CAMERA_HEIGHT = 615f;

	// Token: 0x040000ED RID: 237
	public float MAP_MIN_CAMERA_HEIGHT = 175f;

	// Token: 0x040000EE RID: 238
	public float MAP_CAMERA_ANGLE = 16f;

	// Token: 0x040000EF RID: 239
	public float CAMERA_MODE_MIN_HEIGHT = 0.5f;

	// Token: 0x040000F0 RID: 240
	public float CAMERA_MODE_MAX_HEIGHT = 6f;

	// Token: 0x040000F1 RID: 241
	public float CAMERA_MODE_PULLED_OUT_DISTANCE = 3.5f;

	// Token: 0x040000F2 RID: 242
	public float CAMERA_MODE_AMOUNT_TO_PULL_IN = 3f;

	// Token: 0x040000F3 RID: 243
	public float CAMERA_MAX_FOV = 70f;

	// Token: 0x040000F4 RID: 244
	public float CAMERA_MIN_FOV = 45f;

	// Token: 0x040000F5 RID: 245
	public float CAMERA_ROTATE_BIAS_AMOUNT = 3f;

	// Token: 0x040000F6 RID: 246
	public float CAMERA_ANGLE_FOR_MAX_BIAS = 60f;

	// Token: 0x040000F7 RID: 247
	private float _camera_max_used_fov;

	// Token: 0x040000F8 RID: 248
	private float _camera_min_used_fov;

	// Token: 0x040000F9 RID: 249
	private GameObject _collider;

	// Token: 0x040000FA RID: 250
	public float _maxScrollDisplacement = 300f;

	// Token: 0x040000FB RID: 251
	public float _minSpringDisplacement = 50f;

	// Token: 0x040000FC RID: 252
	private float _currentScrollDisplacement;

	// Token: 0x040000FD RID: 253
	private Dictionary<MapManager.Class, MapElement> _classMapIcons = new Dictionary<MapManager.Class, MapElement>();

	// Token: 0x040000FE RID: 254
	private MapManager.Class _selectedClass = MapManager.Class.ONE;

	// Token: 0x040000FF RID: 255
	private bool _scrolling;

	// Token: 0x04000100 RID: 256
	private MapIcon _lastMapIconClicked;

	// Token: 0x04000101 RID: 257
	public UICameraController.ScreenInfo[] Screens;

	// Token: 0x04000102 RID: 258
	public AudioEvent _cameraMapTransit;

	// Token: 0x04000103 RID: 259
	private GameObject _mainCamera;

	// Token: 0x04000104 RID: 260
	private Transform _currentFocus;

	// Token: 0x04000105 RID: 261
	private Vector3 _homePosition = Vector3.zero;

	// Token: 0x04000106 RID: 262
	private Transform _homeFocus;

	// Token: 0x04000107 RID: 263
	private Vector3 _targetPosition = Vector3.zero;

	// Token: 0x04000108 RID: 264
	private Vector3 _targetFocus = Vector3.zero;

	// Token: 0x04000109 RID: 265
	private Vector3 _trackRotation = Vector3.zero;

	// Token: 0x0400010A RID: 266
	private Vector3 _defaultCamPosition = Vector3.zero;

	// Token: 0x0400010B RID: 267
	private bool _positionSet;

	// Token: 0x0400010C RID: 268
	private float _currentDegreesOfFreedom;

	// Token: 0x0400010D RID: 269
	private bool _initialized;

	// Token: 0x0400010E RID: 270
	private float _progress;

	// Token: 0x0400010F RID: 271
	private float _zoomProgress = 1f;

	// Token: 0x04000110 RID: 272
	public string _currentSelection = string.Empty;

	// Token: 0x04000111 RID: 273
	public string _previousSelection = string.Empty;

	// Token: 0x04000112 RID: 274
	public int _selectionLevel;

	// Token: 0x04000113 RID: 275
	private float _targetFOV = 40f;

	// Token: 0x04000114 RID: 276
	private bool _newMapFocus;

	// Token: 0x04000115 RID: 277
	private bool _raceHit;

	// Token: 0x04000116 RID: 278
	private Renderer[] _mapMaterials;

	// Token: 0x04000117 RID: 279
	private GameObject _locatorStart;

	// Token: 0x04000118 RID: 280
	private bool _isReadyForNewTrackPiece;

	// Token: 0x04000119 RID: 281
	private bool _movingToNewTrackPiece;

	// Token: 0x0400011A RID: 282
	private GameObject _locator_garage;

	// Token: 0x0400011B RID: 283
	private GameObject _locator_player;

	// Token: 0x0400011C RID: 284
	private Vector2 _touchDownPosition = Vector3.zero;

	// Token: 0x0400011D RID: 285
	private Vector2 _lastPosition = Vector3.zero;

	// Token: 0x0400011E RID: 286
	private Vector2 _currentPosition = Vector3.zero;

	// Token: 0x0400011F RID: 287
	private Vector2 _deltaPosition = Vector3.zero;

	// Token: 0x04000120 RID: 288
	private float _heightToAdd;

	// Token: 0x04000121 RID: 289
	private float _sideAmountToMove;

	// Token: 0x04000122 RID: 290
	private float _rotationAmount;

	// Token: 0x04000123 RID: 291
	private Vector3 _translationAmount = Vector3.zero;

	// Token: 0x04000124 RID: 292
	private float _currentTouchApartDistance;

	// Token: 0x04000125 RID: 293
	private float _lastTouchApartDistance;

	// Token: 0x04000126 RID: 294
	private float _deltaTouchApartDistance;

	// Token: 0x04000127 RID: 295
	private Vector3 _startingCameraPosition = Vector3.zero;

	// Token: 0x04000128 RID: 296
	private float _cameraHeightToAdd;

	// Token: 0x04000129 RID: 297
	private float _biasedFocus;

	// Token: 0x0400012A RID: 298
	private Vector3 _cameraModeFocus = Vector3.zero;

	// Token: 0x0400012B RID: 299
	private bool _inputEnabled = true;

	// Token: 0x0400012C RID: 300
	private bool _raceLoading;

	// Token: 0x0400012D RID: 301
	private bool _clickingIcon;

	// Token: 0x0400012E RID: 302
	private object _backSelectedOptions;

	// Token: 0x0400012F RID: 303
	private AudioEmitter _audioEmitter;

	// Token: 0x04000130 RID: 304
	internal float _mapNextButtonPositionX;

	// Token: 0x04000131 RID: 305
	internal float _mapPrevButtonPositionX;

	// Token: 0x04000132 RID: 306
	internal bool _isRaceSelectorUp;

	// Token: 0x04000133 RID: 307
	private Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, GameObject> _visualUpgradeLocatorList = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, GameObject>();

	// Token: 0x04000134 RID: 308
	public GameObject _mapBG;

	// Token: 0x04000135 RID: 309
	public UICameraController.ScreenType CurrentScreen;

	// Token: 0x04000136 RID: 310
	private float _zoomAmount;

	// Token: 0x04000137 RID: 311
	private bool _zoomingOut;

	// Token: 0x04000138 RID: 312
	private bool _zoomingIn;

	// Token: 0x04000139 RID: 313
	private float _zoomTime;

	// Token: 0x0400013A RID: 314
	private float _fovChange;

	// Token: 0x0400013B RID: 315
	private float _startTouchDistance;

	// Token: 0x0400013C RID: 316
	private float _maxFOVChange;

	// Token: 0x0400013D RID: 317
	private float _startingFOV = 40f;

	// Token: 0x0200003D RID: 61
	[global::System.Serializable]
	public class ScreenInfo
	{
		// Token: 0x0400013E RID: 318
		public string Title = string.Empty;

		// Token: 0x0400013F RID: 319
		public string TriggerName = string.Empty;

		// Token: 0x04000140 RID: 320
		public float DegreesOfFreedom;

		// Token: 0x04000141 RID: 321
		public float TargetFOV;
	}

	// Token: 0x0200003E RID: 62
	public enum ScreenType
	{
		// Token: 0x04000143 RID: 323
		GarageMain,
		// Token: 0x04000144 RID: 324
		MyCars,
		// Token: 0x04000145 RID: 325
		Customize,
		// Token: 0x04000146 RID: 326
		Visual,
		// Token: 0x04000147 RID: 327
		Performance,
		// Token: 0x04000148 RID: 328
		MyCrew,
		// Token: 0x04000149 RID: 329
		Map,
		// Token: 0x0400014A RID: 330
		CameraMode
	}
}
