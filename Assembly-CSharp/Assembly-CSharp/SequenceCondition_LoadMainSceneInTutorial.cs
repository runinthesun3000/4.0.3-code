using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000149 RID: 329
[MenuItem(Path = "Conditions/Load Main Scene In Tutorial")]
public class SequenceCondition_LoadMainSceneInTutorial : Condition
{
	// Token: 0x0600071F RID: 1823 RVA: 0x0002ACA8 File Offset: 0x00028EA8
	public override bool Update()
	{
		if (this._tutorialList.Count == 0)
		{
			string[] array = this.TutorialsToLoadMainScene.Split(new char[] { ',' });
			foreach (string text in array)
			{
				this._tutorialList.Add(Convert.ToInt32(text));
			}
		}
		if (this._tutorialList.Contains(TutorialManager.Instance.CurrentTutorialId))
		{
			this.LoadMainScene.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.DonotLoadMainScene.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006EC RID: 1772
	[Trigger(EditorName = "Load Main Scene")]
	public Trigger LoadMainScene = new Trigger();

	// Token: 0x040006ED RID: 1773
	[Trigger(EditorName = "Do Not Load Main Scene")]
	public Trigger DonotLoadMainScene = new Trigger();

	// Token: 0x040006EE RID: 1774
	[Property]
	public string TutorialsToLoadMainScene = string.Empty;

	// Token: 0x040006EF RID: 1775
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x040006F0 RID: 1776
	private List<int> _tutorialList = new List<int>();
}
