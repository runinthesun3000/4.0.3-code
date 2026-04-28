using System;
using EB;
using EB.TestFlight;
using UnityEngine;

// Token: 0x020001B2 RID: 434
public class TestFlightPlugin : MonoBehaviour
{
	// Token: 0x06000D42 RID: 3394 RVA: 0x000379B0 File Offset: 0x00035BB0
	private void Start()
	{
		if (!string.IsNullOrEmpty(this.ApiToken) && global::EB.Version.GetVersion() != "1.0.0")
		{
			Plugin.SetUDID();
			Plugin.TakeOff(this.ApiToken);
			Application.RegisterLogCallbackThreaded(new Application.LogCallback(this.Logger));
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x00037A10 File Offset: 0x00035C10
	private void Logger(string stack, string message, LogType type)
	{
		switch (type)
		{
		case LogType.Error:
			Plugin.Log("E: " + message + "\n" + stack);
			break;
		case LogType.Assert:
			Plugin.Log("A: " + message + "\n" + stack);
			break;
		case LogType.Warning:
			Plugin.Log("W: " + message + "\n" + stack);
			break;
		case LogType.Log:
			Plugin.Log("I: " + message + "\n" + stack);
			break;
		case LogType.Exception:
			Plugin.Log("EX: " + message + "\n" + stack);
			break;
		}
	}

	// Token: 0x0400076C RID: 1900
	public string ApiToken = string.Empty;
}
