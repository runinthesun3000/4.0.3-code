using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000007 RID: 7
	public class Invitation
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00002264 File Offset: 0x00000464
		internal Invitation(Invitation.InvType invType, string invId, Participant inviter, int variant)
		{
			this.mInvitationType = invType;
			this.mInvitationId = invId;
			this.mInviter = inviter;
			this.mVariant = variant;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000228C File Offset: 0x0000048C
		public Invitation.InvType InvitationType
		{
			get
			{
				return this.mInvitationType;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002294 File Offset: 0x00000494
		public string InvitationId
		{
			get
			{
				return this.mInvitationId;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000229C File Offset: 0x0000049C
		public Participant Inviter
		{
			get
			{
				return this.mInviter;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000022A4 File Offset: 0x000004A4
		public int Variant
		{
			get
			{
				return this.mVariant;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000022AC File Offset: 0x000004AC
		public override string ToString()
		{
			return string.Format("[Invitation: InvitationType={0}, InvitationId={1}, Inviter={2}, Variant={3}]", new object[] { this.InvitationType, this.InvitationId, this.Inviter, this.Variant });
		}

		// Token: 0x04000009 RID: 9
		private Invitation.InvType mInvitationType;

		// Token: 0x0400000A RID: 10
		private string mInvitationId;

		// Token: 0x0400000B RID: 11
		private Participant mInviter;

		// Token: 0x0400000C RID: 12
		private int mVariant;

		// Token: 0x02000008 RID: 8
		public enum InvType
		{
			// Token: 0x0400000E RID: 14
			RealTime,
			// Token: 0x0400000F RID: 15
			TurnBased,
			// Token: 0x04000010 RID: 16
			Unknown
		}
	}
}
