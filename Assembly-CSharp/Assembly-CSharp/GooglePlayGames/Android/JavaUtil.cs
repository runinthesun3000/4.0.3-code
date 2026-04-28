using System;
using System.Collections.Generic;
using EB;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x0200002E RID: 46
	internal class JavaUtil
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00007BE8 File Offset: 0x00005DE8
		public static AndroidJavaClass GetGmsClass(string className)
		{
			return JavaUtil.GetClass("com.google.android.gms." + className);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00007BFC File Offset: 0x00005DFC
		public static AndroidJavaClass GetClass(string className)
		{
			if (JavaUtil.mClassDict.ContainsKey(className))
			{
				return JavaUtil.mClassDict[className];
			}
			AndroidJavaClass androidJavaClass2;
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(className);
				JavaUtil.mClassDict[className] = androidJavaClass;
				androidJavaClass2 = androidJavaClass;
			}
			catch (Exception ex)
			{
				Logger.e("JavaUtil failed to load Java class: " + className);
				throw ex;
			}
			return androidJavaClass2;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00007C7C File Offset: 0x00005E7C
		public static AndroidJavaObject GetGmsField(string className, string fieldName)
		{
			string text = className + "/" + fieldName;
			if (JavaUtil.mFieldDict.ContainsKey(text))
			{
				return JavaUtil.mFieldDict[text];
			}
			AndroidJavaClass gmsClass = JavaUtil.GetGmsClass(className);
			AndroidJavaObject @static = gmsClass.GetStatic<AndroidJavaObject>(fieldName);
			JavaUtil.mFieldDict[text] = @static;
			return @static;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00007CD0 File Offset: 0x00005ED0
		public static int GetStatusCode(AndroidJavaObject result)
		{
			if (result == null)
			{
				return -1;
			}
			AndroidJavaObject androidJavaObject = result.Call<AndroidJavaObject>("getStatus", new object[0]);
			return androidJavaObject.Call<int>("getStatusCode", new object[0]);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00007D08 File Offset: 0x00005F08
		public static AndroidJavaObject CallNullSafeObjectMethod(AndroidJavaObject target, string methodName, params object[] args)
		{
			AndroidJavaObject androidJavaObject;
			try
			{
				androidJavaObject = target.Call<AndroidJavaObject>(methodName, args);
			}
			catch (Exception ex)
			{
				if (ex.Message.Contains("null"))
				{
					androidJavaObject = null;
				}
				else
				{
					Logger.w("CallObjectMethod exception: " + ex);
					androidJavaObject = null;
				}
			}
			return androidJavaObject;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00007D80 File Offset: 0x00005F80
		public static byte[] ConvertByteArray(AndroidJavaObject byteArrayObj)
		{
			global::EB.Debug.Log("ConvertByteArray.", new object[0]);
			if (byteArrayObj == null)
			{
				return null;
			}
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.lang.reflect.Array");
			global::EB.Debug.Log("Calling java.lang.reflect.Array.getLength.", new object[0]);
			int num = androidJavaClass.CallStatic<int>("getLength", new object[] { byteArrayObj });
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = androidJavaClass.CallStatic<byte>("getByte", new object[] { byteArrayObj, i });
			}
			return array;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00007E14 File Offset: 0x00006014
		public static int GetAndroidParticipantResult(MatchOutcome.ParticipantResult result)
		{
			switch (result)
			{
			case MatchOutcome.ParticipantResult.None:
				return 3;
			case MatchOutcome.ParticipantResult.Win:
				return 0;
			case MatchOutcome.ParticipantResult.Loss:
				return 1;
			case MatchOutcome.ParticipantResult.Tie:
				return 2;
			default:
				return -1;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00007E48 File Offset: 0x00006048
		public static TurnBasedMatch.MatchStatus ConvertMatchStatus(int code)
		{
			switch (code)
			{
			case 0:
				return TurnBasedMatch.MatchStatus.AutoMatching;
			case 1:
				return TurnBasedMatch.MatchStatus.Active;
			case 2:
				return TurnBasedMatch.MatchStatus.Complete;
			case 3:
				return TurnBasedMatch.MatchStatus.Expired;
			case 4:
				return TurnBasedMatch.MatchStatus.Cancelled;
			default:
				Logger.e("Unknown match status code: " + code);
				return TurnBasedMatch.MatchStatus.Unknown;
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00007E98 File Offset: 0x00006098
		public static TurnBasedMatch.MatchTurnStatus ConvertTurnStatus(int code)
		{
			switch (code)
			{
			case 0:
				return TurnBasedMatch.MatchTurnStatus.Invited;
			case 1:
				return TurnBasedMatch.MatchTurnStatus.MyTurn;
			case 2:
				return TurnBasedMatch.MatchTurnStatus.TheirTurn;
			case 3:
				return TurnBasedMatch.MatchTurnStatus.Complete;
			default:
				Logger.e("Unknown match turn status: " + code);
				return TurnBasedMatch.MatchTurnStatus.Unknown;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00007EE0 File Offset: 0x000060E0
		public static Participant ConvertParticipant(AndroidJavaObject participant)
		{
			string text = participant.Call<string>("getDisplayName", new object[0]);
			string text2 = participant.Call<string>("getParticipantId", new object[0]);
			Player player = null;
			bool flag = participant.Call<bool>("isConnectedToRoom", new object[0]);
			Participant.ParticipantStatus participantStatus;
			switch (participant.Call<int>("getStatus", new object[0]))
			{
			case 0:
				participantStatus = Participant.ParticipantStatus.NotInvitedYet;
				break;
			case 1:
				participantStatus = Participant.ParticipantStatus.Invited;
				break;
			case 2:
				participantStatus = Participant.ParticipantStatus.Joined;
				break;
			case 3:
				participantStatus = Participant.ParticipantStatus.Declined;
				break;
			case 4:
				participantStatus = Participant.ParticipantStatus.Left;
				break;
			case 5:
				participantStatus = Participant.ParticipantStatus.Finished;
				break;
			case 6:
				participantStatus = Participant.ParticipantStatus.Unresponsive;
				break;
			default:
				participantStatus = Participant.ParticipantStatus.Unknown;
				break;
			}
			AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(participant, "getPlayer", new object[0]);
			if (androidJavaObject != null)
			{
				player = new Player(androidJavaObject.Call<string>("getDisplayName", new object[0]), androidJavaObject.Call<string>("getPlayerId", new object[0]));
				androidJavaObject.Dispose();
			}
			return new Participant(text, text2, participantStatus, player, flag);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00007FF8 File Offset: 0x000061F8
		public static TurnBasedMatch ConvertMatch(string playerId, AndroidJavaObject matchObj)
		{
			List<AndroidJavaObject> list = new List<AndroidJavaObject>();
			Logger.d("AndroidTbmpClient.ConvertMatch, playerId=" + playerId);
			List<Participant> list2 = new List<Participant>();
			string text = matchObj.Call<string>("getMatchId", new object[0]);
			AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(matchObj, "getData", new object[0]);
			list.Add(androidJavaObject);
			byte[] array = JavaUtil.ConvertByteArray(androidJavaObject);
			bool flag = matchObj.Call<bool>("canRematch", new object[0]);
			int num = matchObj.Call<int>("getAvailableAutoMatchSlots", new object[0]);
			string text2 = matchObj.Call<string>("getParticipantId", new object[] { playerId });
			AndroidJavaObject androidJavaObject2 = matchObj.Call<AndroidJavaObject>("getParticipantIds", new object[0]);
			list.Add(androidJavaObject2);
			int num2 = androidJavaObject2.Call<int>("size", new object[0]);
			for (int i = 0; i < num2; i++)
			{
				string text3 = androidJavaObject2.Call<string>("get", new object[] { i });
				AndroidJavaObject androidJavaObject3 = matchObj.Call<AndroidJavaObject>("getParticipant", new object[] { text3 });
				list.Add(androidJavaObject3);
				Participant participant = JavaUtil.ConvertParticipant(androidJavaObject3);
				list2.Add(participant);
			}
			string text4 = matchObj.Call<string>("getPendingParticipantId", new object[0]);
			TurnBasedMatch.MatchTurnStatus matchTurnStatus = JavaUtil.ConvertTurnStatus(matchObj.Call<int>("getTurnStatus", new object[0]));
			TurnBasedMatch.MatchStatus matchStatus = JavaUtil.ConvertMatchStatus(matchObj.Call<int>("getStatus", new object[0]));
			int num3 = matchObj.Call<int>("getVariant", new object[0]);
			foreach (AndroidJavaObject androidJavaObject4 in list)
			{
				if (androidJavaObject4 != null)
				{
					androidJavaObject4.Dispose();
				}
			}
			list2.Sort();
			return new TurnBasedMatch(text, array, flag, text2, list2, num, text4, matchTurnStatus, matchStatus, num3);
		}

		// Token: 0x040000D8 RID: 216
		private static Dictionary<string, AndroidJavaClass> mClassDict = new Dictionary<string, AndroidJavaClass>();

		// Token: 0x040000D9 RID: 217
		private static Dictionary<string, AndroidJavaObject> mFieldDict = new Dictionary<string, AndroidJavaObject>();
	}
}
