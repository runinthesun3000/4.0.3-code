using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020000BA RID: 186
	[Serializable]
	public class Group
	{
		// Token: 0x04000371 RID: 881
		public int id = -1;

		// Token: 0x04000372 RID: 882
		public string name = string.Empty;

		// Token: 0x04000373 RID: 883
		public string targetName = string.Empty;

		// Token: 0x04000374 RID: 884
		public GroupType type;

		// Token: 0x04000375 RID: 885
		public List<Track> tracks = new List<Track>();
	}
}
