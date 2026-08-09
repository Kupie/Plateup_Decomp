using System;
using System.Collections.Generic;
using Platforms;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000015 RID: 21
	public struct JoinCode
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000027B2 File Offset: 0x000009B2
		public string Actual
		{
			get
			{
				return this.RoomName + JoinCode.PlatformCharacter(this.SourcePlatform);
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000027CA File Offset: 0x000009CA
		public override string ToString()
		{
			return this.Actual;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000027D4 File Offset: 0x000009D4
		public static JoinCode Create(string room_name)
		{
			return new JoinCode
			{
				RoomName = room_name,
				SourcePlatform = PlatformSettings.CurrentPlatformType
			};
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002800 File Offset: 0x00000A00
		public static JoinCode CreateFromRemote(string actual_code)
		{
			if (actual_code.Length < JoinCodeHelpers.FullLength)
			{
				return default(JoinCode);
			}
			string text = actual_code.Substring(0, JoinCodeHelpers.FullLength);
			return new JoinCode
			{
				RoomName = text.Substring(0, JoinCodeHelpers.FullLength - 1),
				SourcePlatform = JoinCode.GetPlatform(text[JoinCodeHelpers.FullLength - 1].ToString())
			};
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002870 File Offset: 0x00000A70
		public static string PlatformCharacter(PlatformType platform)
		{
			string text;
			if (JoinCode.PlatformMap.TryGetValue(platform, out text))
			{
				return text;
			}
			return "A";
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002894 File Offset: 0x00000A94
		public static PlatformType GetPlatform(string character)
		{
			foreach (KeyValuePair<PlatformType, string> keyValuePair in JoinCode.PlatformMap)
			{
				if (keyValuePair.Value == character)
				{
					return keyValuePair.Key;
				}
			}
			return PlatformType.Null;
		}

		// Token: 0x04000037 RID: 55
		public string RoomName;

		// Token: 0x04000038 RID: 56
		public PlatformType SourcePlatform;

		// Token: 0x04000039 RID: 57
		private static Dictionary<PlatformType, string> PlatformMap = new Dictionary<PlatformType, string>
		{
			{
				PlatformType.Null,
				"A"
			},
			{
				PlatformType.Steam,
				"B"
			},
			{
				PlatformType.WindowsStore,
				"C"
			},
			{
				PlatformType.Xbox,
				"D"
			},
			{
				PlatformType.PS4,
				"E"
			},
			{
				PlatformType.PS5,
				"F"
			},
			{
				PlatformType.Switch,
				"G"
			}
		};
	}
}
