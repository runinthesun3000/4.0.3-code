using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000002 RID: 2
	public class Achievement
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002118 File Offset: 0x00000318
		public override string ToString()
		{
			return string.Format("[Achievement] id={0}, name={1}, desc={2}, type={3},  revealed={4}, unlocked={5}, steps={6}/{7}", new object[]
			{
				this.Id,
				this.Name,
				this.Description,
				(!this.IsIncremental) ? "STANDARD" : "INCREMENTAL",
				this.IsRevealed,
				this.IsUnlocked,
				this.CurrentSteps,
				this.TotalSteps
			});
		}

		// Token: 0x04000001 RID: 1
		public string Id = string.Empty;

		// Token: 0x04000002 RID: 2
		public bool IsIncremental;

		// Token: 0x04000003 RID: 3
		public bool IsRevealed;

		// Token: 0x04000004 RID: 4
		public bool IsUnlocked;

		// Token: 0x04000005 RID: 5
		public int CurrentSteps;

		// Token: 0x04000006 RID: 6
		public int TotalSteps;

		// Token: 0x04000007 RID: 7
		public string Description = string.Empty;

		// Token: 0x04000008 RID: 8
		public string Name = string.Empty;
	}
}
