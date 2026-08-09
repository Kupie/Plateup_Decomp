using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004D1 RID: 1233
	public static class EntityManagerExtensions
	{
		// Token: 0x06000E40 RID: 3648 RVA: 0x0003D1D4 File Offset: 0x0003B3D4
		public static EntityContext Context(this EntityManager manager)
		{
			return new EntityContext(manager);
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0003D68F File Offset: 0x0003B88F
		public static bool RequireComponent<T>(this EntityManager manager, Entity e, out T component) where T : struct, IComponentData
		{
			if (!manager.HasComponent<T>(e))
			{
				component = default(T);
				return false;
			}
			component = manager.GetComponentData<T>(e);
			return true;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0003D6B3 File Offset: 0x0003B8B3
		public static bool RequireBuffer<T>(this EntityManager manager, Entity e, out DynamicBuffer<T> component) where T : struct, IBufferElementData
		{
			if (!manager.HasComponent<T>(e))
			{
				component = default(DynamicBuffer<T>);
				return false;
			}
			component = manager.GetBuffer<T>(e);
			return true;
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0003D6D8 File Offset: 0x0003B8D8
		public static T GetOrDefault<T>(this EntityManager manager, Entity e) where T : struct, IComponentData
		{
			T t;
			manager.RequireComponent(e, out t);
			return t;
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0003D6F0 File Offset: 0x0003B8F0
		public static List<PlayerInputData> GatherInputs(this EntityManager manager, DynamicBuffer<CCapturedUserInput> captures)
		{
			List<PlayerInputData> list = new List<PlayerInputData>();
			for (int i = 0; i < captures.Length; i++)
			{
				CCapturedUserInput ccapturedUserInput = captures[i];
				PlayerInputData playerInputData = default(PlayerInputData);
				CPlayer cplayer;
				if (manager.RequireComponent(ccapturedUserInput.User, out cplayer))
				{
					if (!manager.HasComponent<CInputData>(ccapturedUserInput.User))
					{
						playerInputData.Input = CInputData.Disconnected;
						playerInputData.PlayerID = cplayer.ID;
					}
					else
					{
						playerInputData.Input = manager.GetComponentData<CInputData>(ccapturedUserInput.User);
						playerInputData.PlayerID = cplayer.ID;
					}
					list.Add(playerInputData);
				}
			}
			return list;
		}
	}
}
