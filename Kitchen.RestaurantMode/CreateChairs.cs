using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000276 RID: 630
	[UpdateInGroup(typeof(TableUpdatesGroup), OrderFirst = true)]
	public class CreateChairs : RestaurantTableUpdateSystem
	{
		// Token: 0x06000783 RID: 1923 RVA: 0x000250CC File Offset: 0x000232CC
		protected override void Initialise()
		{
			base.Initialise();
			this.OccupiedSpaces = new HashSet<Vector3>();
			this.Tables = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CApplianceTable),
				typeof(CPosition)
			}).None(new ComponentType[] { typeof(CHeldAppliance) }) });
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00025164 File Offset: 0x00023364
		protected override void OnUpdate()
		{
			int ghostChair = AssetReference.GhostChair;
			int chair = AssetReference.Chair;
			NativeArray<Entity> nativeArray = this.Tables.ToEntityArray(Allocator.Temp);
			NativeArray<CApplianceTable> nativeArray2 = this.Tables.ToComponentDataArray<CApplianceTable>(Allocator.Temp);
			NativeArray<CPosition> nativeArray3 = this.Tables.ToComponentDataArray<CPosition>(Allocator.Temp);
			bool replaceWithDisabledGhosts = this._SingletonEntityQuery_SPerformTableUpdate_61.GetSingleton<SPerformTableUpdate>().ReplaceWithDisabledGhosts;
			this.OccupiedSpaces.Clear();
			this.OccupiedSpaces.Add(base.GetFrontDoor(false));
			for (int i = 0; i < nativeArray2.Length; i++)
			{
				CApplianceTable capplianceTable = nativeArray2[i];
				CPosition cposition = nativeArray3[i];
				int room = base.TileManager.GetRoom(cposition);
				foreach (Orientation orientation in OrientationHelpers.All)
				{
					Orientation orientation2 = cposition.Rotation.RotateOrientation(orientation);
					if (!capplianceTable.PreventsSitting(orientation))
					{
						Vector3 vector = orientation2.ToOffset() + cposition;
						if (!this.OccupiedSpaces.Contains(vector) && room == base.TileManager.GetRoom(vector))
						{
							Entity occupant = base.TileManager.GetOccupant(vector, OccupancyLayer.Default);
							quaternion quaternion = quaternion.LookRotation(vector - cposition, new float3(0f, 1f, 0f));
							if (base.EntityManager.HasComponent<CGhostChairTableCandidates>(occupant))
							{
								DynamicBuffer<CGhostChairTableCandidates> buffer = base.GetBuffer<CGhostChairTableCandidates>(occupant);
								bool flag = false;
								using (NativeArray<CGhostChairTableCandidates>.Enumerator enumerator = buffer.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										if (enumerator.Current.Table == nativeArray[i])
										{
											flag = true;
											break;
										}
									}
								}
								if (!flag)
								{
									buffer.Add(new CGhostChairTableCandidates
									{
										Table = nativeArray[i],
										Rotation = quaternion
									});
								}
							}
							if (occupant == default(Entity))
							{
								this.OccupiedSpaces.Add(vector);
								Entity entity = base.EntityManager.CreateEntity();
								base.EntityManager.AddComponentData<CCreateAppliance>(entity, new CCreateAppliance
								{
									ID = ghostChair
								});
								base.EntityManager.AddComponentData<CApplianceGhostChair>(entity, new CApplianceGhostChair
								{
									ReplaceWith = chair,
									IsDisabled = replaceWithDisabledGhosts,
									Table = nativeArray[i]
								});
								base.EntityManager.AddComponentData<CApplianceChair>(entity, default(CApplianceChair));
								base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(vector, quaternion));
								base.EntityManager.AddBuffer<CGhostChairTableCandidates>(entity).Add(new CGhostChairTableCandidates
								{
									Table = nativeArray[i],
									Rotation = quaternion
								});
								base.TileManager.SetOccupant(vector, entity, OccupancyLayer.Default);
							}
						}
					}
				}
			}
			nativeArray2.Dispose();
			nativeArray3.Dispose();
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00025638 File Offset: 0x00023838
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPerformTableUpdate_61 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformTableUpdate>() });
		}

		// Token: 0x04000632 RID: 1586
		private EntityQuery Tables;

		// Token: 0x04000633 RID: 1587
		private HashSet<Vector3> OccupiedSpaces;

		// Token: 0x04000634 RID: 1588
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformTableUpdate_61;
	}
}
