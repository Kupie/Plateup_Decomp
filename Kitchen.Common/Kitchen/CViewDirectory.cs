using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000597 RID: 1431
	public struct CViewDirectory : ISharedComponentData, IEquatable<CViewDirectory>
	{
		// Token: 0x0600111B RID: 4379 RVA: 0x000479F4 File Offset: 0x00045BF4
		public bool Equals(CViewDirectory other)
		{
			return object.Equals(this.Directory, other.Directory) && object.Equals(this.UIContainer, other.UIContainer) && this.UIBounds.Equals(other.UIBounds) && this.UICamera.Equals(other.UICamera);
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x00047A50 File Offset: 0x00045C50
		public override bool Equals(object obj)
		{
			if (obj is CViewDirectory)
			{
				CViewDirectory cviewDirectory = (CViewDirectory)obj;
				return this.Equals(cviewDirectory);
			}
			return false;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00047A78 File Offset: 0x00045C78
		public override int GetHashCode()
		{
			return (((((((this.Directory != null) ? this.Directory.GetHashCode() : 0) * 397) ^ ((this.UIContainer != null) ? this.UIContainer.GetHashCode() : 0)) * 397) ^ this.UIBounds.GetHashCode()) * 397) ^ this.UICamera.GetHashCode();
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00047AEE File Offset: 0x00045CEE
		public static bool operator ==(CViewDirectory left, CViewDirectory right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00047AF8 File Offset: 0x00045CF8
		public static bool operator !=(CViewDirectory left, CViewDirectory right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000E68 RID: 3688
		public AssetDirectory Directory;

		// Token: 0x04000E69 RID: 3689
		public Transform UIContainer;

		// Token: 0x04000E6A RID: 3690
		public Bounds UIBounds;

		// Token: 0x04000E6B RID: 3691
		public Camera UICamera;
	}
}
