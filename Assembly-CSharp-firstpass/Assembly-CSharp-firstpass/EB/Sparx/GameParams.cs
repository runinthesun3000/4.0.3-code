using System;

namespace EB.Sparx
{
	// Token: 0x02000195 RID: 405
	public class GameParams
	{
		// Token: 0x06000C19 RID: 3097 RVA: 0x000352CC File Offset: 0x000334CC
		public GameParams(object obj)
		{
			this.ConnId = (uint)Dot.Long("connId", obj, 0L);
			this.GameId = Dot.Long("gameId", obj, 0L);
			this.Url = Dot.String("url", obj, string.Empty);
		}

		// Token: 0x040006DD RID: 1757
		public uint ConnId;

		// Token: 0x040006DE RID: 1758
		public long GameId;

		// Token: 0x040006DF RID: 1759
		public string Url;

		// Token: 0x040006E0 RID: 1760
		public GameListener Listener;
	}
}
