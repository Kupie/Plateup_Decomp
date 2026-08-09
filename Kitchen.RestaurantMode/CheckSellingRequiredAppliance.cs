using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D5 RID: 213
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class CheckSellingRequiredAppliance : RestaurantSystem
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		protected override void Initialise()
		{
			base.Initialise();
			this.Unlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
			this.CurrentAppliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CAppliance) }).None(new ComponentType[] { typeof(CDestroyApplianceAtDay) }) });
			this.ParcelsAppliances = base.GetEntityQuery(new ComponentType[] { typeof(CLetterAppliance) });
			this.UnsellableAppliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CUnsellableAppliance),
				typeof(CPosition)
			}).None(new ComponentType[] { typeof(CHeldAppliance) }) });
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000C52C File Offset: 0x0000A72C
		public static bool IsMissingCleaningProcess(NativeArray<CAppliance> current_appliances, NativeArray<CLetterAppliance> current_parcels = default(NativeArray<CLetterAppliance>))
		{
			foreach (CAppliance cappliance in current_appliances)
			{
				Appliance appliance;
				if (GameData.Main.TryGet<Appliance>(cappliance, out appliance, true))
				{
					foreach (Appliance.ApplianceProcesses applianceProcesses in appliance.Processes)
					{
						if (applianceProcesses.Validity != ProcessValidity.DoesNotRegister && AssetReference.MustHaveOneOfProcesses.Contains(applianceProcesses.Process.ID))
						{
							return false;
						}
					}
				}
			}
			if (current_parcels.IsCreated)
			{
				foreach (CLetterAppliance cletterAppliance in current_parcels)
				{
					Appliance appliance2;
					if (GameData.Main.TryGet<Appliance>(cletterAppliance.ApplianceID, out appliance2, true))
					{
						foreach (Appliance.ApplianceProcesses applianceProcesses2 in appliance2.Processes)
						{
							if (applianceProcesses2.Validity != ProcessValidity.DoesNotRegister && AssetReference.MustHaveOneOfProcesses.Contains(applianceProcesses2.Process.ID))
							{
								return false;
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		protected override void OnUpdate()
		{
			GameData data = base.Data;
			using (NativeArray<Entity> nativeArray = this.Unlocks.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CAppliance> nativeArray2 = this.CurrentAppliances.ToComponentDataArray<CAppliance>(Allocator.Temp))
				{
					HashSet<Process> hashSet = new HashSet<Process>();
					new HashSet<int>();
					bool flag = false;
					bool flag2 = false;
					foreach (Entity entity in nativeArray)
					{
						Dish dish;
						if (base.Data.TryGet<Dish>(base.GetComponent<CProgressionUnlock>(entity).ID, out dish, false))
						{
							if (dish.RequiresCleaning)
							{
								flag = true;
								using (List<Dish.MenuItem>.Enumerator enumerator2 = dish.UnlocksMenuItems.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										if (enumerator2.Current.Phase == MenuPhase.Main)
										{
											flag2 = true;
										}
									}
								}
							}
							foreach (Process process in dish.RequiredProcesses)
							{
								hashSet.Add((process.IsPseudoprocessFor == null) ? process : process.IsPseudoprocessFor);
							}
						}
					}
					foreach (CAppliance cappliance in nativeArray2)
					{
						Appliance appliance;
						if (data.TryGet<Appliance>(cappliance, out appliance, true))
						{
							foreach (Appliance.ApplianceProcesses applianceProcesses in appliance.Processes)
							{
								if (applianceProcesses.Validity != ProcessValidity.DoesNotRegister)
								{
									hashSet.Remove(applianceProcesses.Process);
								}
							}
						}
					}
					NativeArray<CLetterAppliance> nativeArray3 = this.ParcelsAppliances.ToComponentDataArray<CLetterAppliance>(Allocator.Temp);
					foreach (CLetterAppliance cletterAppliance in nativeArray3)
					{
						Appliance appliance2;
						if (cletterAppliance.ApplianceID != 0 && data.TryGet<Appliance>(cletterAppliance.ApplianceID, out appliance2, true))
						{
							foreach (Appliance.ApplianceProcesses applianceProcesses2 in appliance2.Processes)
							{
								if (applianceProcesses2.Validity != ProcessValidity.DoesNotRegister)
								{
									hashSet.Remove(applianceProcesses2.Process);
								}
							}
						}
					}
					nativeArray3.Dispose();
					using (NativeArray<CPosition> nativeArray4 = this.UnsellableAppliances.ToComponentDataArray<CPosition>(Allocator.Temp))
					{
						bool flag3 = false;
						foreach (CPosition cposition in nativeArray4)
						{
							flag3 |= LayoutHelpers.IsOutsidePlayable(base.TileManager.GetTile(cposition).Type);
							if (flag3)
							{
								break;
							}
						}
						if ((flag && CheckSellingRequiredAppliance.IsMissingCleaningProcess(nativeArray2, default(NativeArray<CLetterAppliance>)) && flag2) || hashSet.Count > 0 || flag3)
						{
							base.Set<CheckSellingRequiredAppliance.SWarning>();
						}
						else
						{
							base.Clear<CheckSellingRequiredAppliance.SWarning>();
						}
					}
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001DB RID: 475
		private EntityQuery Unlocks;

		// Token: 0x040001DC RID: 476
		private EntityQuery CurrentAppliances;

		// Token: 0x040001DD RID: 477
		private EntityQuery ParcelsAppliances;

		// Token: 0x040001DE RID: 478
		private EntityQuery Slots;

		// Token: 0x040001DF RID: 479
		private EntityQuery UnsellableAppliances;

		// Token: 0x020000D6 RID: 214
		public struct SWarning : IComponentData
		{
		}
	}
}
