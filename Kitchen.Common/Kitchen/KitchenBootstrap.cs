using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000DA RID: 218
	public struct KitchenBootstrap : ICustomBootstrap
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00009DA1 File Offset: 0x00007FA1
		public bool Initialize(string defaultWorldName)
		{
			World.DefaultGameObjectInjectionWorld = new World(defaultWorldName, WorldFlags.Simulation);
			return true;
		}
	}
}
