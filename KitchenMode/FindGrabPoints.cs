using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004A3 RID: 1187
	[UpdateAfter(typeof(AssembleTableSets))]
	[UpdateInGroup(typeof(TableUpdatesGroup))]
	public class FindGrabPoints : TableUpdateSystem
	{
		// Token: 0x06000D4D RID: 3405 RVA: 0x00039428 File Offset: 0x00037628
		protected override void Initialise()
		{
			base.Initialise();
			this.Parts = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPartOfTableSet),
				typeof(CPosition)
			});
			this.GrabPoints = base.GetEntityQuery(new ComponentType[] { typeof(CTableSetGrabPoints) });
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x000394A4 File Offset: 0x000376A4
		protected override void OnUpdate()
		{
			foreach (Entity entity in this.GrabPoints.ToEntityArray(Allocator.Temp))
			{
				base.GetBuffer<CTableSetGrabPoints>(entity).Clear();
			}
			NativeArray<Entity> nativeArray = this.Parts.ToEntityArray(Allocator.Temp);
			foreach (Entity entity2 in nativeArray)
			{
				CPosition component = base.GetComponent<CPosition>(entity2);
				CPartOfTableSet component2 = base.GetComponent<CPartOfTableSet>(entity2);
				this.AddGrabPoint(component2.TableSet, entity2);
				foreach (LayoutPosition layoutPosition in LayoutHelpers.Directions)
				{
					Vector3 vector = component + new Vector3((float)layoutPosition.x, 0f, (float)layoutPosition.y);
					if (base.TileManager.CanReach(component, vector, false))
					{
						Entity occupant = base.TileManager.GetOccupant(vector, OccupancyLayer.Default);
						if (base.EntityManager.HasComponent<CApplianceGrabPoint>(occupant))
						{
							this.AddGrabPoint(component2.TableSet, occupant);
						}
					}
				}
			}
			nativeArray.Dispose();
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0003963C File Offset: 0x0003783C
		protected void AddGrabPoint(Entity set, Entity grab)
		{
			DynamicBuffer<CTableSetGrabPoints> buffer = base.GetBuffer<CTableSetGrabPoints>(set);
			using (NativeArray<CTableSetGrabPoints>.Enumerator enumerator = buffer.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == grab)
					{
						return;
					}
				}
			}
			buffer.Add(grab);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00038BF9 File Offset: 0x00036DF9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000CBA RID: 3258
		private EntityQuery Parts;

		// Token: 0x04000CBB RID: 3259
		private EntityQuery GrabPoints;
	}
}
