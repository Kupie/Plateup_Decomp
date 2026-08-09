using System;

namespace KitchenData
{
	// Token: 0x02000025 RID: 37
	public readonly struct ApplianceProcessPair
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003AD9 File Offset: 0x00001CD9
		public ApplianceProcessPair(int process, bool is_automatic, float speed, bool is_bad)
		{
			this.Process = process;
			this.IsAutomatic = is_automatic;
			this.Speed = speed;
			this.IsBad = is_bad;
		}

		// Token: 0x040000F6 RID: 246
		public readonly int Process;

		// Token: 0x040000F7 RID: 247
		public readonly bool IsAutomatic;

		// Token: 0x040000F8 RID: 248
		public readonly float Speed;

		// Token: 0x040000F9 RID: 249
		public readonly bool IsBad;
	}
}
