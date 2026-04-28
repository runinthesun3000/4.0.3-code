using System;
using UnityEngine;

// Token: 0x0200004F RID: 79
[RequireComponent(typeof(RevSimulator))]
public class RevTest : MonoBehaviour
{
	// Token: 0x0600025A RID: 602 RVA: 0x0000E260 File Offset: 0x0000C460
	private void OnGUI()
	{
		RevSimulator component = base.GetComponent<RevSimulator>();
		if (!component)
		{
			return;
		}
		component.Volume = 1f;
		GUILayout.BeginVertical(new GUILayoutOption[0]);
		if (GUILayout.Button("Go", new GUILayoutOption[0]))
		{
			component.Throttle = 1f;
			component.Brake = 0f;
		}
		if (GUILayout.Button("Coast", new GUILayoutOption[0]))
		{
			component.Throttle = 0f;
			component.Brake = 0f;
		}
		if (GUILayout.Button("Brake", new GUILayoutOption[0]))
		{
			component.Throttle = 0f;
			component.Brake = 1f;
		}
		GUILayout.EndHorizontal();
	}
}
