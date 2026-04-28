using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200015D RID: 349
[MenuItem(Path = "Events/Drift Quality Message")]
public class SequenceEvent_DriftQualityMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x06000754 RID: 1876 RVA: 0x0002BE70 File Offset: 0x0002A070
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget driftQualityMessageTarget = new SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget(target as string);
		if (driftQualityMessageTarget.EventName == "OnMessage")
		{
			this.Message.Value = driftQualityMessageTarget;
			return true;
		}
		return false;
	}

	// Token: 0x0400074C RID: 1868
	private const string EVENT_NAME = "OnMessage";

	// Token: 0x0400074D RID: 1869
	[Variable(ExpectedType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x0200015E RID: 350
	public class DriftQualityMessageTarget
	{
		// Token: 0x06000755 RID: 1877 RVA: 0x0002BEB0 File Offset: 0x0002A0B0
		public DriftQualityMessageTarget(string message)
		{
			this._message = message;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0002BED8 File Offset: 0x0002A0D8
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x0400074E RID: 1870
		public string _message = string.Empty;

		// Token: 0x0400074F RID: 1871
		private string _eventName = "OnMessage";
	}
}
