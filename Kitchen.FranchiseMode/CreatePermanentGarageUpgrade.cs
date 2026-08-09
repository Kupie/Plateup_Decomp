using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000F2 RID: 242
	public class CreatePermanentGarageUpgrade : FranchiseSystem
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x00010758 File Offset: 0x0000E958
		protected override void Initialise()
		{
			base.Initialise();
			this.Crates = base.GetEntityQuery(new ComponentType[] { typeof(CCrateAppliance) });
			this.Upgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeHasGarage) });
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000107BC File Offset: 0x0000E9BC
		protected override void OnUpdate()
		{
			if (this.Crates.IsEmpty || !this.Upgrades.IsEmpty)
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CUpgrade),
				typeof(CPersistThroughSceneChanges)
			});
			base.EntityManager.AddComponentData<CUpgrade>(entity, new CUpgrade
			{
				ID = AssetReference.PermanentGarageUpgrade
			});
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400027A RID: 634
		private EntityQuery Crates;

		// Token: 0x0400027B RID: 635
		private EntityQuery Upgrades;
	}
}
