using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001A2 RID: 418
	public class MasterServerGame
	{
		// Token: 0x06000C97 RID: 3223 RVA: 0x00036948 File Offset: 0x00034B48
		public MasterServerGame(object data)
		{
			this.Id = Dot.Long("id", data, 0L);
			this.PlayerCount = Dot.Integer("player_count", data, 0);
			this.MaxPlayers = Dot.Integer("max_players", data, 0);
			this.Attributes = Dot.Object("attributes", data, new Hashtable());
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x000369A8 File Offset: 0x00034BA8
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x000369B0 File Offset: 0x00034BB0
		public long Id { get; private set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x000369BC File Offset: 0x00034BBC
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x000369C4 File Offset: 0x00034BC4
		public int PlayerCount { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x000369D0 File Offset: 0x00034BD0
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x000369D8 File Offset: 0x00034BD8
		public int MaxPlayers { get; private set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x000369E4 File Offset: 0x00034BE4
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x000369EC File Offset: 0x00034BEC
		public Hashtable Attributes { get; private set; }

		// Token: 0x06000CA0 RID: 3232 RVA: 0x000369F8 File Offset: 0x00034BF8
		public override string ToString()
		{
			return Debug.Format("[MasterServerGame: Id={0}, PlayerCount={1}, MaxPlayers={2}, Attributes={3}]", new object[] { this.Id, this.PlayerCount, this.MaxPlayers, this.Attributes });
		}
	}
}
