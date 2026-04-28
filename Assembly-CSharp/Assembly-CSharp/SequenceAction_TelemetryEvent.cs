using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000106 RID: 262
[MenuItem(Path = "Actions/Telemetry Event")]
public class SequenceAction_TelemetryEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x06000665 RID: 1637 RVA: 0x00027510 File Offset: 0x00025710
	[Entry]
	public void Record()
	{
		string text = this.name;
		if (!string.IsNullOrEmpty(this.category))
		{
			text = this.category + "/" + this.name;
		}
		Telemetry.Event(text, this.value, null);
		if (this.flush)
		{
			Telemetry.Flush();
		}
	}

	// Token: 0x040005F9 RID: 1529
	[Property]
	public string name = string.Empty;

	// Token: 0x040005FA RID: 1530
	[Property]
	public string category = "tut";

	// Token: 0x040005FB RID: 1531
	[Property]
	public int value = 1;

	// Token: 0x040005FC RID: 1532
	[Property]
	public bool flush = true;
}
