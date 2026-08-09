using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200018C RID: 396
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	[UpdateAfter(typeof(HandleNewDish))]
	[UpdateAfter(typeof(HandleNewIngredients))]
	[UpdateAfter(typeof(CheckSellingRequiredAppliance))]
	public class GrantNecessaryAppliances : NightSystem
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x0001702C File Offset: 0x0001522C
		protected override void Initialise()
		{
			base.Initialise();
			this.Tables = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAppliance),
				typeof(CApplianceTable)
			});
			this.SoldProviders = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAppliance),
				typeof(CItemProvider),
				typeof(CDestroyApplianceAtDay)
			});
			this.UnsoldProviders = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CAppliance),
				typeof(CItemProvider)
			}).None(new ComponentType[] { typeof(CDestroyApplianceAtDay) }) });
			this.Appliances = base.GetEntityQuery(new ComponentType[] { typeof(CAppliance) });
			this.Unlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
			this.Parcels = base.GetEntityQuery(new ComponentType[] { typeof(CLetterAppliance) });
			this.IngredientParcels = base.GetEntityQuery(new ComponentType[] { typeof(CLetterIngredient) });
			this.CreateAppliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CNeedsNewIngredient)
			}) });
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(GrantNecessaryAppliances.CRequest) });
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00017268 File Offset: 0x00015468
		protected override void OnUpdate()
		{
			if (!this.CreateAppliances.IsEmpty)
			{
				return;
			}
			int maximumGroupSize = base.GetOrDefault<SKitchenParameters>().Parameters.MaximumGroupSize;
			int num = 0;
			if (this.MaxTableSize() < maximumGroupSize)
			{
				List<Vector3> postTiles = base.GetPostTiles(false);
				Vector3 parcelTile = this.GetParcelTile(postTiles, ref num);
				PostHelpers.CreateApplianceParcel(base.EntityManager, parcelTile, this.GetWeakVariantIfNecessary(AssetReference.Table));
			}
			using (NativeArray<CProgressionUnlock> nativeArray = this.Unlocks.ToComponentDataArray<CProgressionUnlock>(Allocator.Temp))
			{
				bool flag = false;
				bool flag2 = false;
				foreach (CProgressionUnlock cprogressionUnlock in nativeArray)
				{
					Dish dish;
					if (base.Data.TryGet<Dish>(cprogressionUnlock.ID, out dish, false))
					{
						if (dish.RequiresCleaning)
						{
							flag = true;
						}
						if (!dish.IsMainThatDoesNotNeedPlates)
						{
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
					}
				}
				if (flag2)
				{
					ValueTuple<int, int> valueTuple = this.TotalPlates();
					if (valueTuple.Item2 < maximumGroupSize)
					{
						List<Vector3> postTiles2 = base.GetPostTiles(false);
						Vector3 parcelTile2 = this.GetParcelTile(postTiles2, ref num);
						Item item;
						if (GameData.Main.TryGet<Item>(AssetReference.Plate, out item, false) && item.DedicatedProvider != null)
						{
							PostHelpers.CreateApplianceParcel(base.EntityManager, parcelTile2, this.GetWeakVariantIfNecessary(item.DedicatedProvider.ID));
						}
					}
					else if (valueTuple.Item1 < maximumGroupSize)
					{
						base.Set<CheckSellingRequiredAppliance.SWarning>();
					}
				}
				if (flag && this.HasNoCleaningProcess())
				{
					List<Vector3> postTiles3 = base.GetPostTiles(false);
					Vector3 parcelTile3 = this.GetParcelTile(postTiles3, ref num);
					PostHelpers.CreateApplianceParcel(base.EntityManager, parcelTile3, this.GetWeakVariantIfNecessary(AssetReference.Sink));
				}
				using (EntityLookup<GrantNecessaryAppliances.CRequest, NullType, NullType> entityLookup = EntityLookup.Create<GrantNecessaryAppliances.CRequest>(this.Requests))
				{
					if (entityLookup.Count > 0)
					{
						List<Vector3> postTiles4 = base.GetPostTiles(false);
						foreach (EntityData<GrantNecessaryAppliances.CRequest, NullType, NullType> entityData in entityLookup.Iterate())
						{
							Vector3 parcelTile4 = this.GetParcelTile(postTiles4, ref num);
							PostHelpers.CreateApplianceParcel(base.EntityManager, parcelTile4, entityData.Value1.ID);
						}
						base.EntityManager.DestroyEntity(this.Requests);
					}
				}
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00017530 File Offset: 0x00015730
		private int GetWeakVariantIfNecessary(int app)
		{
			Appliance appliance;
			if (base.HasStatus(RestaurantStatus.HeatWeakStartingAppliances) && GameData.Main.TryGet<Appliance>(app, out appliance, false) && appliance.WeakVariant)
			{
				return appliance.WeakVariant.ID;
			}
			return app;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00017574 File Offset: 0x00015774
		private bool HasNoCleaningProcess()
		{
			bool flag;
			using (NativeArray<CAppliance> nativeArray = this.Appliances.ToComponentDataArray<CAppliance>(Allocator.Temp))
			{
				using (NativeArray<CLetterAppliance> nativeArray2 = this.Parcels.ToComponentDataArray<CLetterAppliance>(Allocator.Temp))
				{
					flag = CheckSellingRequiredAppliance.IsMissingCleaningProcess(nativeArray, nativeArray2);
				}
			}
			return flag;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000175E0 File Offset: 0x000157E0
		private Vector3 GetParcelTile(List<Vector3> tiles, ref int offset)
		{
			Vector3 vector = Vector3.zero;
			bool flag = false;
			while (!flag && offset < tiles.Count)
			{
				int num = offset;
				offset = num + 1;
				vector = tiles[num];
				if (base.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity) && !base.TileManager.GetTile(vector).HasFeature)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return vector;
			}
			return base.GetFallbackTile();
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001765C File Offset: 0x0001585C
		[return: TupleElementNames(new string[] { "unsold", "total" })]
		private ValueTuple<int, int> TotalPlates()
		{
			this.ProvidersOfType.Clear();
			ValueTuple<int, int> valueTuple;
			using (NativeArray<CAppliance> nativeArray = this.SoldProviders.ToComponentDataArray<CAppliance>(Allocator.Temp))
			{
				using (NativeArray<CAppliance> nativeArray2 = this.UnsoldProviders.ToComponentDataArray<CAppliance>(Allocator.Temp))
				{
					using (NativeArray<CLetterAppliance> nativeArray3 = this.Parcels.ToComponentDataArray<CLetterAppliance>(Allocator.Temp))
					{
						using (NativeArray<CLetterIngredient> nativeArray4 = this.IngredientParcels.ToComponentDataArray<CLetterIngredient>(Allocator.Temp))
						{
							foreach (CAppliance cappliance in nativeArray)
							{
								this.Add(this.ProvidersOfType, cappliance.ID, false);
							}
							foreach (CAppliance cappliance2 in nativeArray2)
							{
								this.Add(this.ProvidersOfType, cappliance2.ID, true);
							}
							foreach (CLetterAppliance cletterAppliance in nativeArray3)
							{
								this.Add(this.ProvidersOfType, cletterAppliance.ApplianceID, true);
							}
							foreach (CLetterIngredient cletterIngredient in nativeArray4)
							{
								Item item;
								if (GameData.Main.TryGet<Item>(cletterIngredient.IngredientID, out item, false) && item.DedicatedProvider != null)
								{
									this.Add(this.ProvidersOfType, item.DedicatedProvider.ID, true);
								}
							}
							int num = 0;
							int num2 = 0;
							foreach (KeyValuePair<int, ValueTuple<int, int>> keyValuePair in this.ProvidersOfType)
							{
								Appliance appliance;
								CItemProvider citemProvider;
								if (keyValuePair.Value.Item2 > 0 && GameData.Main.TryGet<Appliance>(keyValuePair.Key, out appliance, false) && appliance.GetProperty<CItemProvider>(out citemProvider) && citemProvider.DefaultProvidedItem == AssetReference.Plate)
								{
									num += citemProvider.Maximum * keyValuePair.Value.Item1;
									num2 += citemProvider.Maximum * keyValuePair.Value.Item2;
								}
							}
							valueTuple = new ValueTuple<int, int>(num, num2);
						}
					}
				}
			}
			return valueTuple;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000179A4 File Offset: 0x00015BA4
		private int MaxTableSize()
		{
			this.TablesOfType.Clear();
			int num2;
			using (NativeArray<CAppliance> nativeArray = this.Tables.ToComponentDataArray<CAppliance>(Allocator.Temp))
			{
				using (NativeArray<CLetterAppliance> nativeArray2 = this.Parcels.ToComponentDataArray<CLetterAppliance>(Allocator.Temp))
				{
					foreach (CAppliance cappliance in nativeArray)
					{
						this.Add(this.TablesOfType, cappliance.ID);
					}
					foreach (CLetterAppliance cletterAppliance in nativeArray2)
					{
						this.Add(this.TablesOfType, cletterAppliance.ApplianceID);
					}
					int num = 0;
					foreach (KeyValuePair<int, int> keyValuePair in this.TablesOfType)
					{
						Appliance appliance;
						CApplianceTable capplianceTable;
						if (keyValuePair.Value > 0 && GameData.Main.TryGet<Appliance>(keyValuePair.Key, out appliance, false) && appliance.GetProperty<CApplianceTable>(out capplianceTable) && !capplianceTable.IsWaitingTable)
						{
							num = Mathf.Max(this.GetMaxSeats(capplianceTable.MaxSeats, keyValuePair.Value, !capplianceTable.IsIndividualTable), num);
						}
					}
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00017B80 File Offset: 0x00015D80
		private int GetMaxSeats(int per_table, int table_count, bool can_combine)
		{
			if (!can_combine || table_count == 1)
			{
				return per_table;
			}
			if (table_count == 2)
			{
				return Mathf.Clamp(per_table, 0, 3) * 2;
			}
			return Mathf.Clamp(per_table, 0, 3) * 2 + Mathf.Clamp(per_table, 0, 2) * (table_count - 2);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00017BB4 File Offset: 0x00015DB4
		private void Add(Dictionary<int, int> dict, int key)
		{
			int num;
			if (!dict.TryGetValue(key, out num))
			{
				dict[key] = 0;
			}
			dict[key] = num + 1;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00017BE0 File Offset: 0x00015DE0
		private void Add(Dictionary<int, ValueTuple<int, int>> dict, int key, bool is_unsold)
		{
			ValueTuple<int, int> valueTuple;
			if (!dict.TryGetValue(key, out valueTuple))
			{
				dict[key] = new ValueTuple<int, int>(0, 0);
			}
			dict[key] = new ValueTuple<int, int>(valueTuple.Item1 + (is_unsold ? 1 : 0), valueTuple.Item2 + 1);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040003BD RID: 957
		private EntityQuery Tables;

		// Token: 0x040003BE RID: 958
		private EntityQuery SoldProviders;

		// Token: 0x040003BF RID: 959
		private EntityQuery UnsoldProviders;

		// Token: 0x040003C0 RID: 960
		private EntityQuery Appliances;

		// Token: 0x040003C1 RID: 961
		private EntityQuery Parcels;

		// Token: 0x040003C2 RID: 962
		private EntityQuery IngredientParcels;

		// Token: 0x040003C3 RID: 963
		private EntityQuery Unlocks;

		// Token: 0x040003C4 RID: 964
		private EntityQuery CreateAppliances;

		// Token: 0x040003C5 RID: 965
		private EntityQuery Requests;

		// Token: 0x040003C6 RID: 966
		private Dictionary<int, ValueTuple<int, int>> ProvidersOfType = new Dictionary<int, ValueTuple<int, int>>();

		// Token: 0x040003C7 RID: 967
		private Dictionary<int, int> TablesOfType = new Dictionary<int, int>();

		// Token: 0x0200018D RID: 397
		public struct CRequest : IComponentData
		{
			// Token: 0x040003C8 RID: 968
			public int ID;
		}
	}
}
