using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace KitchenData
{
	// Token: 0x0200008E RID: 142
	public abstract class KitchenObject : SerializedScriptableObject
	{
		// Token: 0x06000158 RID: 344 RVA: 0x00007C0B File Offset: 0x00005E0B
		protected override void OnAfterDeserialize()
		{
			KitchenObject.Timers.Add(new ValueTuple<KitchenObject, DateTime>(this, DateTime.Now));
		}

		// Token: 0x040002EE RID: 750
		public static List<ValueTuple<KitchenObject, DateTime>> Timers = new List<ValueTuple<KitchenObject, DateTime>>();

		// Token: 0x040002EF RID: 751
		public static DateTime Start = DateTime.Now;
	}
}
