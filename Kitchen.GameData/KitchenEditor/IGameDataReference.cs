using System;
using KitchenData;

namespace KitchenEditor
{
	// Token: 0x0200000B RID: 11
	public interface IGameDataReference
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13
		GameDataObject RefersTo { get; }
	}
}
