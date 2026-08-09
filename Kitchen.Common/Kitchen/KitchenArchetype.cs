using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004E3 RID: 1251
	public class KitchenArchetype
	{
		// Token: 0x06000E80 RID: 3712 RVA: 0x0003E4B6 File Offset: 0x0003C6B6
		public KitchenArchetype(params ComponentType[] componentList)
		{
			this.ComponentList = componentList;
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0003E4C8 File Offset: 0x0003C6C8
		public KitchenArchetype(KitchenArchetype parent, params ComponentType[] componentList)
		{
			this.ComponentList = new ComponentType[parent.ComponentList.Length + componentList.Length];
			parent.ComponentList.CopyTo(this.ComponentList, 0);
			componentList.CopyTo(this.ComponentList, parent.ComponentList.Length);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0003E518 File Offset: 0x0003C718
		public static implicit operator ComponentType[](KitchenArchetype a)
		{
			return a.ComponentList;
		}

		// Token: 0x04000C7C RID: 3196
		public ComponentType[] ComponentList;
	}
}
