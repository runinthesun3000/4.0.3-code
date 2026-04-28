using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200015B RID: 347
[MenuItem(Path = "Events/Drift Lights Message")]
public class SequenceEvent_DriftLightsMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x06000750 RID: 1872 RVA: 0x0002BDEC File Offset: 0x00029FEC
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget driftLightsMessageTarget = new SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget(target as string);
		if (driftLightsMessageTarget.EventName == "OnMessage")
		{
			this.Message.Value = driftLightsMessageTarget;
			return true;
		}
		return false;
	}

	// Token: 0x04000748 RID: 1864
	private const string EVENT_NAME = "OnMessage";

	// Token: 0x04000749 RID: 1865
	[Variable(ExpectedType = typeof(SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x0200015C RID: 348
	public class DriftLightsMessageTarget
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x0002BE2C File Offset: 0x0002A02C
		public DriftLightsMessageTarget(string message)
		{
			this._message = message;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0002BE54 File Offset: 0x0002A054
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x0400074A RID: 1866
		public string _message = string.Empty;

		// Token: 0x0400074B RID: 1867
		private string _eventName = "OnMessage";
	}
}
