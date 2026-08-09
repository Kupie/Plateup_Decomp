using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000044 RID: 68
	public abstract class WatchCountAchievement<T> : AchievementRequiresEndDay<T> where T : struct, IComponentData, IAchievementSatisfied
	{
		// Token: 0x060000C1 RID: 193
		protected abstract EntityQuery GetQuery();

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000C2 RID: 194
		protected abstract int RequiredCount { get; }

		// Token: 0x060000C3 RID: 195 RVA: 0x000043B5 File Offset: 0x000025B5
		protected override void Initialise()
		{
			base.Initialise();
			this.CountEnts = this.GetQuery();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000043C9 File Offset: 0x000025C9
		protected override bool IsSatisfied(T data)
		{
			return data.IsSatisfied;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void Reset(ref T data)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000043D8 File Offset: 0x000025D8
		protected override void Check(ref T data)
		{
			data.IsSatisfied = !this.CountEnts.IsEmpty && this.CountEnts.CalculateEntityCount() >= this.RequiredCount;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004414 File Offset: 0x00002614
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000092 RID: 146
		private EntityQuery CountEnts;
	}
}
