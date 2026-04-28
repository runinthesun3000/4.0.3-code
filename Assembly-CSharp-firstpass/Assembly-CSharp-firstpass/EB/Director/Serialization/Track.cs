using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020000B9 RID: 185
	[Serializable]
	public class Track
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001D5D8 File Offset: 0x0001B7D8
		public string name
		{
			get
			{
				return this.type.ToString();
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		public void Add(KeyFrame kf)
		{
			this.frames.RemoveAll((KeyFrame kf1) => kf1.frame == kf.frame);
			this.frames.Add(kf);
			this.Sort();
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001D638 File Offset: 0x0001B838
		public void Rmv(KeyFrame kf)
		{
			this.frames.Remove(kf);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001D648 File Offset: 0x0001B848
		public void Sort()
		{
			this.frames.Sort((KeyFrame kf1, KeyFrame fk2) => kf1.frame - fk2.frame);
		}

		// Token: 0x0400036B RID: 875
		public bool restoreState = true;

		// Token: 0x0400036C RID: 876
		public TrackType type;

		// Token: 0x0400036D RID: 877
		public SpaceType space;

		// Token: 0x0400036E RID: 878
		public List<KeyFrame> frames = new List<KeyFrame>();

		// Token: 0x0400036F RID: 879
		public string target = string.Empty;
	}
}
