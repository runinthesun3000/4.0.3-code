using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[MenuItem(Path = "Actions/Play Wheelie")]
public class SequenceAction_PlayWheelie : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600060D RID: 1549 RVA: 0x0002534C File Offset: 0x0002354C
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject;
		if (!this.isAI)
		{
			gameObject = GameObject.Find("LOCATOR_PLAYER").GetComponentInChildren<CarEngine>().gameObject;
		}
		else
		{
			gameObject = GameObject.Find("LOCATOR_AI").GetComponentInChildren<CarEngine>().gameObject;
		}
		global::EB.Debug.Log("Playing Wheelie Animation on " + ((!this.isAI) ? "Player" : "AI") + ", Car: " + gameObject.name, new object[0]);
		if (gameObject == null)
		{
			global::EB.Debug.LogError("No car to play wheelie on!", new object[0]);
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "AnimNode");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Wheels");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Brakes");
		string text = string.Empty;
		string text2 = string.Empty;
		if (gameObject.name.ToLower().Contains("ford_escort_rs2000_ff6"))
		{
			text = "escort_carWheelie";
			text2 = "escort_wheelie_brakes";
		}
		else if (gameObject.name.ToLower().Contains("ford_mustang_mach1_69_ff6"))
		{
			text = "mustang_carWheelie";
			text2 = "mustang_wheelie_brakes";
		}
		else if (gameObject.name.ToLower().Contains("dodge_charger_daytona_ff6"))
		{
			text = "daytona_carWheelie";
			text2 = "daytona_wheelie_brakes";
		}
		else if (gameObject.name.ToLower().Contains("dodge_challenger_srt8_2013_ff6"))
		{
			text = "challenger_carWheelie";
			text2 = "challenger_wheelie_brakes";
		}
		else if (gameObject.name.ToLower().Contains("dodge_charger_rt_1970_ff4"))
		{
			text = "daytona_carWheelie";
			text2 = "daytona_wheelie_brakes";
		}
		else if (gameObject.name.ToLower().Contains("camaro_ss_rs_1969"))
		{
			text = "mustang_carWheelie";
			text2 = "mustang_wheelie_brakes";
		}
		else if (gameObject.name.ToLower().Contains("judge"))
		{
			text = "mustang_carWheelie";
			text2 = "mustang_wheelie_brakes";
		}
		if (text != string.Empty)
		{
			Util.GetObjectExactMatch(objectExactMatch2, "Wheel_FL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			Util.GetObjectExactMatch(objectExactMatch2, "Wheel_FR").transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			Util.GetObjectExactMatch(objectExactMatch2, "Wheel_RL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			Util.GetObjectExactMatch(objectExactMatch2, "Wheel_RR").transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			string text3 = text + "_wheels";
			if (objectExactMatch.animation.GetClip(text) != null && objectExactMatch2.animation.GetClip(text3))
			{
				objectExactMatch.animation.Play(text);
				objectExactMatch2.animation.Play(text3);
			}
			else
			{
				if (objectExactMatch.animation.GetClip(text) == null)
				{
					global::EB.Debug.LogWarning("NO ANIMATION FOUND WITH NAME: " + text, new object[0]);
				}
				if (objectExactMatch2.animation.GetClip(text3) == null)
				{
					global::EB.Debug.LogWarning("NO ANIMATION FOUND WITH NAME: " + text3, new object[0]);
				}
			}
			if (objectExactMatch3 != null)
			{
				if (objectExactMatch3.animation == null)
				{
					objectExactMatch3.AddComponent<Animation>();
				}
				if (text2 != string.Empty)
				{
					if (objectExactMatch3.animation.GetClip(text2) != null)
					{
						objectExactMatch3.animation.Play(text2);
					}
					else
					{
						global::EB.Debug.LogWarning("Animation: " + text2 + " on brakes does not exist!", new object[0]);
					}
				}
				else
				{
					global::EB.Debug.LogWarning("No brake animation specified", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("NO BRAKES FOUND!", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("CURRENT CAR LACKS A WHEELIE ANIMATION", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000586 RID: 1414
	[Property]
	public bool isAI;

	// Token: 0x04000587 RID: 1415
	[Trigger]
	public Trigger Finished = new Trigger();
}
