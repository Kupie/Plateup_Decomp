using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000408 RID: 1032
	[MessagePackObject(false)]
	[Serializable]
	public struct InfoManagerPeerDetail
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x000345C3 File Offset: 0x000327C3
		[IgnoreMember]
		public SourceIdentifier Source
		{
			get
			{
				return this.Identifier;
			}
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x000345CB File Offset: 0x000327CB
		public bool IsChangedFrom(InfoManagerPeerDetail other)
		{
			return this.Identifier != other.Identifier || this.MainName != other.MainName || this.HasPlayers != other.HasPlayers;
		}

		// Token: 0x04000AA7 RID: 2727
		[Key(0)]
		public SourceIdentifier Identifier;

		// Token: 0x04000AA8 RID: 2728
		[Key(1)]
		public string MainName;

		// Token: 0x04000AA9 RID: 2729
		[Key(2)]
		public bool HasPlayers;
	}
}
