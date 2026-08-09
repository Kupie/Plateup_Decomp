using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000007 RID: 7
	public static class SerializationWorld
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000207D File Offset: 0x0000027D
		public static World Get
		{
			get
			{
				if (SerializationWorld._World == null)
				{
					SerializationWorld._World = SerializationWorld.Create();
				}
				return SerializationWorld._World;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002098 File Offset: 0x00000298
		public static World Create()
		{
			World world = new World("SerializationWorld", WorldFlags.Simulation);
			DefaultWorldInitialization.AddSystemsToRootLevelSystemGroups(world, new Type[] { typeof(WorldSerializer) });
			ScriptBehaviourUpdateOrder.AddWorldToCurrentPlayerLoop(world);
			return world;
		}

		// Token: 0x04000001 RID: 1
		private static World _World;
	}
}
