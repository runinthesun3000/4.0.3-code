using System;
using System.Collections.Generic;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200000F RID: 15
	public class TurnBasedMatch
	{
		// Token: 0x06000070 RID: 112 RVA: 0x000026D0 File Offset: 0x000008D0
		internal TurnBasedMatch(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, int availableAutomatchSlots, string pendingParticipantId, TurnBasedMatch.MatchTurnStatus turnStatus, TurnBasedMatch.MatchStatus matchStatus, int variant)
		{
			this.mMatchId = matchId;
			this.mData = data;
			this.mCanRematch = canRematch;
			this.mSelfParticipantId = selfParticipantId;
			this.mParticipants = participants;
			this.mParticipants.Sort();
			this.mAvailableAutomatchSlots = availableAutomatchSlots;
			this.mPendingParticipantId = pendingParticipantId;
			this.mTurnStatus = turnStatus;
			this.mMatchStatus = matchStatus;
			this.mVariant = variant;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000071 RID: 113 RVA: 0x0000273C File Offset: 0x0000093C
		public string MatchId
		{
			get
			{
				return this.mMatchId;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002744 File Offset: 0x00000944
		public byte[] Data
		{
			get
			{
				return this.mData;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000274C File Offset: 0x0000094C
		public bool CanRematch
		{
			get
			{
				return this.mCanRematch;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002754 File Offset: 0x00000954
		public string SelfParticipantId
		{
			get
			{
				return this.mSelfParticipantId;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000275C File Offset: 0x0000095C
		public Participant Self
		{
			get
			{
				return this.GetParticipant(this.mSelfParticipantId);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000276C File Offset: 0x0000096C
		public Participant GetParticipant(string participantId)
		{
			foreach (Participant participant in this.mParticipants)
			{
				if (participant.ParticipantId.Equals(participantId))
				{
					return participant;
				}
			}
			Logger.w("Participant not found in turn-based match: " + participantId);
			return null;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000027F8 File Offset: 0x000009F8
		public List<Participant> Participants
		{
			get
			{
				return this.mParticipants;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002800 File Offset: 0x00000A00
		public string PendingParticipantId
		{
			get
			{
				return this.mPendingParticipantId;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002808 File Offset: 0x00000A08
		public Participant PendingParticipant
		{
			get
			{
				return (this.mPendingParticipantId != null) ? this.GetParticipant(this.mPendingParticipantId) : null;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002828 File Offset: 0x00000A28
		public TurnBasedMatch.MatchTurnStatus TurnStatus
		{
			get
			{
				return this.mTurnStatus;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002830 File Offset: 0x00000A30
		public TurnBasedMatch.MatchStatus Status
		{
			get
			{
				return this.mMatchStatus;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002838 File Offset: 0x00000A38
		public int Variant
		{
			get
			{
				return this.mVariant;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00002840 File Offset: 0x00000A40
		public int AvailableAutomatchSlots
		{
			get
			{
				return this.mAvailableAutomatchSlots;
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002848 File Offset: 0x00000A48
		public override string ToString()
		{
			return string.Format("[TurnBasedMatch: mMatchId={0}, mData={1}, mCanRematch={2}, mSelfParticipantId={3}, mParticipants={4}, mPendingParticipantId={5}, mTurnStatus={6}, mMatchStatus={7}, mVariant={8}]", new object[] { this.mMatchId, this.mData, this.mCanRematch, this.mSelfParticipantId, this.mParticipants, this.mPendingParticipantId, this.mTurnStatus, this.mMatchStatus, this.mVariant });
		}

		// Token: 0x0400002B RID: 43
		private string mMatchId;

		// Token: 0x0400002C RID: 44
		private byte[] mData;

		// Token: 0x0400002D RID: 45
		private bool mCanRematch;

		// Token: 0x0400002E RID: 46
		private int mAvailableAutomatchSlots;

		// Token: 0x0400002F RID: 47
		private string mSelfParticipantId;

		// Token: 0x04000030 RID: 48
		private List<Participant> mParticipants;

		// Token: 0x04000031 RID: 49
		private string mPendingParticipantId;

		// Token: 0x04000032 RID: 50
		private TurnBasedMatch.MatchTurnStatus mTurnStatus;

		// Token: 0x04000033 RID: 51
		private TurnBasedMatch.MatchStatus mMatchStatus;

		// Token: 0x04000034 RID: 52
		private int mVariant;

		// Token: 0x02000010 RID: 16
		public enum MatchStatus
		{
			// Token: 0x04000036 RID: 54
			Active,
			// Token: 0x04000037 RID: 55
			AutoMatching,
			// Token: 0x04000038 RID: 56
			Cancelled,
			// Token: 0x04000039 RID: 57
			Complete,
			// Token: 0x0400003A RID: 58
			Expired,
			// Token: 0x0400003B RID: 59
			Unknown,
			// Token: 0x0400003C RID: 60
			Deleted
		}

		// Token: 0x02000011 RID: 17
		public enum MatchTurnStatus
		{
			// Token: 0x0400003E RID: 62
			Complete,
			// Token: 0x0400003F RID: 63
			Invited,
			// Token: 0x04000040 RID: 64
			MyTurn,
			// Token: 0x04000041 RID: 65
			TheirTurn,
			// Token: 0x04000042 RID: 66
			Unknown
		}
	}
}
