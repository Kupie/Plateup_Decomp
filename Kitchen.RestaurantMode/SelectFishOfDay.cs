using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000142 RID: 322
	public class SelectFishOfDay : StartOfDaySystem
	{
		// Token: 0x0600042D RID: 1069 RVA: 0x00013328 File Offset: 0x00011528
		protected override void Initialise()
		{
			base.Initialise();
			this.MenuItems = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CMenuItem),
				typeof(CDynamicMenuItem)
			});
			this.DisabledMenuItems = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CDisabledMenuItem),
				typeof(CDynamicMenuItem)
			});
			this.ItemSources = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemProvider),
				typeof(CDynamicMenuProvider)
			});
			base.RequireForUpdate(this.MenuItems);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00013404 File Offset: 0x00011604
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CDisabledMenuItem>(this.DisabledMenuItems);
			NativeArray<Entity> nativeArray = this.MenuItems.ToEntityArray(Allocator.Temp);
			NativeArray<CDynamicMenuItem> nativeArray2 = this.MenuItems.ToComponentDataArray<CDynamicMenuItem>(Allocator.Temp);
			NativeArray<Entity> nativeArray3 = this.ItemSources.ToEntityArray(Allocator.Temp);
			NativeArray<CDynamicMenuProvider> nativeArray4 = this.ItemSources.ToComponentDataArray<CDynamicMenuProvider>(Allocator.Temp);
			foreach (object obj in Enum.GetValues(typeof(DynamicMenuType)))
			{
				DynamicMenuType dynamicMenuType = (DynamicMenuType)obj;
				List<Entity> list = new List<Entity>();
				List<Entity> list2 = new List<Entity>();
				for (int i = 0; i < nativeArray2.Length; i++)
				{
					if (nativeArray2[i].Type == dynamicMenuType)
					{
						(nativeArray2[i].HasBeenProvided ? list : list2).Add(nativeArray[i]);
					}
				}
				List<Entity> list3 = new List<Entity>();
				for (int j = 0; j < nativeArray4.Length; j++)
				{
					if (nativeArray4[j].Type == dynamicMenuType)
					{
						list3.Add(nativeArray3[j]);
					}
				}
				List<Entity> list4 = list.Shuffle<Entity>();
				for (int k = 0; k < list2.Count + list4.Count; k++)
				{
					Entity entity = ((k < list2.Count) ? list2[k] : list4[k - list2.Count]);
					if (k < list3.Count)
					{
						CDynamicMenuItem componentData = base.EntityManager.GetComponentData<CDynamicMenuItem>(entity);
						CItemProvider componentData2 = base.EntityManager.GetComponentData<CItemProvider>(list3[k]);
						componentData2.SetAsItem(componentData.Ingredient);
						base.EntityManager.SetComponentData<CItemProvider>(list3[k], componentData2);
						componentData.HasBeenProvided = true;
						base.EntityManager.SetComponentData<CDynamicMenuItem>(entity, componentData);
					}
					else
					{
						base.EntityManager.AddComponent<CDisabledMenuItem>(entity);
					}
				}
			}
			nativeArray2.Dispose();
			nativeArray.Dispose();
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00005695 File Offset: 0x00003895
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040002ED RID: 749
		public EntityQuery ItemSources;

		// Token: 0x040002EE RID: 750
		public EntityQuery MenuItems;

		// Token: 0x040002EF RID: 751
		public EntityQuery DisabledMenuItems;
	}
}
