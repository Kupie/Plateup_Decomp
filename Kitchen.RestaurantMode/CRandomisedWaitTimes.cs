using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000003 RID: 3
	public struct CRandomisedWaitTimes : ICustomerProperty, IComponentData, IAttachmentLogic, IAttachableProperty
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		public void Attach(EntityManager em, EntityCommandBuffer ecb, Entity e)
		{
			CCustomerSettings ccustomerSettings;
			if (!em.RequireComponent(e, out ccustomerSettings))
			{
				PatienceValues basePatience = ccustomerSettings.BasePatience;
				basePatience.Thinking *= global::UnityEngine.Random.Range(this.MinimumMultiplier, this.MaximumMultiplier);
				basePatience.Eating *= global::UnityEngine.Random.Range(this.MinimumMultiplier, this.MaximumMultiplier);
				ccustomerSettings.BasePatience = basePatience;
			}
		}

		// Token: 0x04000001 RID: 1
		public float MinimumMultiplier;

		// Token: 0x04000002 RID: 2
		public float MaximumMultiplier;
	}
}
