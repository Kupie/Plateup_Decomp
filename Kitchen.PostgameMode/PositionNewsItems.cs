using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000028 RID: 40
	public class PositionNewsItems : PostgameSystemBase
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00004D0F File Offset: 0x00002F0F
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SNewsList.Marker>();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004D20 File Offset: 0x00002F20
		protected override void OnUpdate()
		{
			DynamicBuffer<SNewsList> buffer = base.GetBuffer<SNewsList>(this._SingletonEntityQuery_Marker_21.GetSingletonEntity());
			int num = 0;
			for (int i = 0; i < buffer.Length; i++)
			{
				SNewsList snewsList = buffer[i];
				if (base.HasComponent<CNewsItemActive>(snewsList.Item))
				{
					num = i;
					break;
				}
			}
			for (int j = 0; j < buffer.Length; j++)
			{
				SNewsList snewsList2 = buffer[j];
				base.SetComponent<CPosition>(snewsList2.Item, new CPosition(new Vector3(this.Spacing * (float)(j - num), 2f, 0f)));
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00004E40 File Offset: 0x00003040
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_Marker_21 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SNewsList.Marker>() });
		}

		// Token: 0x04000049 RID: 73
		private float Spacing = 6f;

		// Token: 0x0400004A RID: 74
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_Marker_21;
	}
}
