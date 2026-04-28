using System;
using System.Collections;
using UnityEngine;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200010C RID: 268
	public abstract class Event : Operation
	{
		// Token: 0x060007B6 RID: 1974 RVA: 0x0002607C File Offset: 0x0002427C
		public virtual bool CheckActivate(GameObject instigator, object target)
		{
			return true;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00026080 File Offset: 0x00024280
		public override bool Update()
		{
			this.Out.Invoke();
			return false;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00026090 File Offset: 0x00024290
		public override void Init()
		{
			base.Init();
			EventList eventList = (EventList)Event._active[base.GetType()];
			if (eventList == null)
			{
				eventList = new EventList();
				Event._active[base.GetType()] = eventList;
			}
			eventList.Add(this);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x000260E0 File Offset: 0x000242E0
		public override void Dispose()
		{
			EventList eventList = (EventList)Event._active[base.GetType()];
			eventList.Remove(this);
			base.Dispose();
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00026110 File Offset: 0x00024310
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EventList eventList = (EventList)Event._active[eventType];
			if (eventList == null)
			{
				return;
			}
			eventList.Check();
			foreach (object obj in eventList)
			{
				Event @event = (Event)obj;
				if (@event.CheckActivate(instigator, target))
				{
					@event.Activate();
					if (!@event.AllowPropagation)
					{
						break;
					}
				}
			}
		}

		// Token: 0x040004D1 RID: 1233
		private static Hashtable _active = new Hashtable();

		// Token: 0x040004D2 RID: 1234
		[Property]
		public int Priority;

		// Token: 0x040004D3 RID: 1235
		[Property]
		public bool AllowPropagation = true;

		// Token: 0x040004D4 RID: 1236
		[Trigger]
		public Trigger Out = new Trigger();
	}
}
