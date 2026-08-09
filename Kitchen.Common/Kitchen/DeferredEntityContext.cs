using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004C5 RID: 1221
	public struct DeferredEntityContext : IDisposable
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0003C681 File Offset: 0x0003A881
		public EntityContext Context
		{
			get
			{
				if (this.IsInitialised)
				{
					return this._Context;
				}
				this.IsInitialised = true;
				this._Context = EntityContext.WithTemporaryBuffer(this.Manager);
				return this._Context;
			}
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0003C6B0 File Offset: 0x0003A8B0
		public DeferredEntityContext(EntityManager manager)
		{
			this.Manager = manager;
			this.IsInitialised = false;
			this._Context = default(EntityContext);
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0003C6CC File Offset: 0x0003A8CC
		public void Dispose()
		{
			if (this.IsInitialised)
			{
				this._Context.Dispose();
			}
		}

		// Token: 0x04000C55 RID: 3157
		private EntityManager Manager;

		// Token: 0x04000C56 RID: 3158
		private EntityContext _Context;

		// Token: 0x04000C57 RID: 3159
		private bool IsInitialised;
	}
}
