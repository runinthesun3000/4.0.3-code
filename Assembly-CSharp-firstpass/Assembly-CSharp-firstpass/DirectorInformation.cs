using System;
using System.Collections.Generic;
using EB.Director;
using UnityEngine;

// Token: 0x020000A5 RID: 165
public class DirectorInformation : MonoBehaviour
{
	// Token: 0x04000329 RID: 809
	public static bool Paused = false;

	// Token: 0x0400032A RID: 810
	public static string CameraToLerpFrom;

	// Token: 0x0400032B RID: 811
	public static Vector3 LastPosition = Vector3.zero;

	// Token: 0x0400032C RID: 812
	public static Quaternion LastRotation = Quaternion.identity;

	// Token: 0x0400032D RID: 813
	public static float LastFOV = 45f;

	// Token: 0x0400032E RID: 814
	public static float LastTimeScale = 1f;

	// Token: 0x0400032F RID: 815
	public static bool ACameraIsLerping = false;

	// Token: 0x04000330 RID: 816
	public static List<EB.Director.Component> LocalToWorldDirectors = new List<EB.Director.Component>();

	// Token: 0x04000331 RID: 817
	public static bool LerpToNextCamera = false;

	// Token: 0x04000332 RID: 818
	public static float LerpTime = 1f;

	// Token: 0x04000333 RID: 819
	public static float LerpProgress = 0f;

	// Token: 0x04000334 RID: 820
	public static DirectorInformation.RaceState CurrentRaceState = DirectorInformation.RaceState.NECK_WINNING;

	// Token: 0x020000A6 RID: 166
	public enum RaceState
	{
		// Token: 0x04000336 RID: 822
		REALLY_WINNING,
		// Token: 0x04000337 RID: 823
		WINNING,
		// Token: 0x04000338 RID: 824
		NECK_WINNING,
		// Token: 0x04000339 RID: 825
		NECK_LOSING,
		// Token: 0x0400033A RID: 826
		LOSING,
		// Token: 0x0400033B RID: 827
		REALLY_LOSING
	}
}
