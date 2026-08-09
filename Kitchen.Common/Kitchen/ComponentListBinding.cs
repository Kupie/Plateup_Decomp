using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005A6 RID: 1446
	public class ComponentListBinding<T> : PropertyBinding<T>
	{
		// Token: 0x0600115D RID: 4445 RVA: 0x000483F4 File Offset: 0x000465F4
		public ComponentListBinding(List<Component> targets, Action<T> update, T value = default(T))
			: base(update, value)
		{
			this.Validate = delegate
			{
				using (List<Component>.Enumerator enumerator = targets.GetEnumerator())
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
