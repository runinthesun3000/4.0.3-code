using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000013 RID: 19
	public class PlayGamesAchievement : IAchievement
	{
		// Token: 0x06000082 RID: 130 RVA: 0x000028CC File Offset: 0x00000ACC
		internal PlayGamesAchievement()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002900 File Offset: 0x00000B00
		public void ReportProgress(Action<bool> callback)
		{
			PlayGamesPlatform.Instance.ReportProgress(this.mId, this.mPercentComplete, callback);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000291C File Offset: 0x00000B1C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002924 File Offset: 0x00000B24
		public string id
		{
			get
			{
				return this.mId;
			}
			set
			{
				this.mId = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002930 File Offset: 0x00000B30
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002938 File Offset: 0x00000B38
		public double percentCompleted
		{
			get
			{
				return this.mPercentComplete;
			}
			set
			{
				this.mPercentComplete = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002944 File Offset: 0x00000B44
		public bool completed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002948 File Offset: 0x00000B48
		public bool hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000294C File Offset: 0x00000B4C
		public DateTime lastReportedDate
		{
			get
			{
				return this.mLastReportedDate;
			}
		}

		// Token: 0x04000043 RID: 67
		private string mId = string.Empty;

		// Token: 0x04000044 RID: 68
		private double mPercentComplete;

		// Token: 0x04000045 RID: 69
		private DateTime mLastReportedDate = new DateTime(1970, 1, 1, 0, 0, 0, 0);
	}
}
