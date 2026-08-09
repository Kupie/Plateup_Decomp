using System;
using System.Text;
using UnityEngine;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000016 RID: 22
	public static class JoinCodeHelpers
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002968 File Offset: 0x00000B68
		public static JoinCode Generate()
		{
			int length = "BDGHJMQRTVWXY346789".Length;
			StringBuilder stringBuilder = new StringBuilder(JoinCodeHelpers.Length);
			for (int i = 0; i < JoinCodeHelpers.Length; i++)
			{
				char c = "BDGHJMQRTVWXY346789"[global::UnityEngine.Random.Range(0, "BDGHJMQRTVWXY346789".Length)];
				stringBuilder.Append(c);
			}
			return JoinCode.Create(stringBuilder.ToString());
		}

		// Token: 0x0400003A RID: 58
		public static readonly int Length = 6;

		// Token: 0x0400003B RID: 59
		public static readonly int FullLength = JoinCodeHelpers.Length + 1;

		// Token: 0x0400003C RID: 60
		public static readonly string DataKey = "code";

		// Token: 0x0400003D RID: 61
		public const string FriendlyCharacters = "BDGHJMQRTVWXY346789";
	}
}
