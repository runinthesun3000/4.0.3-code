using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002A9 RID: 681
public class MyCarsUI : MonoBehaviour
{
	// Token: 0x0600137A RID: 4986 RVA: 0x0007BEC8 File Offset: 0x0007A0C8
	private void Awake()
	{
		this.panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this._arrowObj = Util.GetObjectExactMatch(base.gameObject, "Arrow");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(this._arrowObj);
		if (this._arrowObj != null)
		{
			buttonScript.onButtonPress += this.OnArrowPress;
		}
		this._classItems = new List<GameObject>();
		this._repositionNow = false;
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this.panel);
		this._panelOrigPos = this.panel.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
		NGUITools.SetActive(objectExactMatch, false);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton1");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton2");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton3");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton4");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton5");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton6");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		this._panel = this.panel.GetComponent<UIPanel>();
		this._panelClipRange = this._panel.clipRange;
		this._carTier = (TutorialManager.Instance.IsTutorialCompleted() ? Profile.Instance.Recipe.CarClass : CarClass.CAR_CLASS.ONE);
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x0007C09C File Offset: 0x0007A29C
	private bool DoesClassHaveSale(CarClass.CAR_CLASS cc)
	{
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(cc);
		foreach (CarDB.CarMetaData carMetaData in carDataForClass)
		{
			bool flag = carMetaData.softCostSale > 0 || carMetaData.hardCostSale > 0;
			bool flag2 = carMetaData.carTokenSaleExpiryTime > 0 && carMetaData.carTokenOnSalePrice > 0;
			if (flag || flag2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x0007C14C File Offset: 0x0007A34C
	private void Start()
	{
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		this.InitializePlayerCar();
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		CarTokenManager.Instance.Refresh(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			CarClass.CAR_CLASS[] enumValues = Util.GetEnumValues<CarClass.CAR_CLASS>();
			int num = 0;
			while (num < enumValues.Length && num < this._tabButtons.Count)
			{
				bool flag = this.DoesClassHaveSale(enumValues[num]);
				GameObject gameObject = this._tabButtons[num].gameObject;
				if (gameObject)
				{
					GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "SaleBanner");
					if (objectExactMatch != null)
					{
						NGUITools.SetActive(objectExactMatch, flag);
					}
				}
				num++;
			}
			this.OnSelectTier(this._carTier);
			if (!TutorialManager.Instance.IsTutorialCompleted() && this._tabButtons.Count > 1)
			{
				for (int i = 1; i < this._tabButtons.Count; i++)
				{
					MyCarsTabButton myCarsTabButton = this._tabButtons[i];
					myCarsTabButton.Disable();
				}
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "MyCarsUIOpened", typeof(SequenceEvent_GameEvent));
		}));
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x0007C1A8 File Offset: 0x0007A3A8
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x0007C1EC File Offset: 0x0007A3EC
	private void OnOpenScreen()
	{
		if (this._playerCarLocator != null)
		{
			this.SwapCar(Profile.Instance.Recipe, false);
		}
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
			Camera.mainCamera.SendMessage("DisableRender");
		}
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x0007C24C File Offset: 0x0007A44C
	private void OnBackClicked()
	{
		bool flag = ScreenManager.Instance.IsScreenOpen("GarageUI");
		if (flag)
		{
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableRender");
				Camera.mainCamera.SendMessage("EnableInput");
			}
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x0007C2B8 File Offset: 0x0007A4B8
	private void OnArrowPress(GameObject go, bool isPressed)
	{
		this.isArrowPressed = isPressed;
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x0007C2C4 File Offset: 0x0007A4C4
	public void OnTier1Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.ONE);
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x0007C2D0 File Offset: 0x0007A4D0
	public void OnTier2Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.TWO);
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x0007C2DC File Offset: 0x0007A4DC
	public void OnTier3Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.THREE);
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x0007C2E8 File Offset: 0x0007A4E8
	public void OnTier4Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.FOUR);
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x0007C2F4 File Offset: 0x0007A4F4
	public void OnTier5Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.FIVE);
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x0007C300 File Offset: 0x0007A500
	public void OnTier6Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.SIX);
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x0007C30C File Offset: 0x0007A50C
	private void OnSelectTier(CarClass.CAR_CLASS tier)
	{
		foreach (GameObject gameObject in this._classItems)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._classItems.Clear();
		this.hideArrow = false;
		this._draggablePanel.currentMomentum = Vector3.zero;
		this._draggablePanel.ResetPosition();
		this._panel.clipRange = this._panelClipRange;
		this.panel.transform.localPosition = this._panelOrigPos;
		this.InitGrid(tier);
		foreach (MyCarsTabButton myCarsTabButton in this._tabButtons)
		{
			myCarsTabButton.Deselect();
		}
		if (tier < (CarClass.CAR_CLASS)this._tabButtons.Count)
		{
			this._tabButtons[(int)tier].Select();
		}
		this._repositionNow = true;
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x0007C44C File Offset: 0x0007A64C
	public void SetInitialCarTier(CarClass.CAR_CLASS tier)
	{
		global::EB.Debug.LogWarning("Setting Initial Car Tier to " + tier, new object[0]);
		this._carTier = tier;
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x0007C47C File Offset: 0x0007A67C
	private void InitGrid(CarClass.CAR_CLASS carClass)
	{
		GameObject gameObject = NGUITools.AddChild(this.panel, this.classPrefab);
		gameObject.transform.localPosition = new Vector3(10000f, 10000f, 1f);
		MyCarsClassItem component = gameObject.GetComponent<MyCarsClassItem>();
		component.Init(this, carClass, true);
		this._classItems.Add(gameObject);
		this._repositionNow = true;
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x0007C4E0 File Offset: 0x0007A6E0
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			float num = this.InitialGridPosition.y;
			foreach (GameObject gameObject in this._classItems)
			{
				Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(gameObject.transform);
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Label");
				Bounds bounds2 = NGUIMath.CalculateRelativeWidgetBounds(objectExactMatch2.transform);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Grid");
				Bounds bounds3 = NGUIMath.CalculateRelativeWidgetBounds(objectExactMatch3.transform);
				gameObject.transform.localPosition = new Vector3(this.InitialGridPosition.x, num, -1f);
				num -= bounds.size.y + this.spaceBetweenTiers;
			}
			BoxCollider component = this.panel.GetComponent<BoxCollider>();
			Bounds bounds4 = NGUIMath.CalculateRelativeWidgetBounds(this.panel.transform);
			component.center = new Vector3(bounds4.center.x, bounds4.center.y, 0f);
			component.size = new Vector3(bounds4.size.x, bounds4.size.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
		if (this.isArrowPressed && !this.isAnimating)
		{
			this.AnimateToSelected();
		}
		this.ManageArrow();
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x0007C6BC File Offset: 0x0007A8BC
	private void ManageArrow()
	{
		if (this.hideArrow)
		{
			return;
		}
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			float num = 0f;
			bool flag = false;
			if (this._classItems.Count > 0)
			{
				MyCarsClassItem component = this._classItems[0].GetComponent<MyCarsClassItem>();
				if (component != null)
				{
					int selectedIndex = component.GetSelectedIndex();
					UIGrid componentInChildren = this._classItems[0].GetComponentInChildren<UIGrid>();
					if (componentInChildren != null)
					{
						num = (float)Mathf.Max(0, selectedIndex / componentInChildren.maxPerLine - 1) * componentInChildren.cellHeight;
					}
				}
				if (num > 0f && this.panel.transform.localPosition.y < this._panelOrigPos.y + num)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				NGUITools.SetActive(this._arrowObj, false);
				this.isArrowPressed = false;
				this.hideArrow = true;
			}
			else
			{
				NGUITools.SetActive(this._arrowObj, true);
			}
		}
		else
		{
			NGUITools.SetActive(this._arrowObj, false);
		}
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x0007C7D8 File Offset: 0x0007A9D8
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this.isAnimating = true;
		this.panel.transform.localPosition += new Vector3(0f, -650f, 0f);
		AnimatePosition.Do(this.panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this.isAnimating = false;
			this._draggablePanel.enabled = true;
			this.panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x0007C864 File Offset: 0x0007AA64
	private void AnimateToSelected()
	{
		float yOffset = 0f;
		if (this._classItems.Count > 0)
		{
			MyCarsClassItem component = this._classItems[0].GetComponent<MyCarsClassItem>();
			if (component != null)
			{
				int num = Mathf.Min(component.GetSelectedIndex(), component.GetCurrentlyLoadedIndex());
				UIGrid componentInChildren = this._classItems[0].GetComponentInChildren<UIGrid>();
				if (componentInChildren != null)
				{
					yOffset = (float)Mathf.Max(0, num / componentInChildren.maxPerLine - 1) * componentInChildren.cellHeight;
				}
			}
		}
		Vector3 vector = new Vector3(this._panelOrigPos.x, this._panelOrigPos.y + yOffset, this._panelOrigPos.z);
		this.isAnimating = true;
		AnimatePosition.Do(this.panel, EZAnimation.ANIM_MODE.To, vector, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this.isAnimating = false;
			this._draggablePanel.enabled = true;
			this._panel.clipRange = new Vector4(this._panelClipRange.x, this._panelClipRange.y - yOffset, this._panelClipRange.z, this._panelClipRange.w);
		}));
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x0007C97C File Offset: 0x0007AB7C
	public void SwapCar(CarDB.Recipe recipe, bool waitOneFrame = false)
	{
		if (this._playerCarLocator == null)
		{
			global::EB.Debug.LogError("car locator is null", new object[0]);
			return;
		}
		if (this._playerCar == null)
		{
			this.InitializePlayerCar();
		}
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(this._playerCar);
		this._playerCar = (GameObject)global::UnityEngine.Object.Instantiate(@object, this._playerCarLocator.transform.position, this._playerCarLocator.transform.rotation);
		this._playerCar.transform.parent = this._playerCarLocator.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + this._playerCar.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in this._playerCar.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in this._playerCar.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in this._playerCar.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, waitOneFrame);
		this._playerCar.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			this._playerCar.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject in array)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			this._playerCar.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(this._playerCar);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x0400136A RID: 4970
	public GameObject classPrefab;

	// Token: 0x0400136B RID: 4971
	private GameObject panel;

	// Token: 0x0400136C RID: 4972
	private bool _repositionNow;

	// Token: 0x0400136D RID: 4973
	private List<GameObject> _classItems;

	// Token: 0x0400136E RID: 4974
	private GameObject _playerCarLocator;

	// Token: 0x0400136F RID: 4975
	private GameObject _playerCar;

	// Token: 0x04001370 RID: 4976
	private CarCreator _carCreator;

	// Token: 0x04001371 RID: 4977
	public float spaceBetweenTiers = 80f;

	// Token: 0x04001372 RID: 4978
	public Vector2 InitialGridPosition = new Vector2(30f, -40f);

	// Token: 0x04001373 RID: 4979
	private Vector3 _panelOrigPos;

	// Token: 0x04001374 RID: 4980
	private UIDraggablePanel _draggablePanel;

	// Token: 0x04001375 RID: 4981
	private GameObject _arrowObj;

	// Token: 0x04001376 RID: 4982
	private List<MyCarsTabButton> _tabButtons = new List<MyCarsTabButton>();

	// Token: 0x04001377 RID: 4983
	private UIPanel _panel;

	// Token: 0x04001378 RID: 4984
	private Vector4 _panelClipRange;

	// Token: 0x04001379 RID: 4985
	private bool isAnimating;

	// Token: 0x0400137A RID: 4986
	private bool isArrowPressed;

	// Token: 0x0400137B RID: 4987
	private bool hideArrow;

	// Token: 0x0400137C RID: 4988
	private CarClass.CAR_CLASS _carTier;
}
