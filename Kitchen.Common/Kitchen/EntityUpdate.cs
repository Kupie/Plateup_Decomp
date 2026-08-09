using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000558 RID: 1368
	[MessagePackObject(false)]
	[Serializable]
	public struct EntityUpdate : INetworkData
	{
		// Token: 0x06001035 RID: 4149 RVA: 0x00043C5C File Offset: 0x00041E5C
		public bool GetRollUp(out MessageIdentifier identifier, out IRollUp roll_up)
		{
			identifier = new MessageIdentifier
			{
				Identifier = this.Identifier,
				Type = this.Type
			};
			IRollUp rollUp = this.Data as IRollUp;
			if (rollUp != null)
			{
				roll_up = rollUp;
				return true;
			}
			roll_up = null;
			return false;
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00043CAA File Offset: 0x00041EAA
		public void SetRollUp(IRollUp roll_up)
		{
			this.Data = (IViewData)roll_up;
		}

		// Token: 0x04000DA9 RID: 3497
		[Key(0)]
		public ViewIdentifier Identifier;

		// Token: 0x04000DAA RID: 3498
		[Key(1)]
		public IViewData Data;

		// Token: 0x04000DAB RID: 3499
		[Key(2)]
		public MessageType Type;
	}
}
