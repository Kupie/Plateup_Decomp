using System;

namespace Kitchen
{
	// Token: 0x020005B3 RID: 1459
	public abstract class UpdatableObjectView<T> : GenericObjectView, IUpdatableObject where T : IViewData
	{
		// Token: 0x0600116C RID: 4460
		protected abstract void UpdateData(T data);

		// Token: 0x0600116D RID: 4461 RVA: 0x00048560 File Offset: 0x00046760
		public virtual void UpdateData(IViewData data)
		{
			if (data is T)
			{
				T t = (T)((object)data);
				this.UpdateData(t);
			}
		}
	}
}
