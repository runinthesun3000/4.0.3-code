using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000009 RID: 9
	public class MatchOutcome
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002324 File Offset: 0x00000524
		public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result, int placement)
		{
			if (!this.mParticipantIds.Contains(participantId))
			{
				this.mParticipantIds.Add(participantId);
			}
			this.mPlacements[participantId] = placement;
			this.mResults[participantId] = result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002368 File Offset: 0x00000568
		public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result)
		{
			this.SetParticipantResult(participantId, result, -1);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002374 File Offset: 0x00000574
		public void SetParticipantResult(string participantId, int placement)
		{
			this.SetParticipantResult(participantId, MatchOutcome.ParticipantResult.Unset, placement);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002380 File Offset: 0x00000580
		public List<string> ParticipantIds
		{
			get
			{
				return this.mParticipantIds;
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002388 File Offset: 0x00000588
		public MatchOutcome.ParticipantResult GetResultFor(string participantId)
		{
			return (!this.mResults.ContainsKey(participantId)) ? MatchOutcome.ParticipantResult.Unset : this.mResults[participantId];
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000023B0 File Offset: 0x000005B0
		public int GetPlacementFor(string participantId)
		{
			return (!this.mPlacements.ContainsKey(participantId)) ? (-1) : this.mPlacements[participantId];
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000023D8 File Offset: 0x000005D8
		public override string ToString()
		{
			string text = "[MatchOutcome";
			foreach (string text2 in this.mParticipantIds)
			{
				text += string.Format(" {0}->({1},{2})", text2, this.GetResultFor(text2), this.GetPlacementFor(text2));
			}
			return text + "]";
		}

		// Token: 0x04000011 RID: 17
		public const int PlacementUnset = -1;

		// Token: 0x04000012 RID: 18
		private List<string> mParticipantIds = new List<string>();

		// Token: 0x04000013 RID: 19
		private Dictionary<string, int> mPlacements = new Dictionary<string, int>();

		// Token: 0x04000014 RID: 20
		private Dictionary<string, MatchOutcome.ParticipantResult> mResults = new Dictionary<string, MatchOutcome.ParticipantResult>();

		// Token: 0x0200000A RID: 10
		public enum ParticipantResult
		{
			// Token: 0x04000016 RID: 22
			Unset = -1,
			// Token: 0x04000017 RID: 23
			None,
			// Token: 0x04000018 RID: 24
			Win,
			// Token: 0x04000019 RID: 25
			Loss,
			// Token: 0x0400001A RID: 26
			Tie
		}
	}
}
