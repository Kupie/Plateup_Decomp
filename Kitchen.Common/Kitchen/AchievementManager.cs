using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000D RID: 13
	public abstract class AchievementManager : GenericSystemBase, IAchievementSystem
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001C RID: 28
		protected abstract string Identifier { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002669 File Offset: 0x00000869
		protected bool IsUnlocked
		{
			get
			{
				return Achievements.Has(this.Identifier);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool SkipRateLimit
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000267C File Offset: 0x0000087C
		protected void Unlock(string id = null)
		{
			if (id == null)
			{
				id = this.Identifier;
			}
			if (!this.SkipRateLimit && this.LastAchieveTime > base.Time.TotalTime - 20f)
			{
				return;
			}
			this.LastAchieveTime = base.Time.TotalTime;
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(CAchievementUnlockEvent)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.AchievementEvent
			});
			base.EntityManager.SetComponentData<CAchievementUnlockEvent>(entity, new CAchievementUnlockEvent
			{
				Name = id
			});
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000014 RID: 20
		private float LastAchieveTime;
	}
}
