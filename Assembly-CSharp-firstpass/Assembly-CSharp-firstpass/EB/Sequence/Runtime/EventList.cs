using System;
using System.Collections;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200010A RID: 266
	public class EventList : ArrayList
	{
		// Token: 0x060007AF RID: 1967 RVA: 0x00025FF0 File Offset: 0x000241F0
		public void Add(Event e)
		{
			this._dirty = true;
			base.Add(e);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00026004 File Offset: 0x00024204
		public void Remove(Event e)
		{
			base.Remove(e);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00026010 File Offset: 0x00024210
		public void Check()
		{
			if (this._dirty)
			{
				this._dirty = false;
				base.Sort(EventList._compare);
			}
		}

		// Token: 0x040004CF RID: 1231
		private bool _dirty;

		// Token: 0x040004D0 RID: 1232
		private static EventList.EventCompare _compare = new EventList.EventCompare();

		// Token: 0x0200010B RID: 267
		private class EventCompare : IComparer
		{
			// Token: 0x060007B3 RID: 1971 RVA: 0x00026038 File Offset: 0x00024238
			public int Compare(object e1, object e2)
			{
				return ((Event)e2).Priority - ((Event)e1).Priority;
			}
		}
	}
}
