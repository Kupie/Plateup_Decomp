using System;

namespace KitchenData
{
	// Token: 0x02000100 RID: 256
	public interface IListLookup<TKey, TValue>
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002CD RID: 717
		TKey Key { get; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002CE RID: 718
		TValue Value { get; }
	}
}
