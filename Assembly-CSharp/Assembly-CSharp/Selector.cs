using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020000A3 RID: 163
public class Selector : MonoBehaviour
{
	// Token: 0x06000521 RID: 1313 RVA: 0x0002051C File Offset: 0x0001E71C
	private void Awake()
	{
		foreach (object obj in Enum.GetValues(typeof(Language)))
		{
			Language language = (Language)((int)obj);
			if (language != Language.Unknown)
			{
				this.languages.Add(language.ToString());
				this.languageValues.Add(language);
			}
			else
			{
				this.languages.Add("Auto");
				this.languageValues.Add(language);
			}
		}
		Setup.NoStats = true;
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x000205DC File Offset: 0x0001E7DC
	private void Update()
	{
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x000205E0 File Offset: 0x0001E7E0
	private int IntField(int value, params GUILayoutOption[] options)
	{
		string text = GUILayout.TextField(value.ToString(), options);
		int num;
		if (int.TryParse(text, out num))
		{
			return num;
		}
		return value;
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x0002060C File Offset: 0x0001E80C
	private void OnGUI()
	{
		float num = (float)Screen.width / 1.5f;
		int num2 = Screen.height / 7;
		GUILayout.BeginArea(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height));
		GUILayout.BeginVertical(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		int num3 = 5;
		if (GUILayout.Button("Prod", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			Setup.ApiEndPoint = "https://ff6.sparxcdn.net";
			Application.LoadLevel("1_boot");
		}
		if (GUILayout.Button("Staging", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			Setup.ApiEndPoint = "https://api-staging.fast.sparx.io";
			Application.LoadLevel("1_boot");
		}
		if (GUILayout.Button("Development", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			Setup.ApiEndPoint = "https://api-dev.fast.sparx.io";
			Application.LoadLevel("1_boot");
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		foreach (string text in this.localIps)
		{
			if (GUILayout.Button(text, new GUILayoutOption[]
			{
				GUILayout.Width(num / (float)this.localIps.Length),
				GUILayout.Height((float)num2)
			}))
			{
				Setup.ApiEndPoint = "https://" + text;
				Application.LoadLevel("1_boot");
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		int num4 = 7;
		if (GUILayout.Button("New UDID", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			DebugMenu.DeletePlayerPrefs();
			string text2 = Device.NewUniqueIdentifier();
			PlayerPrefs.Save();
			global::EB.Debug.Log("udid: " + text2, new object[0]);
		}
		if (GUILayout.Button("Set All Tutorials\nCompleted", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			DebugSettings.SkipTutorials = true;
		}
		if (GUILayout.Button("Unlock All", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			DebugSettings.UnlockAll = true;
		}
		if (GUILayout.Button("Rainbow", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			Localizer.ShowStatuses = true;
		}
		if (GUILayout.Button("Show IDs", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			Localizer.ShowStringIds = true;
		}
		if (GUILayout.Button("WebView", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, true);
		}
		if (GUILayout.Button("Show TrialPay", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num4),
			GUILayout.Height((float)num2)
		}))
		{
			GarageUI.debugForceShowTrialPay = true;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		this._language = GUILayout.SelectionGrid(this._language, this.languages.ToArray(), 6, new GUILayoutOption[]
		{
			GUILayout.Height((float)(num2 * 2)),
			GUILayout.Width(num)
		});
		Setup.Locale = this.languageValues[this._language];
		Setup.ForceSelectLanguage = true;
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		GUILayout.Label("Length of Day (seconds) for Daily Races", new GUILayoutOption[0]);
		this._dayPeriod = this.IntField(this._dayPeriod, new GUILayoutOption[]
		{
			GUILayout.Width(num / 4f),
			GUILayout.MinHeight(50f)
		});
		if (GUILayout.Button("Set Length of Day", new GUILayoutOption[]
		{
			GUILayout.Width(num / 4f),
			GUILayout.MinHeight(50f)
		}))
		{
			DailyRaceManager.DailyRacesPeriod = this._dayPeriod;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
		string text3 = "Version: " + global::EB.Version.GetVersion();
		string buildInfo = global::EB.Version.GetBuildInfo();
		if (!string.IsNullOrEmpty(buildInfo))
		{
			text3 = text3 + "\n" + buildInfo.Split(new char[] { '\n' })[0];
		}
		GUILayout.Label(text3, new GUILayoutOption[0]);
		GUILayout.EndVertical();
		GUILayout.EndArea();
	}

	// Token: 0x040004AF RID: 1199
	private int _language;

	// Token: 0x040004B0 RID: 1200
	private int _dayPeriod = 86400;

	// Token: 0x040004B1 RID: 1201
	private List<string> languages = new List<string>();

	// Token: 0x040004B2 RID: 1202
	private List<Language> languageValues = new List<Language>();

	// Token: 0x040004B3 RID: 1203
	private string[] localIps = new string[] { "127.0.0.1", "10.210.0.57", "10.210.0.37", "10.210.0.26", "10.210.1.16" };
}
