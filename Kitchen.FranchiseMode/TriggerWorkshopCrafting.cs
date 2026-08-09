using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017E RID: 382
	public class TriggerWorkshopCrafting : InteractionSystem
	{
		// Token: 0x0600045E RID: 1118 RVA: 0x0001918C File Offset: 0x0001738C
		protected override void Initialise()
		{
			base.Initialise();
			this.Inputs = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemHolder),
				typeof(CWorkshopInput)
			});
			this.Machines = base.GetEntityQuery(new ComponentType[] { typeof(CWorkshopMachine) });
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00019205 File Offset: 0x00017405
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			this.MachineArray = this.Machines.ToEntityArray(Allocator.TempJob);
			return true;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00019221 File Offset: 0x00017421
		protected override void AfterRun()
		{
			base.AfterRun();
			this.MachineArray.Dispose();
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00019234 File Offset: 0x00017434
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Has<CWorkshopActivateButton>(data.Target))
			{
				return false;
			}
			if (!base.Require<SWorkshopOutput>(out this.Output) || !this.Output.IsReady)
			{
				return false;
			}
			this.OutputPedestal = base.GetEntity<SWorkshopOutput>();
			CItemHolder citemHolder;
			return base.Require<CItemHolder>(this.OutputPedestal, out citemHolder) && !(citemHolder.HeldItem != default(Entity));
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000192A4 File Offset: 0x000174A4
		protected override void Perform(ref InteractionData data)
		{
			Entity entity = data.Context.CreateEntity();
			Appliance appliance;
			if (!base.Data.TryGet<Appliance>(this.Output.OutputAppliance, out appliance, false))
			{
				return;
			}
			data.Context.Set<CUpgrade>(entity, new CUpgrade
			{
				ID = this.Output.OutputAppliance
			});
			data.Context.Set<CPersistentItemSlot>(entity, new CPersistentItemSlot
			{
				SlotID = -4
			});
			data.Context.Set<CPersistThroughSceneChanges>(entity, default(CPersistThroughSceneChanges));
			using (NativeArray<CItemHolder> nativeArray = this.Inputs.ToComponentDataArray<CItemHolder>(Allocator.Temp))
			{
				using (NativeArray<CWorkshopInput> nativeArray2 = this.Inputs.ToComponentDataArray<CWorkshopInput>(Allocator.Temp))
				{
					for (int i = 0; i < nativeArray.Length; i++)
					{
						CItemHolder citemHolder = nativeArray[i];
						int index = nativeArray2[i].Index;
						CCrateAppliance ccrateAppliance;
						if (base.Require<CCrateAppliance>(citemHolder.HeldItem, out ccrateAppliance))
						{
							this.InputItems[index] = ccrateAppliance.Appliance;
						}
						else
						{
							this.InputItems[index] = 0;
						}
						if (base.Has<CHeldBy>(citemHolder.HeldItem))
						{
							data.Context.Destroy(citemHolder.HeldItem);
						}
					}
					base.Set<SWorkshopOutput>(new SWorkshopOutput
					{
						IsReady = false,
						OutputAppliance = 0,
						Nonce = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue)
					});
					foreach (Entity entity2 in this.MachineArray)
					{
						base.EntityManager.SetComponentData<CWorkshopMachine>(entity2, new CWorkshopMachine
						{
							Item1 = this.InputItems[0],
							Item2 = this.InputItems[1],
							Item3 = this.InputItems[2],
							Nonce = global::UnityEngine.Random.Range(int.MinValue, int.MaxValue)
						});
					}
					Entity entity3 = data.Context.CreateEntity();
					data.Context.Set<CRequestSave>(entity3, new CRequestSave
					{
						SaveType = SaveType.Auto
					});
				}
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000059A7 File Offset: 0x00003BA7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000433 RID: 1075
		private SWorkshopOutput Output;

		// Token: 0x04000434 RID: 1076
		private Entity OutputPedestal;

		// Token: 0x04000435 RID: 1077
		private EntityQuery Inputs;

		// Token: 0x04000436 RID: 1078
		private EntityQuery Machines;

		// Token: 0x04000437 RID: 1079
		private NativeArray<Entity> MachineArray;

		// Token: 0x04000438 RID: 1080
		private int[] InputItems = new int[3];
	}
}
