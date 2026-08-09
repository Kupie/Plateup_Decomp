using System;
using Controllers;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003C1 RID: 961
	[MessagePackObject(false)]
	[Serializable]
	public struct CInputData : IComponentData, IViewData.ICheckForChanges<CInputData>
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0002F488 File Offset: 0x0002D688
		public static CInputData Captured
		{
			get
			{
				return new CInputData
				{
					IsCaptured = true
				};
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0002F4A8 File Offset: 0x0002D6A8
		public static CInputData Disconnected
		{
			get
			{
				return new CInputData
				{
					IsDisconnected = true
				};
			}
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002F4C6 File Offset: 0x0002D6C6
		public bool IsChangedFrom(CInputData check)
		{
			return this.State != check.State || this.IsCaptured != check.IsCaptured || this.IsDisconnected != check.IsDisconnected;
		}

		// Token: 0x0400099D RID: 2461
		[Key(1)]
		public InputState State;

		// Token: 0x0400099E RID: 2462
		[Key(2)]
		public bool IsCaptured;

		// Token: 0x0400099F RID: 2463
		[Key(3)]
		public bool IsDisconnected;
	}
}
