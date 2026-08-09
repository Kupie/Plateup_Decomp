using System;

namespace KitchenData
{
	// Token: 0x0200001F RID: 31
	public abstract class DataView
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00003367 File Offset: 0x00001567
		public virtual void Initialise(GameData data)
		{
			this.Data = data;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003370 File Offset: 0x00001570
		public virtual void Dispose()
		{
		}

		// Token: 0x040000E6 RID: 230
		protected GameData Data;
	}
}
