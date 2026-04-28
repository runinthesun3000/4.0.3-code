using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000016 RID: 22
	public class PlayGamesScore : IScore
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00003170 File Offset: 0x00001370
		public void ReportScore(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.ReportScore(this.mValue, this.mLbId, callback);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000318C File Offset: 0x0000138C
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00003194 File Offset: 0x00001394
		public string leaderboardID
		{
			get
			{
				return this.mLbId;
			}
			set
			{
				this.mLbId = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000031A0 File Offset: 0x000013A0
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000031A8 File Offset: 0x000013A8
		public long value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000031B4 File Offset: 0x000013B4
		public DateTime date
		{
			get
			{
				return new DateTime(1970, 1, 1, 0, 0, 0);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000031C8 File Offset: 0x000013C8
		public string formattedValue
		{
			get
			{
				return this.mValue.ToString();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000031D8 File Offset: 0x000013D8
		public string userID
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000031E0 File Offset: 0x000013E0
		public int rank
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0400004C RID: 76
		private string mLbId;

		// Token: 0x0400004D RID: 77
		private long mValue;
	}
}
