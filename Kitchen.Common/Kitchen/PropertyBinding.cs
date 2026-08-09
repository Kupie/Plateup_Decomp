using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x020005A2 RID: 1442
	public class PropertyBinding<T>
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00048324 File Offset: 0x00046524
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x0004832C File Offset: 0x0004652C
		public T Value
		{
			get
			{
				return this._Value;
			}
			set
			{
				if (EqualityComparer<T>.Default.Equals(this._Value, value))
				{
					return;
				}
				if (!this.Validate())
				{
					return;
				}
				this._Value = value;
				this.Update(this._Value);
			}
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00048368 File Offset: 0x00046568
		public PropertyBinding(Action<T> update, T value = default(T))
		{
			this.Update = update;
			this._Value = value;
			this.Validate = () => true;
		}

		// Token: 0x04000EC6 RID: 3782
		protected T _Value;

		// Token: 0x04000EC7 RID: 3783
		protected Action<T> Update;

		// Token: 0x04000EC8 RID: 3784
		protected Func<bool> Validate;
	}
}
