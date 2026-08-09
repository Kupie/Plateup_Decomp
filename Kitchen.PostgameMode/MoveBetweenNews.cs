using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000027 RID: 39
	public class MoveBetweenNews : PostgameSystemBase
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00004A9C File Offset: 0x00002C9C
		protected override void Initialise()
		{
			base.Initialise();
			this.MoveRequests = base.GetEntityQuery(new ComponentType[] { typeof(CRequestMoveNewsItem) });
			base.RequireSingletonForUpdate<SNewsList.Marker>();
			base.RequireForUpdate(this.MoveRequests);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004AEC File Offset: 0x00002CEC
		protected override void OnUpdate()
		{
			NativeArray<CRequestMoveNewsItem> nativeArray = this.MoveRequests.ToComponentDataArray<CRequestMoveNewsItem>(Allocator.Temp);
			int num = (nativeArray[0].IsRewind ? (-1) : 1);
			nativeArray.Dispose();
			base.EntityManager.DestroyEntity(this.MoveRequests);
			DynamicBuffer<SNewsList> buffer = base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_20.GetSingletonEntity());
			int num2 = 0;
			for (int i = 0; i < buffer.Length; i++)
			{
				SNewsList snewsList = buffer[i];
				if (base.HasComponent<CNewsItemActive>(snewsList.Item))
				{
					num2 = i;
					break;
				}
			}
			int num3 = Mathf.Clamp(num2 + num, 0, buffer.Length - 1);
			if (num2 == buffer.Length - 1 && num > 0)
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestQuitEvent) });
				return;
			}
			if (num3 != num2)
			{
				Entity item = buffer[num2].Item;
				Entity item2 = buffer[num3].Item;
				base.EntityManager.RemoveComponent<CNewsItemActive>(item);
				base.EntityManager.AddComponent<CNewsItemActive>(item2);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004CE1 File Offset: 0x00002EE1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_Marker_20 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
		}

		// Token: 0x04000047 RID: 71
		private EntityQuery MoveRequests;

		// Token: 0x04000048 RID: 72
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_20;
	}
}
