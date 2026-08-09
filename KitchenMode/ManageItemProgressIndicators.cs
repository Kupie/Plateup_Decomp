using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200059E RID: 1438
	public class ManageItemProgressIndicators : IndicatorManager
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00044549 File Offset: 0x00042749
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.ProgressView;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x00002827 File Offset: 0x00000A27
		protected override ViewMode ViewMode
		{
			get
			{
				return ViewMode.World;
			}
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x000447BC File Offset: 0x000429BC
		protected override EntityQuery GetCandidateQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CItem) });
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x000447E0 File Offset: 0x000429E0
		protected override bool ShouldHaveIndicator(Entity candidate)
		{
			if (!base.Has<CItemUndergoingProcess>(candidate))
			{
				return false;
			}
			CHeldBy cheldBy;
			if (base.Require<CHeldBy>(candidate, out cheldBy))
			{
				if (base.Has<CIsOnFire>(cheldBy))
				{
					return false;
				}
				if (base.Has<CHideHeldProgressIndicator>(cheldBy))
				{
					return false;
				}
				if (base.Has<CPlayer>(cheldBy))
				{
					return false;
				}
			}
			return !base.Has<CHideProgressIndicator>(candidate) && !base.Has<CStoredBy>(candidate);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0004484C File Offset: 0x00042A4C
		protected override Entity CreateIndicator(Entity source)
		{
			Entity entity = base.CreateIndicator(source);
			base.EntityManager.AddComponent<CProgressIndicator>(entity);
			base.EntityManager.AddComponent<CPosition>(entity);
			this.UpdateIndicator(entity, source);
			return entity;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0004488C File Offset: 0x00042A8C
		protected override void UpdateIndicator(Entity indicator, Entity source)
		{
			CItemUndergoingProcess citemUndergoingProcess;
			if (!base.Require<CItemUndergoingProcess>(source, out citemUndergoingProcess))
			{
				return;
			}
			CHeldBy cheldBy;
			if (!base.Require<CHeldBy>(source, out cheldBy))
			{
				return;
			}
			CPosition cposition;
			if (!base.Require<CPosition>(cheldBy, out cposition))
			{
				return;
			}
			base.UpdateIndicator(indicator, source);
			base.EntityManager.SetComponentData<CProgressIndicator>(indicator, new CProgressIndicator
			{
				IsBad = citemUndergoingProcess.IsBad,
				Process = citemUndergoingProcess.Process,
				Progress = citemUndergoingProcess.Progress,
				IsUnknownLength = base.Has<CObfuscateProgressIndicator>(source),
				CurrentChange = citemUndergoingProcess.CurrentChange
			});
			base.EntityManager.SetComponentData<CPosition>(indicator, new CPosition(cposition));
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x0000B932 File Offset: 0x00009B32
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
