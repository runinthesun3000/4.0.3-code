using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002BF RID: 703
public class PinkSlipUI : PopupScript
{
	// Token: 0x0600146D RID: 5229 RVA: 0x00084D54 File Offset: 0x00082F54
	protected override void OnStart()
	{
		base.OnStart();
		this._timeLabel = Util.GetObjectExactMatch(base.gameObject, "LabelTime").GetComponent<UILabel>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnNo;
		}
		this._raceId = PinkSlipUI.GetNextPinkSlipRaceId();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceDB.GetRaceDB(this._raceId).AiCarPrefabName);
		int num = CarStatsDisplayHelper.Instance.GetPI(carMetaData.name, string.Empty, carMetaData.hash);
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(this._raceId);
		if (raceDB.AiCarType == RaceDB.CAR_TYPE.PINK_SLIP_MATCHED)
		{
			this._playerQuarterMileTime = Profile.Instance.Recipe.quartermile;
			int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
			this._bossRecipe = CarDB.GetRecipeForQuarterMile(RaceDB.GetRaceDB(this._raceId).AiCarPrefabName, this._playerQuarterMileTime - 0.5f, this._playerQuarterMileTime - 0.3f, this._playerQuarterMileTime - 0.7f, pifromRecipe + 1);
			num = CarStatsDisplayHelper.Instance.GetPIFromRecipe(this._bossRecipe);
		}
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_PINK_SLIP_CLASS_" + ((int)RaceDB.GetClass(Profile.Instance.CurrentMapId)).ToString(), new object[] { Hub.Instance.LoginManager.LocalUser.Name });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelCarName", carMetaData.friendlyName);
			UIUtils.SetLabelContents(base.gameObject, "PI", num.ToString());
			string text2 = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
		this._raceClass = RaceDB.GetClass(this._raceId);
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x00084F98 File Offset: 0x00083198
	protected override void OnUpdate()
	{
		int num = Profile.Instance.GetBossPinkSlipExpiryTime(this._raceClass) - global::EB.Time.Now;
		if (num < 0)
		{
			num = 0;
		}
		string text = Localizer.FormatTime(num, true);
		this._timeLabel.text = text;
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x00084FDC File Offset: 0x000831DC
	private void OnYes(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPinkSlipOkHit", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x0008500C File Offset: 0x0008320C
	private void OnNo(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPinkSlipCancelHit", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x0008503C File Offset: 0x0008323C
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
		}
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x00085080 File Offset: 0x00083280
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnNo(null);
		}
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x00085094 File Offset: 0x00083294
	protected override void OnClose()
	{
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			MapManager.Class @class = MapManager.GetClass(this._raceId);
			if (!Profile.Instance.IsRaceWon(this._raceId) && global::EB.Time.Now < Profile.Instance.GetBossPinkSlipExpiryTime(@class) && !MapManager.Instance.IsMapIDEnabled(this._raceId))
			{
				MapDBObject.MapInfo currentMapInfo = MapUI.Instance.CurrentMapInfo;
				MapManager.Instance.EnableMapID(this._raceId, true);
				MapManager.Instance.ShowOnMap(this._raceId);
				MapIcon componentInChildren = MapManager.Instance.FindChild(this._raceId).GetComponentInChildren<MapIcon>();
				componentInChildren.Initialize();
				MapUI.Instance.GetCurrentRace(currentMapInfo, null);
			}
		}
		base.OnClose();
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x0008515C File Offset: 0x0008335C
	public static string GetNextPinkSlipRaceId()
	{
		string text = string.Empty;
		if (Profile.Instance != null && TutorialManager.Instance != null)
		{
			if (Profile.Instance.IsRaceWon("a_story_09"))
			{
				text = "a_boss_pink_slip_02";
			}
			else if (Profile.Instance.IsRaceWon("b_story_09"))
			{
				text = "a_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("c_story_09"))
			{
				text = "b_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("d_story_09"))
			{
				text = "c_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("e_story_09"))
			{
				text = "d_boss_pink_slip_01";
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			global::EB.Debug.LogWarning("Next Pink Slip RaceID is not defined.", new object[0]);
		}
		return text;
	}

	// Token: 0x04001452 RID: 5202
	private UILabel _timeLabel;

	// Token: 0x04001453 RID: 5203
	private MapManager.Class _raceClass;

	// Token: 0x04001454 RID: 5204
	private string _raceId;

	// Token: 0x04001455 RID: 5205
	private CarDB.Recipe _bossRecipe;

	// Token: 0x04001456 RID: 5206
	private float _playerQuarterMileTime;
}
