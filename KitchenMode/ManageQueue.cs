using System;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000445 RID: 1093
	[UpdateAfter(typeof(UpdateCustomerStatesGroup))]
	public class ManageQueue : GameSystemBase
	{
		// Token: 0x06000C1E RID: 3102 RVA: 0x0003275C File Offset: 0x0003095C
		protected override void OnUpdate()
		{
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.End);
			DynamicBuffer<CQueue> buffer = base.GetBuffer<CQueue>(this._SingletonEntityQuery_SQueueMarker_4.GetSingletonEntity());
			Vector3 vector = base.GetFrontDoor(false) + new Vector3(0f, 0f, -1.5f);
			Vector3 vector2 = new Vector3(1f, 0f, 0f);
			if (buffer.IsEmpty)
			{
				return;
			}
			for (int i = buffer.Length - 1; i >= 0; i--)
			{
				if (!base.HasComponent<CQueuePosition>(buffer[i].Member))
				{
					buffer.RemoveAt(i);
				}
			}
			for (int j = 0; j < buffer.Length; j++)
			{
				CQueue cqueue = buffer[j];
				DynamicBuffer<CGroupMember> buffer2 = base.GetBuffer<CGroupMember>(cqueue.Member);
				Vector3 vector3 = vector + vector2 * (float)(j + 1);
				base.SetComponent<CQueuePosition>(cqueue.Member, new CQueuePosition
				{
					QueuePosition = j,
					Position = vector3
				});
				for (int k = 0; k < buffer2.Length; k++)
				{
					float num = 0.5f;
					float num2 = 6.2831855f / (float)buffer2.Length * (float)k;
					Vector3 vector4 = new Vector3(num * math.sin(num2), 0f, num * math.cos(num2));
					commandBuffer.AddComponent<CMoveToLocation>(buffer2[k], new CMoveToLocation
					{
						Location = vector3 + vector4,
						DesiredFacing = vector3 - vector2,
						StoppingDistance = 0.25f
					});
				}
			}
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x000329D7 File Offset: 0x00030BD7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SQueueMarker_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SQueueMarker>() });
		}

		// Token: 0x04000B67 RID: 2919
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SQueueMarker_4;
	}
}
