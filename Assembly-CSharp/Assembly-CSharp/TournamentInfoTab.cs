using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002EF RID: 751
public class TournamentInfoTab : MonoBehaviour
{
	// Token: 0x06001692 RID: 5778 RVA: 0x0009AC24 File Offset: 0x00098E24
	private void Awake()
	{
		this._latest = TournamentManager.Instance.Latest;
		this._restXp = TournamentManager.Instance.RestXpInfo;
		this._labelTitle = Util.GetObjectExactMatch(base.gameObject, "Label_Title").GetComponent<UILabel>();
		this._labelBonus = Util.GetObjectExactMatch(base.gameObject, "Label_BonusPool").GetComponent<UILabel>();
		this._labelTimer = Util.GetObjectExactMatch(base.gameObject, "Label_Time").GetComponent<UILabel>();
		this._labelPoints = Util.GetObjectExactMatch(base.gameObject, "Label_Points").GetComponent<UILabel>();
		this._bonusPoolHolder = Util.GetObjectExactMatch(base.gameObject, "BonusPoolInfo");
		this._infoBtn = Util.GetObjectExactMatch(base.gameObject, "InfoButton");
		this._tournamentIcon = Util.GetObjectExactMatch(base.gameObject, "Icon_Tournament").GetComponent<UITexture>();
		this._animation = Util.GetObjectExactMatch(base.gameObject, "GlobalHolder").GetComponent<TweenPosition>();
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x0009AD20 File Offset: 0x00098F20
	private void Start()
	{
		this._labelTitle.text = "ID_UI_TOURNAMENT";
		TexturePoolManager.Instance.LoadTexture(this._tournamentTextureName, this, new global::EB.Action<Texture2D>(this.OnTournamentTextureLoaded));
		this._labelPoints.text = "ID_UI_TOURNAMENT_BONUS_POOL";
		UILabel labelPoints = this._labelPoints;
		string text;
		if (this._restXp.Current > 0)
		{
			int num = this._restXp.Current;
			text = num.ToString();
		}
		else
		{
			text = "0";
		}
		labelPoints.text = text;
		if (this._restXp == null || !this._restXp.Active)
		{
			NGUITools.SetActive(this._bonusPoolHolder, false);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "BG");
			objectExactMatch.transform.localScale = new Vector3(objectExactMatch.transform.localScale.x, 103f, objectExactMatch.transform.localScale.z);
			this._infoBtn.transform.localPosition = new Vector3(this._infoBtn.transform.localPosition.x, -87f, this._infoBtn.transform.localPosition.z);
		}
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x0009AE64 File Offset: 0x00099064
	private void Update()
	{
		this.UpdateTimeRemaining();
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x0009AE6C File Offset: 0x0009906C
	private void UpdateTimeRemaining()
	{
		if (this._latest == null)
		{
			return;
		}
		int num = this.TimeLeft();
		int num2 = num / this._secondsInDay;
		if (num <= 0)
		{
			num = 0;
			num2 = 0;
		}
		string text = Localizer.FormatTime(num % this._secondsInDay, true);
		UIUtils.SetLabelContents(base.gameObject, "Label_Time", Localizer.Format("ID_UI_RACEWARS_INFO_TIME_LEFT", new object[] { num2, text }));
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x0009AEDC File Offset: 0x000990DC
	private int TimeLeft()
	{
		if (this._latest == null)
		{
			return 0;
		}
		return this._latest.ends - global::EB.Time.Now;
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x0009AEFC File Offset: 0x000990FC
	public void DisplayTournamentInfo(RaceDB.RaceData selectedRace)
	{
		if (selectedRace != null && this._latest != null && this._latest.IsActive() && TutorialManager.Instance.IsTutorialCompleted())
		{
			if (this._latest.IsRaceIncluded(selectedRace.raceMode, selectedRace.RaceType) && !this._latest.isTestTrackEvent)
			{
				if (!this._isTabOpen)
				{
					Coroutines.Run(this.AnimateTournamentTab());
				}
			}
			else if (this._isTabOpen)
			{
				Coroutines.Run(this.AnimateTournamentTab());
			}
		}
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x0009AF98 File Offset: 0x00099198
	public IEnumerator AnimateTournamentTab()
	{
		if (this._animation == null || this._isAnimating)
		{
			yield break;
		}
		this._isAnimating = true;
		this._isTabOpen = !this._isTabOpen;
		this._animation.Play(this._isTabOpen);
		yield return new WaitForSeconds(this._animation.duration);
		this._isAnimating = false;
		yield break;
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x0009AFB4 File Offset: 0x000991B4
	public void OnInfoClicked()
	{
		ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, false);
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x0009AFC0 File Offset: 0x000991C0
	private void OnTournamentTextureLoaded(Texture2D texture)
	{
		if (texture != null && this._tournamentIcon != null)
		{
			this._tournamentIcon.mainTexture = texture;
			this._tournamentIcon.MakePixelPerfect();
		}
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x0009B004 File Offset: 0x00099204
	public void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._tournamentTextureName);
	}

	// Token: 0x040016FE RID: 5886
	private TournamentManager.TournamentInfo _latest;

	// Token: 0x040016FF RID: 5887
	private TournamentManager.RestXp _restXp;

	// Token: 0x04001700 RID: 5888
	private UILabel _labelTitle;

	// Token: 0x04001701 RID: 5889
	private UILabel _labelTimer;

	// Token: 0x04001702 RID: 5890
	private UILabel _labelBonus;

	// Token: 0x04001703 RID: 5891
	private UILabel _labelPoints;

	// Token: 0x04001704 RID: 5892
	private GameObject _bonusPoolHolder;

	// Token: 0x04001705 RID: 5893
	private GameObject _infoBtn;

	// Token: 0x04001706 RID: 5894
	private TweenPosition _animation;

	// Token: 0x04001707 RID: 5895
	private bool _isAnimating;

	// Token: 0x04001708 RID: 5896
	private UITexture _tournamentIcon;

	// Token: 0x04001709 RID: 5897
	private string _tournamentTextureName = "ui_misc/tournament_icon";

	// Token: 0x0400170A RID: 5898
	private int _secondsInDay = 86400;

	// Token: 0x0400170B RID: 5899
	private bool _isTabOpen;
}
