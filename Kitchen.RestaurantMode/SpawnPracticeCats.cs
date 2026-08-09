using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000179 RID: 377
	public class SpawnPracticeCats : GameSystemBase
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0001614C File Offset: 0x0001434C
		protected override void Initialise()
		{
			base.Initialise();
			this.ScheduledCustomers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CScheduledCustomer) }).None(new ComponentType[] { typeof(SpawnPracticeCats.CPracticeCustomer) }) });
			this.ScheduledPracticeCustomers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CScheduledCustomer),
				typeof(SpawnPracticeCats.CPracticeCustomer)
			}) });
			this.CurrentCustomers = base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) });
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(SpawnPracticeCats.CRequestNewPracticeCustomers) });
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00016268 File Offset: 0x00014468
		private void FindCustomerType()
		{
			if (this.GenericCustomerType != null)
			{
				return;
			}
			foreach (CustomerType customerType in base.Data.Get<CustomerType>())
			{
				if (customerType.IsGenericGroup)
				{
					this.GenericCustomerType = customerType;
					break;
				}
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000162D4 File Offset: 0x000144D4
		protected override void OnUpdate()
		{
			this.FindCustomerType();
			if (!base.Has<SPracticeMode>())
			{
				base.EntityManager.DestroyEntity(this.ScheduledPracticeCustomers);
				return;
			}
			base.EntityManager.DestroyEntity(this.ScheduledCustomers);
			if (!this.Requests.IsEmpty || (this.ScheduledCustomers.IsEmpty && this.CurrentCustomers.IsEmpty))
			{
				KitchenParameters parameters = this._SingletonEntityQuery_SKitchenParameters_41.GetSingleton<SKitchenParameters>().Parameters;
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CScheduledCustomer) });
				base.EntityManager.AddComponentData<CScheduledCustomer>(entity, new CScheduledCustomer
				{
					GroupSize = parameters.MaximumGroupSize,
					TimeOfDay = -0.01f,
					IsCat = true
				});
				base.EntityManager.AddComponentData<CCustomerType>(entity, new CCustomerType
				{
					Type = this.GenericCustomerType.ID
				});
				base.EntityManager.DestroyEntity(this.Requests);
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001647B File Offset: 0x0001467B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SKitchenParameters_41 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SKitchenParameters>() });
		}

		// Token: 0x04000388 RID: 904
		private EntityQuery ScheduledCustomers;

		// Token: 0x04000389 RID: 905
		private EntityQuery CurrentCustomers;

		// Token: 0x0400038A RID: 906
		private EntityQuery ScheduledPracticeCustomers;

		// Token: 0x0400038B RID: 907
		private EntityQuery Requests;

		// Token: 0x0400038C RID: 908
		private CustomerType GenericCustomerType;

		// Token: 0x0400038D RID: 909
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SKitchenParameters_41;

		// Token: 0x0200017A RID: 378
		private struct CPracticeCustomer : IComponentData
		{
		}

		// Token: 0x0200017B RID: 379
		public struct CRequestNewPracticeCustomers : IComponentData
		{
		}
	}
}
