using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006A7 RID: 1703
	[UpdateInGroup(typeof(GameTransitionsCreateGroup))]
	public class ManageParameters : GameSystemBase
	{
		// Token: 0x0600134D RID: 4941 RVA: 0x000530A8 File Offset: 0x000512A8
		protected override void Initialise()
		{
			base.Initialise();
			this.Starters = base.GetEntityQuery(new ComponentType[] { typeof(CMenuItemStarter) });
			this.Desserts = base.GetEntityQuery(new ComponentType[] { typeof(CMenuItemDessert) });
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0005310C File Offset: 0x0005130C
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SKitchenParameters>())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SKitchenParameters) });
				base.EntityManager.SetComponentData<SKitchenParameters>(entity, new SKitchenParameters
				{
					Parameters = KitchenParameters.Defaults
				});
			}
			SKitchenParameters orCreate = base.GetOrCreate<SKitchenParameters>();
			orCreate.Parameters.CurrentCourses = 1 + (this.Starters.IsEmpty ? 0 : 1) + (this.Desserts.IsEmpty ? 0 : 1);
			base.Set<SKitchenParameters>(orCreate);
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04001318 RID: 4888
		private EntityQuery Starters;

		// Token: 0x04001319 RID: 4889
		private EntityQuery Desserts;
	}
}
