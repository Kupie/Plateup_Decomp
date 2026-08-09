using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000130 RID: 304
	[Serializable]
	public struct CPopup : IComponentData
	{
		// Token: 0x04000325 RID: 805
		public int Priority;

		// Token: 0x04000326 RID: 806
		public bool Dismiss;
	}
}
