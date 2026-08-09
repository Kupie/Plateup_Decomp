using System;

namespace Photon.Chat
{
	// Token: 0x02000012 RID: 18
	public enum CustomAuthenticationType : byte
	{
		// Token: 0x04000085 RID: 133
		Custom,
		// Token: 0x04000086 RID: 134
		Steam,
		// Token: 0x04000087 RID: 135
		Facebook,
		// Token: 0x04000088 RID: 136
		Oculus,
		// Token: 0x04000089 RID: 137
		PlayStation4,
		// Token: 0x0400008A RID: 138
		[Obsolete("Use PlayStation4 or PlayStation5 as needed")]
		PlayStation = 4,
		// Token: 0x0400008B RID: 139
		Xbox,
		// Token: 0x0400008C RID: 140
		Viveport = 10,
		// Token: 0x0400008D RID: 141
		NintendoSwitch,
		// Token: 0x0400008E RID: 142
		PlayStation5,
		// Token: 0x0400008F RID: 143
		[Obsolete("Use PlayStation4 or PlayStation5 as needed")]
		Playstation5 = 12,
		// Token: 0x04000090 RID: 144
		Epic,
		// Token: 0x04000091 RID: 145
		FacebookGaming = 15,
		// Token: 0x04000092 RID: 146
		None = 255
	}
}
