using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000FF RID: 255
	public class CreatePets : FranchiseFirstFrameSystem
	{
		// Token: 0x060002CB RID: 715 RVA: 0x000117D2 File Offset: 0x0000F9D2
		protected override void OnUpdate()
		{
			this.NewGroup(base.GetCommandBuffer(ECB.End));
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000117E4 File Offset: 0x0000F9E4
		protected void NewGroup(EntityCommandBuffer ecb)
		{
			Entity entity = ecb.CreateEntity(this.DefaultArchetype);
			ecb.AddComponent<CCustomerGroup>(entity);
			ecb.AddComponent<CPosition>(entity);
			ecb.AddComponent<CPatience>(entity, new CPatience(PatienceReason.Seating));
			ecb.AddComponent<CCustomerSettings>(entity, new CCustomerSettings
			{
				BasePatience = PatienceValues.Default,
				Patience = PatienceValues.Default,
				BaseOrdering = OrderingValues.Default,
				Ordering = OrderingValues.Default
			});
			ecb.AddComponent<CGroupWait>(entity);
			ecb.AddComponent<CGroupMealPhase>(entity, new CGroupMealPhase
			{
				Phase = MenuPhase.Starter
			});
			ecb.AddComponent<CGroupReward>(entity);
			ecb.AddBuffer<CGroupMember>(entity);
			for (int i = 0; i < 2; i++)
			{
				ecb.AppendToBuffer<CGroupMember>(entity, this.NewCustomer(ecb, entity));
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x000118B4 File Offset: 0x0000FAB4
		protected Entity NewCustomer(EntityCommandBuffer ecb, Entity group)
		{
			Entity entity = ecb.CreateEntity(this.DefaultArchetype);
			ecb.AddComponent<CCustomer>(entity, new CCustomer
			{
				Scale = 1f,
				Speed = 1f
			});
			ecb.AddComponent<CCustomerState>(entity, new CCustomerState
			{
				CurrentState = CCustomerState.State.Normal
			});
			ecb.AddComponent<CBelongsToGroup>(entity, new CBelongsToGroup
			{
				Group = group
			});
			ecb.AddComponent<CCanBePetted>(entity, default(CCanBePetted));
			ecb.AddComponent<CIsInteractive>(entity, default(CIsInteractive));
			ecb.AddComponent<CPosition>(entity, new CPosition(new Vector3(5f, 0f, (float)global::UnityEngine.Random.Range(-2, 7))));
			ecb.AddComponent<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.CustomerCat,
				PhysicsDriven = true
			});
			return entity;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
