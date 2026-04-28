using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000257 RID: 599
public class ChooseCarUI : PopupScript
{
	// Token: 0x06000FF5 RID: 4085 RVA: 0x0005FD80 File Offset: 0x0005DF80
	protected override void OnAwake()
	{
		base.OnAwake();
		this._panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this._panel);
		this._okButtonActiveBg = Util.GetObjectExactMatch(this._okGameObject, "bg_active");
		this._okActiveCollider = Util.FindComponent<BoxCollider>(this._okButtonActiveBg);
		this._okButtonInactiveBg = Util.GetObjectExactMatch(this._okGameObject, "bg_inactive");
		this._okInactiveCollider = Util.FindComponent<BoxCollider>(this._okButtonInactiveBg);
		this._okButtonLabelObj = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk");
		this._okButtonWarningObj = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOkWarning");
		this._panelOrigPos = this._panel.transform.localPosition;
		this._repositionNow = false;
		this._selectedCarItem = null;
		this._mapClass = Profile.Instance.GetLastCompletedStoryClass();
		this._carItemInstances = new List<GameObject>();
		this._descLabel.text = Localizer.Format("ID_UI_CAR_REWARD_DESCRIPTION", new object[] { (int)(this._mapClass + 1) });
		UILabel uilabel = Util.FindComponent<UILabel>(this._okButtonWarningObj);
		uilabel.text = "*" + Localizer.GetString("ID_UI_CAR_REWARD_SUBTITLE");
		switch (this._mapClass)
		{
		case MapManager.Class.ONE:
			this.SetParams(CarClass.CAR_CLASS.TWO);
			break;
		case MapManager.Class.TWO:
			this.SetParams(CarClass.CAR_CLASS.THREE);
			break;
		case MapManager.Class.THREE:
			this.SetParams(CarClass.CAR_CLASS.FOUR);
			break;
		case MapManager.Class.FOUR:
			this.SetParams(CarClass.CAR_CLASS.FIVE);
			break;
		default:
			this.SetParams(CarClass.CAR_CLASS.ONE);
			break;
		}
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x0005FF40 File Offset: 0x0005E140
	protected override void OnStart()
	{
		base.OnStart();
		this.ToggleOkButton(false);
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x0005FF50 File Offset: 0x0005E150
	public void SetParams(CarClass.CAR_CLASS carClass)
	{
		this.Init(carClass);
		this._draggablePanel.transform.localPosition += new Vector3(1000f, 0f, 0f);
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x0005FF94 File Offset: 0x0005E194
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			BoxCollider component = this._panel.GetComponent<BoxCollider>();
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this._panel.transform);
			component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0006003C File Offset: 0x0005E23C
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this._panel.transform.localPosition += new Vector3(1500f, 0f, 0f);
		AnimatePosition.Do(this._panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._draggablePanel.enabled = true;
			this._panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x000600C0 File Offset: 0x0005E2C0
	private void OnOk(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		if (this._selectedCarItem != null)
		{
			this._allowInput = false;
			base.ClosePopup();
		}
		else
		{
			TweenAlpha tweenAlpha = Util.FindComponent<TweenAlpha>(this._okButtonWarningObj);
			UILabel uilabel = Util.FindComponent<UILabel>(this._okButtonWarningObj);
			uilabel.alpha = tweenAlpha.from;
			tweenAlpha.enabled = false;
			tweenAlpha.Reset();
			tweenAlpha.Play(true);
		}
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x00060134 File Offset: 0x0005E334
	private void OnCarItemSelected(GameObject caller)
	{
		ChooseCarCarItem component = caller.GetComponent<ChooseCarCarItem>();
		if (component != null && component != this._selectedCarItem)
		{
			if (this._selectedCarItem == null)
			{
				this.ToggleOkButton(true);
			}
			else
			{
				this._selectedCarItem.Deselect();
			}
			component.Select();
			this._selectedCarItem = component;
		}
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x0006019C File Offset: 0x0005E39C
	public static int SortByPriority(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return a.carMetaData.sortPriority - b.carMetaData.sortPriority;
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x000601B8 File Offset: 0x0005E3B8
	public void Init(CarClass.CAR_CLASS carClass)
	{
		this._flagTitleLabel.text = ((int)(carClass + 1)).ToString();
		int num = Mathf.Clamp((int)carClass, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Flag_icon");
		if (objectExactMatch != null)
		{
			UISprite component = objectExactMatch.GetComponent<UISprite>();
			component.color = Tuning.Instance.TierColors[num];
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Flag_Glow");
		if (objectExactMatch2 != null)
		{
			UISprite component2 = objectExactMatch2.GetComponent<UISprite>();
			component2.color = Tuning.Instance.TierColors[num];
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Class_title");
		if (objectExactMatch3 != null)
		{
			UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
			component3.color = Tuning.Instance.TierColors[num];
		}
		int num2 = 0;
		List<MyCarsCarItem.MyCarInfo> list = new List<MyCarsCarItem.MyCarInfo>();
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(carClass);
		for (int i = 0; i < carDataForClass.Count; i++)
		{
			MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
			myCarInfo.carMetaData = carDataForClass[i];
			if (myCarInfo.carMetaData.isUsed)
			{
				list.Add(myCarInfo);
				num2++;
			}
		}
		if (list.Count == 0)
		{
			global::EB.Debug.LogWarning("ChooseCarUI: No valid cars may be chosen at this time. Opening ClassUnlockUI instead", new object[0]);
			base.ClosePopup();
			ScreenManager.Instance.OpenPopup("ClassUnlockUI", true);
			return;
		}
		list.Sort(new Comparison<MyCarsCarItem.MyCarInfo>(ChooseCarUI.SortByPriority));
		for (int j = 0; j < list.Count; j++)
		{
			this.CreateItem(j, list[j]);
		}
		this._grid.Reposition();
		if (num2 < 4)
		{
			AnimatePosition.Do(this._draggablePanel.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, this._draggablePanel.transform.localPosition.y, this._draggablePanel.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 1f, 0.75f, null, null);
			this._draggablePanel.enabled = false;
		}
		else
		{
			AnimatePosition.Do(this._draggablePanel.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, this._draggablePanel.transform.localPosition.y, this._draggablePanel.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 1f, 0.75f, null, null);
			this._draggablePanel.enabled = true;
		}
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x00060494 File Offset: 0x0005E694
	private void CreateItem(int counter, MyCarsCarItem.MyCarInfo info)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = Vector3.back * 5f;
		this._carItemInstances.Add(gameObject);
		ChooseCarCarItem component = gameObject.GetComponent<ChooseCarCarItem>();
		if (component != null)
		{
			component.Init(info.carMetaData, -1);
		}
		UICallback componentInChildren = gameObject.GetComponentInChildren<UICallback>();
		if (componentInChildren != null)
		{
			componentInChildren.Target = this;
		}
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x00060530 File Offset: 0x0005E730
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
			if (objectExactMatch2 != null)
			{
				AnimatePosition.Do(objectExactMatch2, EZAnimation.ANIM_MODE.By, new Vector3(-2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
			if (objectExactMatch3 != null)
			{
				AnimatePosition.Do(objectExactMatch3, EZAnimation.ANIM_MODE.By, new Vector3(2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
		}
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00060618 File Offset: 0x0005E818
	private void ToggleOkButton(bool enable)
	{
		this._okActiveCollider.enabled = enable;
		this._okInactiveCollider.enabled = !enable;
		if (enable)
		{
			float num = 0.5f;
			UITweener.Begin<TweenAlpha>(this._okButtonActiveBg, num);
			UITweener.Begin<TweenAlpha>(this._okButtonInactiveBg, num);
			UITweener.Begin<TweenAlpha>(this._okButtonLabelObj, num);
			base.StartCoroutine(this.AddOkButton(num));
		}
		else
		{
			this._okButtonActiveBg.GetComponent<UISlicedSprite>().alpha = this._okButtonActiveBg.GetComponent<TweenAlpha>().from;
			this._okButtonLabelObj.GetComponent<UILabel>().alpha = this._okButtonLabelObj.GetComponent<TweenAlpha>().from;
		}
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x000606C8 File Offset: 0x0005E8C8
	private IEnumerator AddOkButton(float duration)
	{
		yield return new WaitForSeconds(duration);
		this._okButtonActiveBg.AddComponent<UIButton>();
		yield break;
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x000606F4 File Offset: 0x0005E8F4
	protected override void OnClose()
	{
		if (this._selectedCarItem != null)
		{
			this.DoAwardCar();
		}
		else
		{
			base.OnClose();
		}
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00060724 File Offset: 0x0005E924
	private void DoAwardCar()
	{
		MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
		myCarInfo.carMetaData = this._selectedCarItem.CarMetaData;
		myCarInfo.record = new CarManager.CarRecord();
		myCarInfo.record.recipe = CarDB.GetRecipe(myCarInfo.carMetaData);
		this.AwardCar(myCarInfo, new Callback(base.OnClose));
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x0006077C File Offset: 0x0005E97C
	private void AwardCar(MyCarsCarItem.MyCarInfo carInfo, Callback onComplete)
	{
		carInfo.record.recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(carInfo.record.recipe.Name, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		carInfo.record.quartermile = carInfo.record.recipe.quartermile;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		CarManager.Instance.SaveCar(carInfo.record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			if (success)
			{
				this.SwapCar(carInfo.record.recipe);
				Profile.Instance.SetActiveRecipe(carInfo.carMetaData.hash, carInfo.record.carId);
				if (ScreenManager.Instance.IsScreenOpen("MapUI"))
				{
					ScreenManager.Instance.CloseScreen("MapUI");
				}
				UICameraController.Instance.SelectionMade("HOME");
				for (int j = 0; j < this._carItemInstances.Count; j++)
				{
					NGUITools.SetActive(this._carItemInstances[j], false);
				}
				this._carItemInstances.Clear();
				onComplete();
				GameObject gameObject = ScreenManager.Instance.OpenPopup("CarAwardedUI", true);
				if (gameObject != null)
				{
					CarAwardedUI component = gameObject.GetComponent<CarAwardedUI>();
					if (component != null)
					{
						component.SetParams(carInfo.carMetaData);
					}
				}
				global::EB.Sequence.Component.Activate(this.gameObject, "OnCarRewardConfirmed", typeof(SequenceEvent_GameEvent));
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
				Telemetry.Event("custom/car_awarded", 1, hashtable);
			}
			ScreenManager.Instance.HideBlockingOperationUI();
		}));
		for (int i = 0; i <= (int)this._mapClass; i++)
		{
			string text = "class_" + (i + 1).ToString();
			global::EB.Debug.Log("unlocking " + text, new object[0]);
			UnlocksManager.Instance.Unlock(text);
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x00060890 File Offset: 0x0005EA90
	private void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(gameObject2);
		gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(@object, gameObject.transform.position, gameObject.transform.rotation);
		gameObject2.transform.parent = gameObject.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + gameObject2.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in gameObject2.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in gameObject2.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in gameObject2.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		carCreator = gameObject2.GetComponent<CarCreator>();
		carCreator.BuildVisualUpgrade(recipe, gameObject2, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		gameObject2.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			gameObject2.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject3 in array)
			{
				global::UnityEngine.Object.Destroy(gameObject3);
			}
			gameObject2.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x04001009 RID: 4105
	public UILabel _flagTitleLabel;

	// Token: 0x0400100A RID: 4106
	public UILabel _descLabel;

	// Token: 0x0400100B RID: 4107
	public GameObject _carItemPrefab;

	// Token: 0x0400100C RID: 4108
	private UIGrid _grid;

	// Token: 0x0400100D RID: 4109
	private UIDraggablePanel _draggablePanel;

	// Token: 0x0400100E RID: 4110
	private GameObject _panel;

	// Token: 0x0400100F RID: 4111
	private Vector3 _panelOrigPos;

	// Token: 0x04001010 RID: 4112
	private bool _repositionNow;

	// Token: 0x04001011 RID: 4113
	private ChooseCarCarItem _selectedCarItem;

	// Token: 0x04001012 RID: 4114
	private Texture2D _checkmarkTexture;

	// Token: 0x04001013 RID: 4115
	private MapManager.Class _mapClass;

	// Token: 0x04001014 RID: 4116
	private BoxCollider _okActiveCollider;

	// Token: 0x04001015 RID: 4117
	private BoxCollider _okInactiveCollider;

	// Token: 0x04001016 RID: 4118
	private GameObject _okButtonActiveBg;

	// Token: 0x04001017 RID: 4119
	private GameObject _okButtonInactiveBg;

	// Token: 0x04001018 RID: 4120
	private GameObject _okButtonLabelObj;

	// Token: 0x04001019 RID: 4121
	private GameObject _okButtonWarningObj;

	// Token: 0x0400101A RID: 4122
	private List<GameObject> _carItemInstances;

	// Token: 0x0400101B RID: 4123
	private bool _allowInput = true;
}
