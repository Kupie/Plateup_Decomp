using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020006CA RID: 1738
	public struct CMoneyTrackRecord : IComponentData
	{
		// Token: 0x06001381 RID: 4993 RVA: 0x00053D0D File Offset: 0x00051F0D
		public void Add(CMoneyTrackEvent evt)
		{
			this.Add(evt.Identifier, evt.Amount);
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00053D24 File Offset: 0x00051F24
		public void Add(int identifier, int amount)
		{
			if (amount == 0)
			{
				return;
			}
			if (this.Identifiers.Count != this.Amounts.Count)
			{
				Debug.LogWarning("Money tracker out of sync");
				return;
			}
			for (int i = 0; i < this.Identifiers.Count; i++)
			{
				if (this.Identifiers[i] == identifier)
				{
					ref DataObjectList ptr = ref this.Amounts;
					int num = i;
					ptr[num] += amount;
					return;
				}
			}
			this.Identifiers.Add(identifier);
			this.Amounts.Add(amount);
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00053DB0 File Offset: 0x00051FB0
		public int Get(int identifier)
		{
			if (this.Identifiers.Count != this.Amounts.Count)
			{
				Debug.LogWarning("Money tracker out of sync");
				return 0;
			}
			for (int i = 0; i < this.Identifiers.Count; i++)
			{
				if (this.Identifiers[i] == identifier)
				{
					return this.Amounts[i];
				}
			}
			return 0;
		}

		// Token: 0x04001359 RID: 4953
		public int Day;

		// Token: 0x0400135A RID: 4954
		public DataObjectList Identifiers;

		// Token: 0x0400135B RID: 4955
		public DataObjectList Amounts;
	}
}
