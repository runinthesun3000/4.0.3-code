using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000A7 RID: 167
	public abstract class TrackInstance
	{
		// Token: 0x06000584 RID: 1412
		public abstract void Update(float frameTime);

		// Token: 0x06000585 RID: 1413 RVA: 0x0001B4CC File Offset: 0x000196CC
		public virtual void SaveState()
		{
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001B4D0 File Offset: 0x000196D0
		public virtual void RestoreState()
		{
		}

		// Token: 0x0400033C RID: 828
		public Track _track;

		// Token: 0x0400033D RID: 829
		public Group _group;

		// Token: 0x0400033E RID: 830
		public Component _parent;

		// Token: 0x0400033F RID: 831
		public GameObject _target;
	}
}
