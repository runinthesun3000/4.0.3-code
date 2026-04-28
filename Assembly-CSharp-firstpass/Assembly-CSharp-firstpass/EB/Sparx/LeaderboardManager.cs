using System;

namespace EB.Sparx
{
	// Token: 0x02000160 RID: 352
	public class LeaderboardManager : Manager
	{
		// Token: 0x06000A25 RID: 2597 RVA: 0x0002F754 File Offset: 0x0002D954
		public override void Initialize(Config config)
		{
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0002F768 File Offset: 0x0002D968
		public void ReportScore(int leaderboardId, string platformLeaderboardId, string context, LeaderboardManager.UpdateType update, int score, params string[] info)
		{
			if (base.Hub.State != HubState.Connected)
			{
				if (update != LeaderboardManager.UpdateType.Inc && update != LeaderboardManager.UpdateType.Dec && base.Hub.GameCenterManager != null)
				{
					base.Hub.GameCenterManager.ReportScore(platformLeaderboardId, score);
				}
				return;
			}
			Request request = this._ep.Post("/leaderboards/" + leaderboardId);
			request.AddData("score", score);
			request.AddData("info", info);
			request.AddData("update", update.ToString().ToLower());
			request.AddData("nonce", Nonce.Generate());
			if (!string.IsNullOrEmpty(context))
			{
				request.AddData("context", context);
			}
			this._ep.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					score = Dot.Integer("global.score", result.hashtable, score);
					if (this.Hub.GameCenterManager != null)
					{
						this.Hub.GameCenterManager.ReportScore(platformLeaderboardId, score);
					}
				}
			});
		}

		// Token: 0x04000604 RID: 1540
		private EndPoint _ep;

		// Token: 0x02000161 RID: 353
		public enum UpdateType
		{
			// Token: 0x04000606 RID: 1542
			Set,
			// Token: 0x04000607 RID: 1543
			Max,
			// Token: 0x04000608 RID: 1544
			Min,
			// Token: 0x04000609 RID: 1545
			Inc,
			// Token: 0x0400060A RID: 1546
			Dec
		}
	}
}
