using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200000D RID: 13
	public class Player
	{
		// Token: 0x06000064 RID: 100 RVA: 0x000025FC File Offset: 0x000007FC
		internal Player(string displayName, string playerId)
		{
			this.mDisplayName = displayName;
			this.mPlayerId = playerId;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002634 File Offset: 0x00000834
		public string DisplayName
		{
			get
			{
				return this.mDisplayName;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000263C File Offset: 0x0000083C
		public string PlayerId
		{
			get
			{
				return this.mPlayerId;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002644 File Offset: 0x00000844
		public override string ToString()
		{
			return string.Format("[Player: '{0}' (id {1})]", this.mDisplayName, this.mPlayerId);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000265C File Offset: 0x0000085C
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
			if (obj.GetType() != typeof(Player))
			{
				return false;
			}
			Player player = (Player)obj;
			return this.mPlayerId == player.mPlayerId;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000026B0 File Offset: 0x000008B0
		public override int GetHashCode()
		{
			return (this.mPlayerId == null) ? 0 : this.mPlayerId.GetHashCode();
		}

		// Token: 0x04000029 RID: 41
		private string mDisplayName = string.Empty;

		// Token: 0x0400002A RID: 42
		private string mPlayerId = string.Empty;
	}
}
