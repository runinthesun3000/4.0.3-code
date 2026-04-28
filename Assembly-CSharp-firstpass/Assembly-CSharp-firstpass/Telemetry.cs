using System;
using System.Collections;
using EB.Sparx;

// Token: 0x0200018A RID: 394
public static class Telemetry
{
	// Token: 0x1700016E RID: 366
	// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0003350C File Offset: 0x0003170C
	public static int UserLevel
	{
		set
		{
			TelemetryManager.UserLevel = value;
		}
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x00033514 File Offset: 0x00031714
	public static void Event(string name, int value = 1, object eventData = null)
	{
		if (eventData != null)
		{
			Hashtable hashtable = eventData as Hashtable;
			if (hashtable != null)
			{
				string memberType = Telemetry.GetMemberType();
				if (!string.IsNullOrEmpty(memberType))
				{
					hashtable["memberType"] = memberType;
				}
			}
		}
		TelemetryManager.Event(name, value, eventData);
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x0003355C File Offset: 0x0003175C
	public static void Flush()
	{
		if (Hub.Instance != null)
		{
			Hub.Instance.TelemetryManager.Flush();
		}
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00033580 File Offset: 0x00031780
	private static string GetMemberType()
	{
		string text = null;
		if (TelemetryManager.getPremiumAccountType != null)
		{
			text = TelemetryManager.getPremiumAccountType();
		}
		return text;
	}
}
