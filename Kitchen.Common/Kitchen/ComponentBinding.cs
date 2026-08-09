using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005A4 RID: 1444
	public class ComponentBinding<T> : PropertyBinding<T>
	{
		// Token: 0x0600115A RID: 4442 RVA: 0x000483B0 File Offset: 0x000465B0
		public ComponentBinding(Component target, Action<T> update, T value = default(T))
			: base(update, value)
		{
			this.Validate = () => target != null;
		}
	}
}
