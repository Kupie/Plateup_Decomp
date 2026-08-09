using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001BD RID: 445
	public class ShowPriorityPopup : GenericSystemBase
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x00017754 File Offset: 0x00015954
		protected override void Initialise()
		{
			base.Initialise();
			this.Popups = base.GetEntityQuery(new ComponentType[] { typeof(CPopup) });
			this.HiddenPopups = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPopup),
				typeof(CHideView)
			});
			base.RequireForUpdate(this.Popups);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000177DC File Offset: 0x000159DC
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.Popups.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CPopup> nativeArray2 = this.Popups.ToComponentDataArray<CPopup>(Allocator.Temp))
				{
					using (this.HiddenPopups.ToEntityArray(Allocator.Temp))
					{
						Entity entity = default(Entity);
						int num = -1;
						bool flag = false;
						for (int i = 0; i < nativeArray2.Length; i++)
						{
							if (!nativeArray2[i].Dismiss && (nativeArray2[i].Priority > num || (nativeArray2[i].Priority == num && !flag && !base.HasComponent<CHideView>(nativeArray[i]))))
							{
								num = nativeArray2[i].Priority;
								entity = nativeArray[i];
								flag = !base.HasComponent<CHideView>(nativeArray[i]);
							}
						}
						foreach (Entity entity2 in nativeArray)
						{
							if (entity == entity2)
							{
								base.EntityManager.RemoveComponent<CHideView>(entity);
							}
							else
							{
								base.EntityManager.AddComponent<CHideView>(entity2);
							}
						}
					}
				}
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040004C8 RID: 1224
		private EntityQuery Popups;

		// Token: 0x040004C9 RID: 1225
		private EntityQuery HiddenPopups;
	}
}
