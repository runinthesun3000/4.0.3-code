using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200015F RID: 351
[MenuItem(Path = "Events/Generic Game Event")]
public class SequenceEvent_GenericGameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x06000758 RID: 1880 RVA: 0x0002BF00 File Offset: 0x0002A100
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_GenericGameEvent.GenericGameEventTarget genericGameEventTarget = (SequenceEvent_GenericGameEvent.GenericGameEventTarget)target;
		if (genericGameEventTarget._eventName == this.eventName)
		{
			this.eventObject.Value = genericGameEventTarget;
			return true;
		}
		return false;
	}

	// Token: 0x04000750 RID: 1872
	[Property]
	public string eventName = string.Empty;

	// Token: 0x04000751 RID: 1873
	[Variable(ExpectedType = typeof(SequenceEvent_GenericGameEvent.GenericGameEventTarget), Direction = Direction.Out)]
	public Variable eventObject = Variable.Null;

	// Token: 0x02000160 RID: 352
	public class GenericGameEventTarget
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x0002BF3C File Offset: 0x0002A13C
		public GenericGameEventTarget(string eventName, object eventObject)
		{
			this._eventName = eventName;
			this._eventObject = eventObject;
		}

		// Token: 0x04000752 RID: 1874
		public string _eventName = string.Empty;

		// Token: 0x04000753 RID: 1875
		public object _eventObject;
	}
}
