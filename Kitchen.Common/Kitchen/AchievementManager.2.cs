using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000E RID: 14
	public abstract class AchievementManager<T> : AchievementManager where T : struct, IComponentData
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00002764 File Offset: 0x00000964
		protected T GetData()
		{
			return base.GetOrCreate<T>();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000276C File Offset: 0x0000096C
		protected void SetData(T data)
		{
			base.Set<T>(data);
		}

		// Token: 0x06000024 RID: 36
		protected abstract void HandleUpdate(ref T data);

		// Token: 0x06000025 RID: 37 RVA: 0x00002778 File Offset: 0x00000978
		protected override void OnUpdate()
		{
			T data = this.GetData();
			this.HandleUpdate(ref data);
			this.SetData(data);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000027A3 File Offset: 0x000009A3
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
