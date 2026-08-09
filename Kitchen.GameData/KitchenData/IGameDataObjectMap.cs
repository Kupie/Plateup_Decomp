using System;

namespace KitchenData
{
	// Token: 0x0200002E RID: 46
	public interface IGameDataObjectMap
	{
		// Token: 0x06000070 RID: 112
		T Get<T>(int id) where T : GameDataObject;

		// Token: 0x06000071 RID: 113
		T Get<T>(T obj) where T : GameDataObject;
	}
}
