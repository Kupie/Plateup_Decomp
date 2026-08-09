using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Microsoft.CSharp.RuntimeBinder;
using Platforms;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000006 RID: 6
	[UpdateAfter(typeof(CreateCustomerGroup))]
	[UpdateInGroup(typeof(CustomerCreationGroup))]
	public class AttachCustomerProperties : RestaurantSystem
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000021EC File Offset: 0x000003EC
		protected override void Initialise()
		{
			base.Initialise();
			this.Unattached = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CCustomerGroup),
				typeof(CCustomerType)
			}).None(new ComponentType[] { typeof(AttachCustomerProperties.CAttached) }) });
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002278 File Offset: 0x00000478
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.Unattached.ToEntityArray(Allocator.Temp))
			{
				EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.Temp);
				foreach (Entity entity in nativeArray)
				{
					base.EntityManager.AddComponent<AttachCustomerProperties.CAttached>(entity);
					CCustomerType ccustomerType;
					CustomerType customerType;
					if (base.Require<CCustomerType>(entity, out ccustomerType) && base.Data.TryGet<CustomerType>(ccustomerType.Type, out customerType, false))
					{
						DynamicBuffer<CGroupMember> dynamicBuffer;
						if (base.RequireBuffer<CGroupMember>(entity, out dynamicBuffer))
						{
							foreach (CGroupMember cgroupMember in dynamicBuffer)
							{
								entityCommandBuffer.AddComponent<AttachCustomerProperties.CAttached>(cgroupMember);
								this.Attach(entityCommandBuffer, cgroupMember, customerType);
							}
						}
						this.Attach(entityCommandBuffer, entity, customerType);
					}
				}
				entityCommandBuffer.Playback(base.EntityManager);
				entityCommandBuffer.Dispose();
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023AC File Offset: 0x000005AC
		public void Attach(EntityCommandBuffer ecb, Entity e, CustomerType type)
		{
			foreach (ICustomerProperty customerProperty in type.Properties)
			{
				IAttachmentLogic attachmentLogic = customerProperty as IAttachmentLogic;
				if (attachmentLogic != null)
				{
					attachmentLogic.Attach(base.EntityManager, ecb, e);
				}
				else if (!PlatformSettings.AllowsDynamicVariables)
				{
					if (customerProperty is CRandomisedWaitTimes)
					{
						CRandomisedWaitTimes crandomisedWaitTimes = (CRandomisedWaitTimes)customerProperty;
						ecb.AddComponent<CRandomisedWaitTimes>(e, crandomisedWaitTimes);
					}
					else
					{
						ecb.AddComponent(e, customerProperty);
					}
				}
				else
				{
					if (AttachCustomerProperties.<>o__4.<>p__0 == null)
					{
						AttachCustomerProperties.<>o__4.<>p__0 = CallSite<<>A{00000002}<CallSite, EntityCommandBuffer, Entity, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "AddComponent", null, typeof(AttachCustomerProperties), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsRef, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					AttachCustomerProperties.<>o__4.<>p__0.Target(AttachCustomerProperties.<>o__4.<>p__0, ref ecb, e, customerProperty);
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000008 RID: 8
		public EntityQuery Unattached;

		// Token: 0x02000007 RID: 7
		public struct CAttached : IComponentData
		{
		}
	}
}
