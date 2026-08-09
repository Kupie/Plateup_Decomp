using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200002C RID: 44
	public abstract class AchievementRequiresEndDay<T> : AchievementManager<T> where T : struct, IComponentData
	{
		// Token: 0x06000074 RID: 116
		protected abstract bool IsSatisfied(T data);

		// Token: 0x06000075 RID: 117
		protected abstract void Reset(ref T data);

		// Token: 0x06000076 RID: 118
		protected abstract void Check(ref T data);

		// Token: 0x06000077 RID: 119 RVA: 0x000035AC File Offset: 0x000017AC
		protected override void HandleUpdate(ref T data)
		{
			if (!base.Has<SIsNightTime>())
			{
				this.Check(ref data);
				return;
			}
			if (this.IsSatisfied(data))
			{
				base.Unlock(null);
				this.Reset(ref data);
				return;
			}
			this.Reset(ref data);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000035EA File Offset: 0x000017EA
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
