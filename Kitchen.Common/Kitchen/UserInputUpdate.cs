using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x0200054C RID: 1356
	[MessagePackObject(false)]
	[Serializable]
	public struct UserInputUpdate : ICommandUpdate
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00042CFF File Offset: 0x00040EFF
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x00042D07 File Offset: 0x00040F07
		[Key(0)]
		public SourceIdentifier SourceIdentifier { readonly get; set; }

		// Token: 0x06001005 RID: 4101 RVA: 0x00042D10 File Offset: 0x00040F10
		public static implicit operator InputUpdateEvent(UserInputUpdate u)
		{
			return u.Data;
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x00042D18 File Offset: 0x00040F18
		public static implicit operator UserInputUpdate(InputUpdateEvent e)
		{
			return new UserInputUpdate
			{
				Data = e,
				SourceIdentifier = InputSourceIdentifier.Identifier
			};
		}

		// Token: 0x04000D91 RID: 3473
		[Key(1)]
		public InputUpdateEvent Data;
	}
}
