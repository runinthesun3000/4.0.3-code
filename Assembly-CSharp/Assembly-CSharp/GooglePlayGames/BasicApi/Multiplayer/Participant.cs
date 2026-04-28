using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200000B RID: 11
	public class Participant : IComparable<Participant>
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00002474 File Offset: 0x00000674
		internal Participant(string displayName, string participantId, Participant.ParticipantStatus status, Player player, bool connectedToRoom)
		{
			this.mDisplayName = displayName;
			this.mParticipantId = participantId;
			this.mStatus = status;
			this.mPlayer = player;
			this.mIsConnectedToRoom = connectedToRoom;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000024CC File Offset: 0x000006CC
		public string DisplayName
		{
			get
			{
				return this.mDisplayName;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000024D4 File Offset: 0x000006D4
		public string ParticipantId
		{
			get
			{
				return this.mParticipantId;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000024DC File Offset: 0x000006DC
		public Participant.ParticipantStatus Status
		{
			get
			{
				return this.mStatus;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000024E4 File Offset: 0x000006E4
		public Player Player
		{
			get
			{
				return this.mPlayer;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000024EC File Offset: 0x000006EC
		public bool IsConnectedToRoom
		{
			get
			{
				return this.mIsConnectedToRoom;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000024F4 File Offset: 0x000006F4
		public bool IsAutomatch
		{
			get
			{
				return this.mPlayer == null;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002500 File Offset: 0x00000700
		public override string ToString()
		{
			return string.Format("[Participant: '{0}' (id {1}), status={2}, player={3}, connected={4}]", new object[]
			{
				this.mDisplayName,
				this.mParticipantId,
				this.mStatus.ToString(),
				(this.mPlayer != null) ? this.mPlayer.ToString() : "NULL",
				this.mIsConnectedToRoom
			});
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002574 File Offset: 0x00000774
		public int CompareTo(Participant other)
		{
			return this.mParticipantId.CompareTo(other.mParticipantId);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002588 File Offset: 0x00000788
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (object.ReferenceEquals(this, obj))
			{
				return true;
			}
			if (obj.GetType() != typeof(Participant))
			{
				return false;
			}
			Participant participant = (Participant)obj;
			return this.mParticipantId.Equals(participant.mParticipantId);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000025DC File Offset: 0x000007DC
		public override int GetHashCode()
		{
			return (this.mParticipantId == null) ? 0 : this.mParticipantId.GetHashCode();
		}

		// Token: 0x0400001B RID: 27
		private string mDisplayName = string.Empty;

		// Token: 0x0400001C RID: 28
		private string mParticipantId = string.Empty;

		// Token: 0x0400001D RID: 29
		private Participant.ParticipantStatus mStatus = Participant.ParticipantStatus.Unknown;

		// Token: 0x0400001E RID: 30
		private Player mPlayer;

		// Token: 0x0400001F RID: 31
		private bool mIsConnectedToRoom;

		// Token: 0x0200000C RID: 12
		public enum ParticipantStatus
		{
			// Token: 0x04000021 RID: 33
			NotInvitedYet,
			// Token: 0x04000022 RID: 34
			Invited,
			// Token: 0x04000023 RID: 35
			Joined,
			// Token: 0x04000024 RID: 36
			Declined,
			// Token: 0x04000025 RID: 37
			Left,
			// Token: 0x04000026 RID: 38
			Finished,
			// Token: 0x04000027 RID: 39
			Unresponsive,
			// Token: 0x04000028 RID: 40
			Unknown
		}
	}
}
