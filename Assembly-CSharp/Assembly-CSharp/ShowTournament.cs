using System;
using EB;

// Token: 0x020001DE RID: 478
public class ShowTournament : PopupShowConditions
{
	// Token: 0x06000BD2 RID: 3026 RVA: 0x00046FD8 File Offset: 0x000451D8
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		TournamentManager.TournamentInfo latest = TournamentManager.Instance.Latest;
		if (latest == null)
		{
			return false;
		}
		int num = latest.ends - Time.Now;
		if (num > 0)
		{
			if (latest.SeenStatus == TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.NOT_SEEN)
			{
				WebViewPopupUI.SetupPopup(ScreenManager.PopupType.TournamentStarted, "ID_UI_TOURNAMENT_IS_LIVE", "ID_UI_CHECK_OUT_THE_STORE", false, string.Empty);
				latest.SeenStatus = TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.SEEN_NEW_TOURNAMENT;
				return true;
			}
		}
		else if (latest.rank != -1 && latest.SeenStatus != TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.SEEN_RESULTS)
		{
			WebViewPopupUI.SetupPopup(ScreenManager.PopupType.TournamentEnded, "ID_UI_TOURNAMENT_ENDED", (!latest.prize) ? "ID_UI_COMMON_OK" : "ID_UI_COLLECT_PRIZE", latest.prize, string.Empty);
			latest.SeenStatus = TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS.SEEN_RESULTS;
			return true;
		}
		base.SkipThisPopup = true;
		return false;
	}
}
