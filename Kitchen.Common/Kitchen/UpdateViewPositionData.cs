using System;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200057F RID: 1407
	[MessagePackObject(false)]
	[Serializable]
	public struct UpdateViewPositionData : IViewData, IViewResponseData, IViewData.ICheckForChanges<UpdateViewPositionData>, IRollUpCombine, IRollUp
	{
		// Token: 0x060010D4 RID: 4308 RVA: 0x00046AB1 File Offset: 0x00044CB1
		public bool IsChangedFrom(UpdateViewPositionData check)
		{
			return this.Force != check.Force || (check.Position - this.Position).Chebyshev() > 0.001f || this.IsRotationChanged(check.Rotation);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00046AEC File Offset: 0x00044CEC
		private bool IsRotationChanged(Quaternion other)
		{
			return this.Rotation.IsChangedFrom(other);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00046AFC File Offset: 0x00044CFC
		public bool CombineWith(IRollUp previous_update)
		{
			if (this.Force)
			{
				return true;
			}
			UpdateViewPositionData updateViewPositionData = (UpdateViewPositionData)previous_update;
			if (updateViewPositionData.Force)
			{
				this.Position = updateViewPositionData.Position;
				this.Rotation = updateViewPositionData.Rotation;
				this.GameTime = updateViewPositionData.GameTime;
			}
			return true;
		}

		// Token: 0x04000E22 RID: 3618
		[Key(0)]
		public Vector3 Position;

		// Token: 0x04000E23 RID: 3619
		[Key(1)]
		public Quaternion Rotation;

		// Token: 0x04000E24 RID: 3620
		[Key(2)]
		public bool Force;

		// Token: 0x04000E25 RID: 3621
		[Key(3)]
		public ViewMode Mode;

		// Token: 0x04000E26 RID: 3622
		[Key(4)]
		public float GameTime;
	}
}
