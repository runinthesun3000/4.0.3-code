using System;

namespace GooglePlayGames.Android
{
	// Token: 0x0200002D RID: 45
	internal class JavaConsts
	{
		// Token: 0x040000A1 RID: 161
		public const int GAMEHELPER_CLIENT_ALL = 7;

		// Token: 0x040000A2 RID: 162
		public const int STATE_HIDDEN = 2;

		// Token: 0x040000A3 RID: 163
		public const int STATE_REVEALED = 1;

		// Token: 0x040000A4 RID: 164
		public const int STATE_UNLOCKED = 0;

		// Token: 0x040000A5 RID: 165
		public const int TYPE_INCREMENTAL = 1;

		// Token: 0x040000A6 RID: 166
		public const int TYPE_STANDARD = 0;

		// Token: 0x040000A7 RID: 167
		public const int STATUS_OK = 0;

		// Token: 0x040000A8 RID: 168
		public const int STATUS_STALE_DATA = 3;

		// Token: 0x040000A9 RID: 169
		public const int STATUS_NO_DATA = 4;

		// Token: 0x040000AA RID: 170
		public const int STATUS_DEFERRED = 5;

		// Token: 0x040000AB RID: 171
		public const int STATUS_KEY_NOT_FOUND = 2002;

		// Token: 0x040000AC RID: 172
		public const int STATUS_CONFLICT = 2000;

		// Token: 0x040000AD RID: 173
		public const int SDK_VARIANT = 37143;

		// Token: 0x040000AE RID: 174
		public const string GmsPkg = "com.google.android.gms";

		// Token: 0x040000AF RID: 175
		public const string ResultCallbackClass = "com.google.android.gms.common.api.ResultCallback";

		// Token: 0x040000B0 RID: 176
		public const string RoomStatusUpdateListenerClass = "com.google.android.gms.games.multiplayer.realtime.RoomStatusUpdateListener";

		// Token: 0x040000B1 RID: 177
		public const string RoomUpdateListenerClass = "com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener";

		// Token: 0x040000B2 RID: 178
		public const string RealTimeMessageReceivedListenerClass = "com.google.android.gms.games.multiplayer.realtime.RealTimeMessageReceivedListener";

		// Token: 0x040000B3 RID: 179
		public const string OnInvitationReceivedListenerClass = "com.google.android.gms.games.multiplayer.OnInvitationReceivedListener";

		// Token: 0x040000B4 RID: 180
		public const string ParticipantResultClass = "com.google.android.gms.games.multiplayer.ParticipantResult";

		// Token: 0x040000B5 RID: 181
		public const string PluginSupportPkg = "com.google.example.games.pluginsupport";

		// Token: 0x040000B6 RID: 182
		public const string SupportRtmpUtilsClass = "com.google.example.games.pluginsupport.RtmpUtils";

		// Token: 0x040000B7 RID: 183
		public const string SupportTbmpUtilsClass = "com.google.example.games.pluginsupport.TbmpUtils";

		// Token: 0x040000B8 RID: 184
		public const string SupportSelectOpponentsHelperActivity = "com.google.example.games.pluginsupport.SelectOpponentsHelperActivity";

		// Token: 0x040000B9 RID: 185
		public const string SupportSelectOpponentsHelperActivityListener = "com.google.example.games.pluginsupport.SelectOpponentsHelperActivity$Listener";

		// Token: 0x040000BA RID: 186
		public const string SupportInvitationInboxHelperActivity = "com.google.example.games.pluginsupport.InvitationInboxHelperActivity";

		// Token: 0x040000BB RID: 187
		public const string SupportInvitationInboxHelperActivityListener = "com.google.example.games.pluginsupport.InvitationInboxHelperActivity$Listener";

		// Token: 0x040000BC RID: 188
		public const string SignInHelperManagerClass = "com.google.example.games.pluginsupport.SignInHelperManager";

		// Token: 0x040000BD RID: 189
		public const int STATUS_NOT_INVITED_YET = 0;

		// Token: 0x040000BE RID: 190
		public const int STATUS_INVITED = 1;

		// Token: 0x040000BF RID: 191
		public const int STATUS_JOINED = 2;

		// Token: 0x040000C0 RID: 192
		public const int STATUS_DECLINED = 3;

		// Token: 0x040000C1 RID: 193
		public const int STATUS_LEFT = 4;

		// Token: 0x040000C2 RID: 194
		public const int STATUS_FINISHED = 5;

		// Token: 0x040000C3 RID: 195
		public const int STATUS_UNRESPONSIVE = 6;

		// Token: 0x040000C4 RID: 196
		public const int INVITATION_TYPE_REAL_TIME = 0;

		// Token: 0x040000C5 RID: 197
		public const int INVITATION_TYPE_TURN_BASED = 1;

		// Token: 0x040000C6 RID: 198
		public const int MATCH_STATUS_AUTO_MATCHING = 0;

		// Token: 0x040000C7 RID: 199
		public const int MATCH_STATUS_ACTIVE = 1;

		// Token: 0x040000C8 RID: 200
		public const int MATCH_STATUS_COMPLETE = 2;

		// Token: 0x040000C9 RID: 201
		public const int MATCH_STATUS_EXPIRED = 3;

		// Token: 0x040000CA RID: 202
		public const int MATCH_STATUS_CANCELED = 4;

		// Token: 0x040000CB RID: 203
		public const int MATCH_TURN_STATUS_INVITED = 0;

		// Token: 0x040000CC RID: 204
		public const int MATCH_TURN_STATUS_MY_TURN = 1;

		// Token: 0x040000CD RID: 205
		public const int MATCH_TURN_STATUS_THEIR_TURN = 2;

		// Token: 0x040000CE RID: 206
		public const int MATCH_TURN_STATUS_COMPLETE = 3;

		// Token: 0x040000CF RID: 207
		public const int MATCH_VARIANT_ANY = -1;

		// Token: 0x040000D0 RID: 208
		public const int MATCH_RESULT_UNINITIALIZED = -1;

		// Token: 0x040000D1 RID: 209
		public const int PLACING_UNINITIALIZED = -1;

		// Token: 0x040000D2 RID: 210
		public const int MATCH_RESULT_WIN = 0;

		// Token: 0x040000D3 RID: 211
		public const int MATCH_RESULT_LOSS = 1;

		// Token: 0x040000D4 RID: 212
		public const int MATCH_RESULT_TIE = 2;

		// Token: 0x040000D5 RID: 213
		public const int MATCH_RESULT_NONE = 3;

		// Token: 0x040000D6 RID: 214
		public const int MATCH_RESULT_DISCONNECT = 4;

		// Token: 0x040000D7 RID: 215
		public const int MATCH_RESULT_DISAGREED = 5;
	}
}
