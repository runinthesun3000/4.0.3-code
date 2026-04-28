using System;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class DebugGraph : MonoBehaviour
{
	// Token: 0x060004CA RID: 1226 RVA: 0x0001A950 File Offset: 0x00018B50
	public void AddPoint(float newPoint)
	{
	}

	// Token: 0x04000431 RID: 1073
	public bool _visible = true;

	// Token: 0x04000432 RID: 1074
	public int _min;

	// Token: 0x04000433 RID: 1075
	public int _max = 5;

	// Token: 0x04000434 RID: 1076
	public Vector2 _location = new Vector2(0f, 0f);

	// Token: 0x04000435 RID: 1077
	public Vector2 _bgSize = new Vector2(100f, 100f);

	// Token: 0x04000436 RID: 1078
	public Color _graphColor = Color.red;

	// Token: 0x04000437 RID: 1079
	public Color _bgColor = Color.white;

	// Token: 0x04000438 RID: 1080
	public string _label = "Graph";

	// Token: 0x04000439 RID: 1081
	public int _widthScale = 1;

	// Token: 0x0400043A RID: 1082
	public float _latestValue;
}
