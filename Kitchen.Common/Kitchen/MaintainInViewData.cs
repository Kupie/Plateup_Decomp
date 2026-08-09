using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000579 RID: 1401
	[MessagePackObject(false)]
	[Serializable]
	public struct MaintainInViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<MaintainInViewData>, IEquatable<MaintainInViewData>
	{
		// Token: 0x060010BC RID: 4284 RVA: 0x000464C4 File Offset: 0x000446C4
		public bool IsChangedFrom(MaintainInViewData check)
		{
			return this.View != check.View || Math.Abs(this.Radius - check.Radius) > 0.01f || this.ShouldMaintain != check.ShouldMaintain;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x00046510 File Offset: 0x00044710
		public bool Equals(MaintainInViewData other)
		{
			return this.View.Equals(other.View) && this.Radius.Equals(other.Radius) && this.ShouldMaintain == other.ShouldMaintain;
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x00046548 File Offset: 0x00044748
		public override bool Equals(object obj)
		{
			if (obj is MaintainInViewData)
			{
				MaintainInViewData maintainInViewData = (MaintainInViewData)obj;
				return this.Equals(maintainInViewData);
			}
			return false;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0004656D File Offset: 0x0004476D
		public override int GetHashCode()
		{
			return HashCode.Combine<ViewIdentifier, float, bool>(this.View, this.Radius, this.ShouldMaintain);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x00046586 File Offset: 0x00044786
		public static bool operator ==(MaintainInViewData left, MaintainInViewData right)
		{
			return left.Equals(right);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x00046590 File Offset: 0x00044790
		public static bool operator !=(MaintainInViewData left, MaintainInViewData right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000E10 RID: 3600
		[Key(0)]
		public ViewIdentifier View;

		// Token: 0x04000E11 RID: 3601
		[Key(1)]
		public float Radius;

		// Token: 0x04000E12 RID: 3602
		[Key(2)]
		public bool ShouldMaintain;
	}
}
