using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005A8 RID: 1448
	public class GameObjectListBinding<T> : PropertyBinding<T>
	{
		// Token: 0x06001160 RID: 4448 RVA: 0x00048484 File Offset: 0x00046684
		public GameObjectListBinding(List<GameObject> targets, Action<T> update, T value = default(T))
			: base(update, value)
		{
			this.Validate = delegate
			{
				using (List<GameObject>.Enumerator enumerator = targets.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							return false;
						}
					}
				}
				return true;
			};
		}
	}
}
