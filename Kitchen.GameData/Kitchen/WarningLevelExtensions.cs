using System;

namespace Kitchen
{
	// Token: 0x0200001D RID: 29
	public static class WarningLevelExtensions
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002CB3 File Offset: 0x00000EB3
		public static WarningLevel If(this WarningLevel warning, bool b)
		{
			if (!b)
			{
				return WarningLevel.Safe;
			}
			return warning;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002CBB File Offset: 0x00000EBB
		public static bool IsActive(this WarningLevel warning)
		{
			return warning == WarningLevel.Error || warning == WarningLevel.Warning;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002CC7 File Offset: 0x00000EC7
		public static bool IsBlocking(this WarningLevel warning)
		{
			return warning == WarningLevel.Error || warning == WarningLevel.Warning || warning == WarningLevel.Unknown;
		}
	}
}
