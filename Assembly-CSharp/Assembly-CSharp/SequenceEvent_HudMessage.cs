using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000161 RID: 353
[MenuItem(Path = "Events/Hud Message")]
public class SequenceEvent_HudMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x0600075B RID: 1883 RVA: 0x0002BF74 File Offset: 0x0002A174
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_HudMessage.HudMessageSETarget hudMessageSETarget = (SequenceEvent_HudMessage.HudMessageSETarget)target;
		if (hudMessageSETarget.EventName == "OnHudMessage")
		{
			this.Message.Value = hudMessageSETarget;
			return true;
		}
		return false;
	}

	// Token: 0x04000754 RID: 1876
	private const string EVENT_NAME = "OnHudMessage";

	// Token: 0x04000755 RID: 1877
	[Variable(ExpectedType = typeof(SequenceEvent_HudMessage.HudMessageSETarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x02000162 RID: 354
	public class HudMessageSETarget
	{
		// Token: 0x0600075C RID: 1884 RVA: 0x0002BFAC File Offset: 0x0002A1AC
		public HudMessageSETarget(string message, Color color, float duration)
		{
			this._message = message;
			this._color = color;
			this._duration = duration;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0002C000 File Offset: 0x0002A200
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x04000756 RID: 1878
		public string _message = string.Empty;

		// Token: 0x04000757 RID: 1879
		public Color _color = Color.white;

		// Token: 0x04000758 RID: 1880
		public float _duration = 1f;

		// Token: 0x04000759 RID: 1881
		private string _eventName = "OnHudMessage";
	}
}
