using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000045 RID: 69
	public abstract class WatchTriggerAchievement<T> : AchievementManager where T : struct, IComponentData
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000441C File Offset: 0x0000261C
		public virtual bool ClearFlag { get; } = true;

		// Token: 0x060000CA RID: 202 RVA: 0x00004424 File Offset: 0x00002624
		protected override void OnUpdate()
		{
			if (base.Has<T>())
			{
				base.Unlock(null);
				if (this.ClearFlag)
				{
					base.Clear<T>();
				}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003FB8 File Offset: 0x000021B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
