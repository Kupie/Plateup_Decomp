using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000590 RID: 1424
	[Serializable]
	public struct CEventIndicator : IComponentData
	{
		// Token: 0x06000FF2 RID: 4082 RVA: 0x00043DD0 File Offset: 0x00041FD0
		public static void Request(EntityContext ctx, Vector3 position, EventType type)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CPosition>(entity, new CPosition(position));
			ctx.Set<CEventIndicatorRequest>(entity, new CEventIndicatorRequest
			{
				Event = type
			});
			ctx.Set<CLifetime>(entity, new CLifetime(10f));
		}

		// Token: 0x04000F72 RID: 3954
		public EventType Event;
	}
}
