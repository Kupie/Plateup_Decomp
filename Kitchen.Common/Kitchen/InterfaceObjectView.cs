using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005B5 RID: 1461
	public abstract class InterfaceObjectView<TV, TR> : ResponsiveObjectView<TV, TR> where TV : IViewData
	{
		// Token: 0x06001172 RID: 4466 RVA: 0x00048597 File Offset: 0x00046797
		protected sealed override void UpdateData(TV data)
		{
			if (!this.HasBeenUpdated)
			{
				this.FirstUpdate(data);
				this.HasBeenUpdated = true;
			}
			this.HandleUpdate(data);
		}

		// Token: 0x06001173 RID: 4467
		protected abstract void HandleUpdate(TV data);

		// Token: 0x06001174 RID: 4468 RVA: 0x000485B6 File Offset: 0x000467B6
		protected virtual void FirstUpdate(TV data)
		{
			this.Container = base.AddContainer(new Vector3(0f, 0f, -3f));
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000485D8 File Offset: 0x000467D8
		protected override T Add<T>(Transform t = null)
		{
			return base.Add<T>((t == null) ? this.Container : t);
		}

		// Token: 0x04000ED2 RID: 3794
		protected bool HasBeenUpdated;

		// Token: 0x04000ED3 RID: 3795
		protected Transform Container;
	}
}
