using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000263 RID: 611
public class DailyGoalItem : MonoBehaviour
{
	// Token: 0x06001063 RID: 4195 RVA: 0x00062A74 File Offset: 0x00060C74
	public void Awake()
	{
		this._goalView = Util.GetObjectExactMatch(base.gameObject, "GoalView");
		this._carListView = Util.GetObjectExactMatch(base.gameObject, "CarListView");
		this._carList = Util.GetObjectExactMatch(this._carListView, "CarList");
		this._newGoalBaner = Util.GetObjectExactMatch(base.gameObject, "NewGoal");
		this._description = Util.GetObjectExactMatch(base.gameObject, "Description");
		this._goalName = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "GoalTitle"), "Name");
		this._manufacturerBaner = Util.GetObjectExactMatch(base.gameObject, "ManufacturerBaner");
		this._manufacturerLogo = Util.GetObjectExactMatch(this._manufacturerBaner, "iconLogo");
		this._progressLabel = Util.GetObjectExactMatch(base.gameObject, "ProgressLabel");
		this._rewardLabel = Util.GetObjectExactMatch(base.gameObject, "qtyLabel");
		this._rewardSprite = Util.GetObjectExactMatch(base.gameObject, "sprite");
		this._rewardTexture = Util.GetObjectExactMatch(base.gameObject, "texture");
		this._progressBarFG = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ProgressBar"), "BlueBar");
		this._progressBarGreen = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ProgressBar"), "GreenBar");
		this._progressBarBG = Util.GetObjectExactMatch(Util.GetObjectExactMatch(base.gameObject, "ProgressBar"), "BG");
		this._goalCompleteText = Util.GetObjectExactMatch(base.gameObject, "GoalCompleteText");
		this._goalCompleteLabelGlow = Util.GetObjectExactMatch(base.gameObject, "GoalCompleteLabelGlow");
		this._completeFlag = Util.GetObjectExactMatch(base.gameObject, "CompleteFlag");
		this._topGlow = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
		this._bottomGlow = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
		this._completeBlocker = Util.GetObjectExactMatch(base.gameObject, "CompleteBlocker");
		this._infoButton = Util.GetObjectExactMatch(base.gameObject, "Info_btn");
		NGUITools.SetActive(this._completeBlocker, false);
		NGUITools.SetActive(this._newGoalBaner, false);
		NGUITools.SetActive(this._manufacturerBaner, false);
		NGUITools.SetActive(this._carListView, false);
		NGUITools.SetActive(this._infoButton, false);
		NGUITools.SetActive(this._goalView, true);
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x00062CD8 File Offset: 0x00060ED8
	private void Start()
	{
		if (NGUIMath.CalculateRelativeWidgetBounds(this._goalName.transform).size.y > 2f)
		{
			this._goalName.transform.localScale = new Vector3(28f, 28f, 1f);
			this._goalName.GetComponent<UILabel>().lineWidth = 195;
		}
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x00062D48 File Offset: 0x00060F48
	private void OnDestroy()
	{
		foreach (string text in this._textureNames)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x00062DB4 File Offset: 0x00060FB4
	public void Setup(global::ObjectivesManager.ObjectiveData goalData)
	{
		this._goalData = goalData;
		bool flag = goalData.Objective.IsComplete && goalData.Rewarded;
		this._goalName.GetComponent<UILabel>().text = this._goalData.Name;
		this._description.GetComponent<UILabel>().text = this._goalData.Description;
		this._goalCompleteText.GetComponent<UILabel>().text = "ID_UI_DAILY_GOALS_GOAL_COMPLETE";
		if (!flag)
		{
			int num = ((this._goalData.LastProgressShown <= this._goalData.Objective.Target) ? this._goalData.LastProgressShown : this._goalData.Objective.Target);
			this._progressLabel.GetComponent<UILabel>().text = this._progressLabelIncompleteColor + num.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
		}
		else
		{
			int num = ((this._goalData.Objective.Current <= this._goalData.Objective.Target) ? this._goalData.Objective.Current : this._goalData.Objective.Target);
			this._progressLabel.GetComponent<UILabel>().text = this._progressLabelCompleteColor + num.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
		}
		this.ShowReward();
		if (this._goalData.Objective.IsNew)
		{
			NGUITools.SetActive(this._newGoalBaner, true);
			this._goalData.Objective.IsNew = false;
		}
		else
		{
			NGUITools.SetActive(this._newGoalBaner, false);
		}
		if (this._goalData.Manufacturer != string.Empty)
		{
			NGUITools.SetActive(this._manufacturerBaner, true);
			this._manufacturerLogo.GetComponent<UISprite>().spriteName = this._goalData.GetManufacturerLogoName();
			this._manufacturerLogo.GetComponent<UISprite>().MakePixelPerfect();
			this._manufacturerLogo.transform.localScale *= 0.63f;
			NGUITools.SetActive(this._infoButton, true);
		}
		if (!flag)
		{
			this._progressBarTotalWidth = this._progressBarBG.transform.localScale.x;
			float num2 = (float)this._goalData.LastProgressShown / (float)this._goalData.Objective.Target * this._progressBarTotalWidth + ((this._goalData.LastProgressShown <= 0) ? 0f : 23f);
			this._progressBarFG.transform.localScale = new Vector3(num2, this._progressBarFG.transform.localScale.y, this._progressBarFG.transform.localScale.z);
		}
		else
		{
			NGUITools.SetActive(this._progressBarGreen, true);
			NGUITools.SetActive(this._progressBarFG, false);
			NGUITools.SetActive(this._description, false);
			NGUITools.SetActive(this._goalCompleteText, true);
			NGUITools.SetActive(this._completeFlag, true);
			NGUITools.SetActive(this._completeBlocker, true);
			this._progressBarTotalWidth = this._progressBarBG.transform.localScale.x;
			float num3 = (float)this._goalData.Objective.Current / (float)this._goalData.Objective.Target * this._progressBarTotalWidth;
			this._progressBarGreen.transform.localScale = new Vector3(num3, this._progressBarGreen.transform.localScale.y, this._progressBarGreen.transform.localScale.z);
		}
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x000631A0 File Offset: 0x000613A0
	public void RunProgressBarAnimations()
	{
		if (this._goalData.LastProgressShown != this._goalData.Objective.Current)
		{
			this.AnimateProgressBar();
			this._goalData.UpdateLastProgressShown();
		}
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x000631E0 File Offset: 0x000613E0
	public void RunCompleteAnimations()
	{
		if (this._goalData.Objective.IsComplete)
		{
			base.StartCoroutine("AnimateComplete");
			this._goalData.Rewarded = true;
		}
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x0006321C File Offset: 0x0006141C
	public void ToggleInfoView()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._infoButton, "CloseSprite");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._infoButton, "InfoSprite");
		NGUITools.SetActive(this._goalView, !this._goalView.activeSelf);
		NGUITools.SetActive(this._carListView, !this._carListView.activeSelf);
		bool activeSelf = this._carListView.activeSelf;
		if (activeSelf)
		{
			NGUITools.SetActive(objectExactMatch2, false);
			NGUITools.SetActive(objectExactMatch, true);
			this._manufacturerBaner.transform.localPosition = new Vector3(this._manufacturerBaner.transform.localPosition.x, this._manufacturerBannerListPosition, this._manufacturerBaner.transform.localPosition.z);
			this.BuildCarList();
		}
		else
		{
			NGUITools.SetActive(objectExactMatch2, true);
			NGUITools.SetActive(objectExactMatch, false);
			this._manufacturerBaner.transform.localPosition = new Vector3(this._manufacturerBaner.transform.localPosition.x, this._manufacturerBannerGoalPosition, this._manufacturerBaner.transform.localPosition.z);
		}
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x00063350 File Offset: 0x00061550
	private void ShowReward()
	{
		if (this._goalData.Reward.IsValid)
		{
			this._rewardLabel.GetComponent<UILabel>().text = this._goalData.Reward.Quantity.ToString() + " X";
			string rewardTexture = this._goalData.RewardTexture;
			this._rewardLabel.GetComponent<UILabel>().color = this._goalData.RewardColor;
			TexturePoolManager.Instance.LoadTexture(rewardTexture, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoadComplete));
			this._textureNames.Add(rewardTexture);
		}
		else
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x00063400 File Offset: 0x00061600
	private void BuildCarList()
	{
		if (this.CarListItemPrefab == null)
		{
			global::EB.Debug.LogError("Car List Item Prefab is null. Cannot build car list.", new object[0]);
			return;
		}
		List<CarListItem.CarListItemData> manufacturerCarList = this.GetManufacturerCarList();
		if (manufacturerCarList != null && this._carList.transform.childCount <= 0)
		{
			foreach (CarListItem.CarListItemData carListItemData in manufacturerCarList)
			{
				CarListItem component = NGUITools.AddChild(this._carList, this.CarListItemPrefab).GetComponent<CarListItem>();
				component.GetComponent<UIDragPanelContents>().draggablePanel = this._carList.transform.parent.gameObject.GetComponent<UIDraggablePanel>();
				component.SetCar(carListItemData);
			}
			this._carList.GetComponent<UIGrid>().Reposition();
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x000634F8 File Offset: 0x000616F8
	private List<CarListItem.CarListItemData> GetManufacturerCarList()
	{
		if (this._goalData.Manufacturer != string.Empty && this._usableCars == null)
		{
			this._usableCars = new List<CarListItem.CarListItemData>();
			List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
			string text = this._goalData.Manufacturer.ToLower();
			List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>();
			for (int i = 0; i < Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length; i++)
			{
				List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass((CarClass.CAR_CLASS)i);
				for (int j = 0; j < carDataForClass.Count; j++)
				{
					list.Add(carDataForClass[j]);
				}
			}
			CarDB.CarMetaData car;
			foreach (CarDB.CarMetaData carMetaData in list)
			{
				car = carMetaData;
				if (!car.isHidden || car.isUsed)
				{
					if (car.logoSpriteName.ToLower().Contains(text) || (text == "dodge" && car.logoSpriteName.ToLower().Contains("srt")))
					{
						bool flag = ownedCars.Find((CarManager.CarRecord x) => x.recipe.Name == car.name) != null;
						CarListItem.CarListItemData carListItemData = new CarListItem.CarListItemData(car.name, car.friendlyName, flag);
						this._usableCars.Add(carListItemData);
					}
				}
			}
		}
		return this._usableCars;
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x000636D0 File Offset: 0x000618D0
	private void OnGachaBoxLoadComplete(Texture2D t)
	{
		if (t != null)
		{
			NGUITools.SetActive(this._rewardSprite, false);
			NGUITools.SetActive(this._rewardTexture, true);
			this._rewardTexture.transform.localScale = new Vector3(100f, 100f, 1f);
			this._rewardTexture.transform.localPosition = new Vector3(24f, -22f, -2f);
			this._rewardTexture.GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x0006375C File Offset: 0x0006195C
	private void AnimateProgressBar()
	{
		float num = (float)this._goalData.Objective.Current / (float)this._goalData.Objective.Target * this._progressBarTotalWidth + 23f;
		float num2 = (float)this._goalData.LastProgressShown / (float)this._goalData.Objective.Target * this._progressBarTotalWidth + 23f;
		float num3 = DailyGoalItem.TotalTimeFullBar * ((num - num2) / this._progressBarTotalWidth);
		if (num2 <= 0f)
		{
			num2 = 53f;
		}
		TweenScale tweenScale = this._progressBarFG.AddComponent<TweenScale>();
		tweenScale.from = new Vector3(num2, this._progressBarFG.transform.localScale.y, this._progressBarFG.transform.localScale.z);
		tweenScale.to = new Vector3(num, this._progressBarFG.transform.localScale.y, this._progressBarFG.transform.localScale.z);
		tweenScale.duration = num3;
		tweenScale.delay = 0f;
		tweenScale.enabled = true;
		tweenScale.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener obj)
		{
			if (this._goalData.Objective.IsComplete)
			{
				UILabel component = this._progressLabel.GetComponent<UILabel>();
				string progressLabelCompleteColor = this._progressLabelCompleteColor;
				int num4 = this._goalData.Objective.Current;
				component.text = progressLabelCompleteColor + num4.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
			}
			else
			{
				UILabel component2 = this._progressLabel.GetComponent<UILabel>();
				string progressLabelIncompleteColor = this._progressLabelIncompleteColor;
				int num5 = this._goalData.Objective.Current;
				component2.text = progressLabelIncompleteColor + num5.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
			}
		});
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x000638A4 File Offset: 0x00061AA4
	private IEnumerator AnimateComplete()
	{
		yield return new WaitForSeconds(DailyGoalItem.TotalTimeFullBar);
		if (this._progressLabel.GetComponent<UILabel>().text.Contains(this._progressLabelIncompleteColor))
		{
			this._progressLabel.GetComponent<UILabel>().text = this._progressLabelCompleteColor + this._goalData.Objective.Target.ToString() + "[-] /" + this._goalData.Objective.Target.ToString();
		}
		Hub.Instance.InventoryManager.Sync();
		this._inventorySynced = true;
		this._progressBarTotalWidth = this._progressBarBG.transform.localScale.x;
		float currentProgressXScale = (float)this._goalData.Objective.Current / (float)this._goalData.Objective.Target * this._progressBarTotalWidth;
		this._progressBarGreen.transform.localScale = new Vector3(currentProgressXScale, this._progressBarGreen.transform.localScale.y, this._progressBarGreen.transform.localScale.z);
		NGUITools.SetActive(this._progressBarGreen, true);
		NGUITools.SetActive(this._progressBarFG, false);
		NGUITools.SetActive(this._topGlow, true);
		NGUITools.SetActive(this._bottomGlow, true);
		NGUITools.SetActive(this._goalCompleteText, true);
		NGUITools.SetActive(this._description, false);
		NGUITools.SetActive(this._goalCompleteLabelGlow, true);
		NGUITools.SetActive(this._completeFlag, true);
		base.StartCoroutine(this.AnimateGlows());
		yield return new WaitForFixedUpdate();
		for (int i = 0; i < 4; i++)
		{
			this.GlowText(this._goalCompleteText.GetComponent<UILabel>(), i == 0);
			yield return new WaitForSeconds(0.25f);
		}
		yield break;
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x000638C0 File Offset: 0x00061AC0
	protected void GlowText(UILabel label, bool useOriginal = false)
	{
		float num = 1.7f;
		float num2 = 1f;
		float num3 = 0f;
		float num4 = 0.8f;
		float num5 = 0.3f;
		GameObject gameObject = label.gameObject;
		GameObject bonusFX = gameObject;
		if (!useOriginal)
		{
			bonusFX = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		}
		bonusFX.name = gameObject.name + "GlowClone";
		bonusFX.transform.parent = gameObject.transform.parent;
		bonusFX.transform.localPosition = gameObject.transform.localPosition;
		bonusFX.transform.localScale = gameObject.transform.localScale;
		bonusFX.transform.localRotation = gameObject.transform.localRotation;
		UITweener[] components = bonusFX.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = bonusFX.AddComponent<TweenScale>();
		tweenScale.from = bonusFX.transform.localScale * num;
		tweenScale.to = bonusFX.transform.localScale * num2;
		tweenScale.duration = num5;
		tweenScale.enabled = true;
		tweenScale.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener obj)
		{
			if (!useOriginal)
			{
				global::UnityEngine.Object.Destroy(bonusFX);
			}
		});
		TweenAlpha tweenAlpha = bonusFX.AddComponent<TweenAlpha>();
		tweenAlpha.from = num3;
		tweenAlpha.to = num4;
		tweenAlpha.duration = num5;
		tweenAlpha.enabled = true;
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x00063A9C File Offset: 0x00061C9C
	private IEnumerator AnimateGlows()
	{
		float showRate = 0.1f;
		float hideRate = 0.1f;
		float duration = 0.6f;
		float timer = 0f;
		GameObject topGlow = Util.GetObjectExactMatch(base.gameObject, "TopAnimGlow");
		GameObject bottomGlow = Util.GetObjectExactMatch(base.gameObject, "BottomAnimGlow");
		Color finalColor = topGlow.GetComponent<UISprite>().color;
		topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "AnimatedGlows"), true);
		if (topGlow != null)
		{
			AnimatePosition.Do(topGlow, EZAnimation.ANIM_MODE.By, new Vector3(-90f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		if (bottomGlow != null)
		{
			AnimatePosition.Do(bottomGlow, EZAnimation.ANIM_MODE.By, new Vector3(90f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		while (topGlow.GetComponent<UISprite>().color.a < 1f)
		{
			timer += global::UnityEngine.Time.fixedDeltaTime;
			float newAlpha = topGlow.GetComponent<UISprite>().color.a + showRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSeconds(duration - (timer + 0.1f));
		while (topGlow.GetComponent<UISprite>().color.a > 0f)
		{
			float newAlpha2 = topGlow.GetComponent<UISprite>().color.a - hideRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x04001045 RID: 4165
	public Color RewardTokensColor;

	// Token: 0x04001046 RID: 4166
	public Color RewardHardCurrencyColor;

	// Token: 0x04001047 RID: 4167
	public Color RewardGachaColor;

	// Token: 0x04001048 RID: 4168
	public Color RewardSoftCurrencyColor = Color.white;

	// Token: 0x04001049 RID: 4169
	public GameObject CarListItemPrefab;

	// Token: 0x0400104A RID: 4170
	public static float TotalTimeFullBar = 1f;

	// Token: 0x0400104B RID: 4171
	private GameObject _goalView;

	// Token: 0x0400104C RID: 4172
	private GameObject _carListView;

	// Token: 0x0400104D RID: 4173
	private GameObject _carList;

	// Token: 0x0400104E RID: 4174
	private GameObject _newGoalBaner;

	// Token: 0x0400104F RID: 4175
	private GameObject _description;

	// Token: 0x04001050 RID: 4176
	private GameObject _goalName;

	// Token: 0x04001051 RID: 4177
	private GameObject _manufacturerBaner;

	// Token: 0x04001052 RID: 4178
	private GameObject _manufacturerLogo;

	// Token: 0x04001053 RID: 4179
	private GameObject _progressLabel;

	// Token: 0x04001054 RID: 4180
	private GameObject _progressBarFG;

	// Token: 0x04001055 RID: 4181
	private GameObject _progressBarGreen;

	// Token: 0x04001056 RID: 4182
	private GameObject _progressBarBG;

	// Token: 0x04001057 RID: 4183
	private GameObject _rewardLabel;

	// Token: 0x04001058 RID: 4184
	private GameObject _rewardSprite;

	// Token: 0x04001059 RID: 4185
	private GameObject _rewardTexture;

	// Token: 0x0400105A RID: 4186
	private GameObject _goalCompleteText;

	// Token: 0x0400105B RID: 4187
	private GameObject _goalCompleteLabelGlow;

	// Token: 0x0400105C RID: 4188
	private GameObject _completeFlag;

	// Token: 0x0400105D RID: 4189
	private GameObject _topGlow;

	// Token: 0x0400105E RID: 4190
	private GameObject _bottomGlow;

	// Token: 0x0400105F RID: 4191
	private GameObject _completeBlocker;

	// Token: 0x04001060 RID: 4192
	private GameObject _infoButton;

	// Token: 0x04001061 RID: 4193
	private string _progressLabelIncompleteColor = "[3AB1EA]";

	// Token: 0x04001062 RID: 4194
	private string _progressLabelCompleteColor = "[80BD00]";

	// Token: 0x04001063 RID: 4195
	private List<CarListItem.CarListItemData> _usableCars;

	// Token: 0x04001064 RID: 4196
	private global::ObjectivesManager.ObjectiveData _goalData;

	// Token: 0x04001065 RID: 4197
	private float _progressBarTotalWidth;

	// Token: 0x04001066 RID: 4198
	private bool _inventorySynced;

	// Token: 0x04001067 RID: 4199
	private float _manufacturerBannerListPosition = 124f;

	// Token: 0x04001068 RID: 4200
	private float _manufacturerBannerGoalPosition = 34f;

	// Token: 0x04001069 RID: 4201
	private List<string> _textureNames = new List<string>();
}
