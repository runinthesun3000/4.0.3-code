using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
public static class AudioConstants
{
	// Token: 0x04000102 RID: 258
	public const float s_VolumeScalarMin = 0.0001f;

	// Token: 0x04000103 RID: 259
	public const float s_VolumeScalarMax = 1f;

	// Token: 0x04000104 RID: 260
	public const float s_VolumeScalarDefault = 1f;

	// Token: 0x04000105 RID: 261
	public const float s_VolumeDecibelsMin = -80f;

	// Token: 0x04000106 RID: 262
	public const float s_VolumeDecibelsMax = 0f;

	// Token: 0x04000107 RID: 263
	public const float s_VolumeDecibelsDefault = 0f;

	// Token: 0x04000108 RID: 264
	public const float s_PitchScalarMin = 0.0625f;

	// Token: 0x04000109 RID: 265
	public const float s_PitchScalarMax = 16f;

	// Token: 0x0400010A RID: 266
	public const float s_PitchScalarDefault = 1f;

	// Token: 0x0400010B RID: 267
	public const float s_PitchSemitonesMin = -48f;

	// Token: 0x0400010C RID: 268
	public const float s_PitchSemitonesMax = 48f;

	// Token: 0x0400010D RID: 269
	public const float s_PitchSemitonesDefault = 0f;

	// Token: 0x0400010E RID: 270
	public const int s_PriorityMin = 0;

	// Token: 0x0400010F RID: 271
	public const int s_PriorityMax = 255;

	// Token: 0x04000110 RID: 272
	public const int s_PriorityDefault = 128;

	// Token: 0x04000111 RID: 273
	public const float s_DopplerLevelMin = 0f;

	// Token: 0x04000112 RID: 274
	public const float s_DopplerLevelMax = 2f;

	// Token: 0x04000113 RID: 275
	public const float s_DopplerLevelDefault = 0f;

	// Token: 0x04000114 RID: 276
	public const float s_MinDistanceMin = 0f;

	// Token: 0x04000115 RID: 277
	public const float s_MinDistanceMax = 1000f;

	// Token: 0x04000116 RID: 278
	public const float s_MinDistanceDefault = 1f;

	// Token: 0x04000117 RID: 279
	public const float s_MaxDistanceMin = 0f;

	// Token: 0x04000118 RID: 280
	public const float s_MaxDistanceMax = 1000f;

	// Token: 0x04000119 RID: 281
	public const float s_MaxDistanceDefault = 10f;

	// Token: 0x0400011A RID: 282
	public const AudioRolloffMode s_RolloffModeDefault = AudioRolloffMode.Logarithmic;

	// Token: 0x0400011B RID: 283
	public const float s_FadeTimeMin = 0f;

	// Token: 0x0400011C RID: 284
	public const float s_FadeTimeMax = 30f;
}
