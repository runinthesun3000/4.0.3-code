using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E2 RID: 226
[MenuItem(Path = "Actions/Play Animation With Wheels")]
public class SequenceAction_PlayAnimationWithWheels : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000604 RID: 1540 RVA: 0x00024DE4 File Offset: 0x00022FE4
	[Entry]
	public void PlayAnimation()
	{
		GameObject gameObject2;
		GameObject gameObject3;
		if (!this.playOnAI)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			gameObject2 = Util.GetObjectExactMatch(gameObject, "AnimNode");
			if (gameObject2 == null)
			{
				gameObject2 = Util.GetObjectExactMatch(GameObject.Find("DriftPivot"), "AnimNode");
			}
			gameObject3 = Util.GetObjectExactMatch(gameObject, "Wheels");
			if (gameObject3 == null)
			{
				gameObject3 = Util.GetObjectExactMatch(GameObject.Find("DriftPivot"), "Wheels");
			}
		}
		else
		{
			gameObject2 = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_AI"), "AnimNode");
			gameObject3 = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_AI"), "Wheels");
		}
		if (this.animName != string.Empty)
		{
			Util.GetObjectExactMatch(gameObject3, "Wheel_FL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			Util.GetObjectExactMatch(gameObject3, "Wheel_FR").transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			Util.GetObjectExactMatch(gameObject3, "Wheel_RL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
			Util.GetObjectExactMatch(gameObject3, "Wheel_RR").transform.localEulerAngles = new Vector3(0f, 0f, 0f);
			string text = this.animName + "_wheels";
			if (gameObject2.animation.GetClip(this.animName) != null && gameObject3.animation.GetClip(text))
			{
				gameObject2.animation[this.animName].speed = this.speed;
				gameObject2.animation.Play(this.animName);
				gameObject3.animation[text].blendMode = AnimationBlendMode.Blend;
				gameObject3.animation[text].speed = this.speed;
				gameObject3.animation.Play(text);
				if (this.useSuspensionForWeighting)
				{
					CarEngineUpgrade componentInChildren = gameObject2.transform.root.GetComponentInChildren<CarEngineUpgrade>();
					if (componentInChildren != null)
					{
						if (RaceManager.Instance.PlayerCarRecipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION) > -1)
						{
							float animationWeighting = componentInChildren._suspensionUpgrade[RaceManager.Instance.PlayerCarRecipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION)]._animationWeighting;
							gameObject3.animation[text].weight = animationWeighting;
							gameObject3.animation[text].layer = this.layer;
							gameObject2.animation[this.animName].weight = animationWeighting;
							gameObject2.animation[this.animName].layer = this.layer;
						}
						else
						{
							float animationWeight = gameObject2.transform.root.GetComponentInChildren<CarSuspension>()._animationWeight;
							gameObject3.animation[text].weight = animationWeight;
							gameObject3.animation[text].layer = this.layer;
							gameObject2.animation[this.animName].weight = animationWeight;
							gameObject2.animation[this.animName].layer = this.layer;
						}
					}
				}
			}
			else
			{
				global::EB.Debug.LogWarning("NO ANIMATION FOUND WITH NAME: " + this.animName, new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("NO ANIMATION SPECIFIED", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000579 RID: 1401
	[Property]
	public string animName = string.Empty;

	// Token: 0x0400057A RID: 1402
	[Property]
	public bool playOnAI;

	// Token: 0x0400057B RID: 1403
	[Property]
	public float speed = 1f;

	// Token: 0x0400057C RID: 1404
	[Property]
	public int layer = 1;

	// Token: 0x0400057D RID: 1405
	[Property]
	public bool useSuspensionForWeighting;

	// Token: 0x0400057E RID: 1406
	[Trigger]
	public Trigger Finished = new Trigger();
}
