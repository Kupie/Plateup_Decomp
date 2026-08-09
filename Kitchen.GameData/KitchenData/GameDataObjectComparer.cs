using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x0200007B RID: 123
	public class GameDataObjectComparer : IEqualityComparer<GameDataObject>
	{
		// Token: 0x0600012D RID: 301 RVA: 0x000072FA File Offset: 0x000054FA
		public bool Equals(GameDataObject x, GameDataObject y)
		{
			return x == y || (x != null && y != null && !(x.GetType() != y.GetType()) && x.ID == y.ID);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000732F File Offset: 0x0000552F
		public int GetHashCode(GameDataObject obj)
		{
			return obj.ID;
		}
	}
}
