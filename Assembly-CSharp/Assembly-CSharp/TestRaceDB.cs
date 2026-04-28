using System;
using EB;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class TestRaceDB : MonoBehaviour
{
	// Token: 0x060001BB RID: 443 RVA: 0x0000866C File Offset: 0x0000686C
	private void Start()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000867C File Offset: 0x0000687C
	private void Update()
	{
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00008680 File Offset: 0x00006880
	public void OnGUI()
	{
		string allRaceInfoDebugString = RaceDB.GetAllRaceInfoDebugString();
		GUI.Label(new Rect(0f, 0f, 2000f, 600f), allRaceInfoDebugString);
		string text = string.Concat(new string[]
		{
			" track1:",
			RaceDB.GetRaceDB("test_race_01").trackCode,
			" track2:",
			RaceDB.GetRaceDB("test_race_02").trackCode,
			" track3:",
			RaceDB.GetRaceDB("test_race_03").trackCode,
			" track4:",
			RaceDB.GetRaceDB("test_race_04").trackCode
		});
		GUI.Label(new Rect(0f, 300f, 2000f, 600f), text);
		global::EB.Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_01").trackCode, new object[0]);
		global::EB.Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_02").trackCode, new object[0]);
		global::EB.Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_03").trackCode, new object[0]);
		global::EB.Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_04").trackCode, new object[0]);
	}
}
