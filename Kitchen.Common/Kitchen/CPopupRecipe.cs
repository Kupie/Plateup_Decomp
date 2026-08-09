using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000138 RID: 312
	[MessagePackObject(false)]
	[Serializable]
	public struct CPopupRecipe : IManagedPopupData, IComponentData
	{
		// Token: 0x04000330 RID: 816
		[Key(0)]
		public int ID;
	}
}
