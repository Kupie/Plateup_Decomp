using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000494 RID: 1172
	[UpdateInGroup(typeof(TableUpdatesGroup))]
	public class AssembleTableSets : TableUpdateSystem
	{
		// Token: 0x06000D0F RID: 3343 RVA: 0x00038560 File Offset: 0x00036760
		protected override void Initialise()
		{
			base.Initialise();
			this.TableSets = base.GetEntityQuery(new ComponentType[] { typeof(CTableSet) });
			this.AllInvalidTables = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					All = new ComponentType[] { typeof(CApplianceTable) },
					Any = new ComponentType[]
					{
						typeof(CHeldBy),
						typeof(CDestroyApplianceAtDay),
						typeof(CForSale)
					}
				}
			});
			this.AllUnassignedTables = base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					All = new ComponentType[]
					{
						typeof(CApplianceTable),
						typeof(CPosition)
					},
					None = new ComponentType[]
					{
						typeof(CPartOfTableSet),
						typeof(CHeldBy),
						typeof(CForSale),
						typeof(CDestroyApplianceAtDay)
					}
				}
			});
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x000386E0 File Offset: 0x000368E0
		protected override void OnUpdate()
		{
			NativeArray<Entity> nativeArray = this.TableSets.ToEntityArray(Allocator.Temp);
			foreach (Entity entity in nativeArray)
			{
				NativeArray<CTableSetParts> nativeArray2 = base.GetBuffer<CTableSetParts>(entity).ToNativeArray(Allocator.Temp);
				foreach (CTableSetParts ctableSetParts in nativeArray2)
				{
					if (!base.HasComponent<CPartOfTableSet>(ctableSetParts))
					{
						this.DestroySet(entity);
						break;
					}
				}
				nativeArray2.Dispose();
			}
			nativeArray.Dispose();
			NativeArray<Entity> nativeArray3 = this.AllInvalidTables.ToEntityArray(Allocator.Temp);
			foreach (Entity entity2 in nativeArray3)
			{
				this.RemoveFromSet(entity2);
			}
			NativeArray<Entity> nativeArray4 = this.AllUnassignedTables.ToEntityArray(Allocator.Temp);
			foreach (Entity entity3 in nativeArray4)
			{
				CAppliance component = base.GetComponent<CAppliance>(entity3);
				CApplianceTable component2 = base.GetComponent<CApplianceTable>(entity3);
				Entity entity4 = this.CreateTableSet(entity3, component2.IsWaitingTable, base.Has<CTablePrioritiseCorrectGroups>(entity3));
				if (!component2.IsIndividualTable)
				{
					CPosition component3 = base.GetComponent<CPosition>(entity3);
					int room = base.TileManager.GetRoom(component3);
					foreach (LayoutPosition layoutPosition in LayoutHelpers.Directions)
					{
						Vector3 vector = component3 + new Vector3((float)layoutPosition.x, 0f, (float)layoutPosition.y);
						if (room == base.TileManager.GetRoom(vector))
						{
							Entity occupant = base.TileManager.GetOccupant(vector, OccupancyLayer.Default);
							CPartOfTableSet cpartOfTableSet;
							if (base.EntityManager.RequireComponent(occupant, out cpartOfTableSet) && base.GetComponent<CAppliance>(occupant).ID == component.ID)
							{
								CApplianceTable component4 = base.GetComponent<CApplianceTable>(occupant);
								if (!component4.IsIndividualTable && component2.IsWaitingTable == component4.IsWaitingTable)
								{
									this.JoinTableSets(entity4, cpartOfTableSet);
								}
							}
						}
					}
				}
			}
			nativeArray3.Dispose();
			nativeArray4.Dispose();
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x000389D4 File Offset: 0x00036BD4
		public Entity CreateTableSet(Entity base_table, bool waiting_table = false, bool is_prioritise_size_table = false)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CTableSet) });
			base.SetComponent<CTableSet>(entity, new CTableSet
			{
				IsWaitingTable = waiting_table
			});
			base.EntityManager.AddBuffer<CDirtItem>(entity);
			base.EntityManager.AddBuffer<CTableSetGrabPoints>(entity);
			base.EntityManager.AddBuffer<CTableAffectedBy>(entity);
			base.EntityManager.AddBuffer<CTablePlace>(entity);
			base.EntityManager.AddBuffer<CTableSetParts>(entity).Add(base_table);
			base.EntityManager.AddComponent<CPartOfTableSet>(base_table);
			base.SetComponent<CPartOfTableSet>(base_table, new CPartOfTableSet
			{
				TableSet = entity
			});
			base.EntityManager.AddComponent<CPosition>(entity);
			base.SetComponent<CPosition>(entity, base.GetComponent<CPosition>(base_table));
			base.EntityManager.AddComponent<CTableSetModifier>(entity);
			if (is_prioritise_size_table)
			{
				base.Set<CTablePrioritiseCorrectGroups>(entity);
			}
			return entity;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00038AE4 File Offset: 0x00036CE4
		protected void RemoveFromSet(Entity part)
		{
			CPartOfTableSet cpartOfTableSet;
			if (base.EntityManager.RequireComponent(part, out cpartOfTableSet))
			{
				this.DestroySet(cpartOfTableSet);
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00038B10 File Offset: 0x00036D10
		protected void DestroySet(Entity set)
		{
			NativeArray<CTableSetParts> nativeArray = base.GetBuffer<CTableSetParts>(set).ToNativeArray(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				base.EntityManager.RemoveComponent<CPartOfTableSet>(nativeArray[i]);
			}
			nativeArray.Dispose();
			base.EntityManager.DestroyEntity(set);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00038B74 File Offset: 0x00036D74
		protected void JoinTableSets(Entity set1, Entity set2)
		{
			if (set1 == set2)
			{
				return;
			}
			DynamicBuffer<CTableSetParts> buffer = base.GetBuffer<CTableSetParts>(set1);
			DynamicBuffer<CTableSetParts> buffer2 = base.GetBuffer<CTableSetParts>(set2);
			for (int i = 0; i < buffer2.Length; i++)
			{
				base.SetComponent<CPartOfTableSet>(buffer2[i].Entity, new CPartOfTableSet
				{
					TableSet = set1
				});
				buffer.Add(buffer2[i]);
			}
			base.EntityManager.DestroyEntity(set2);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00038BF9 File Offset: 0x00036DF9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000C97 RID: 3223
		private EntityQuery TableSets;

		// Token: 0x04000C98 RID: 3224
		private EntityQuery AllInvalidTables;

		// Token: 0x04000C99 RID: 3225
		private EntityQuery AllUnassignedTables;
	}
}
