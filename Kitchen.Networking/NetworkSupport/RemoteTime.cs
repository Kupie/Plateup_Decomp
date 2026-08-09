using System;

namespace Kitchen.NetworkSupport
{
	// Token: 0x0200001E RID: 30
	public struct RemoteTime
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00002C6C File Offset: 0x00000E6C
		public static implicit operator RemoteTime(float v)
		{
			return new RemoteTime
			{
				Value = v
			};
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002C8A File Offset: 0x00000E8A
		public static implicit operator float(RemoteTime v)
		{
			return v.Value;
		}

		// Token: 0x0400005F RID: 95
		public float Value;
	}
}
