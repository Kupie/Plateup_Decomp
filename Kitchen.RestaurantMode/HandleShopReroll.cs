using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000207 RID: 519
	public class HandleShopReroll : GameSystemBase
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x0001F0DC File Offset: 0x0001D2DC
		protected override void Initialise()
		{
			base.Initialise();
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(CShopRerollRequest) });
			this.Blueprints = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[]
			{
				typeof(CLetterBlueprint),
				typeof(CApplianceBlueprint)
			}) });
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F170 File Offset: 0x0001D370
		protected override void OnUpdate()
		{
			if (this.Requests.IsEmpty)
			{
				return;
			}
			base.EntityManager.DestroyEntity(this.Requests);
			ShoppingTags shoppingTags = ((base.GetOrDefault<SDay>().Day % 5 != 0) ? ShoppingTagsExtensions.DefaultShoppingTag : ShoppingTags.Decoration);
			using (NativeArray<Entity> nativeArray = this.Blueprints.ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					CHeldBy cheldBy;
					CPosition cposition;
					if ((base.Require<CHeldBy>(entity, out cheldBy) && base.Has<CPlayer>(cheldBy)) || !base.Require<CPosition>(entity, out cposition))
					{
						this.CreateShop(false, default(Vector3), shoppingTags);
					}
					else
					{
						this.CreateShop(true, cposition, shoppingTags);
					}
					base.EntityManager.DestroyEntity(entity);
				}
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F274 File Offset: 0x0001D474
		private void CreateShop(bool fixed_location, Vector3 location, ShoppingTags tags)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CNewShop) });
			base.EntityManager.AddComponentData<CNewShop>(entity, new CNewShop
			{
				Tags = tags,
				Location = location,
				FixedLocation = fixed_location,
				StartOpen = true
			});
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040004C7 RID: 1223
		private EntityQuery Requests;

		// Token: 0x040004C8 RID: 1224
		private EntityQuery Blueprints;
	}
}
