using System;
using Controllers;

namespace Kitchen
{
	// Token: 0x020003EE RID: 1006
	public struct InputIdentifier
	{
		// Token: 0x06000B30 RID: 2864 RVA: 0x00031BE0 File Offset: 0x0002FDE0
		public InputIdentifier(SourceIdentifier source, int id)
		{
			this.InputSource = source;
			this.PlayerID = id;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00031BF0 File Offset: 0x0002FDF0
		public static implicit operator InputIdentifier(CPlayer ply)
		{
			return new InputIdentifier(ply.InputSource, ply.ID);
		}

		// Token: 0x04000A31 RID: 2609
		public SourceIdentifier InputSource;

		// Token: 0x04000A32 RID: 2610
		public int PlayerID;
	}
}
