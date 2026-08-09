using System;
using System.Runtime.InteropServices;
using Unity.Entities;
using Unity.Entities.Serialization;

namespace Kitchen
{
	// Token: 0x02000008 RID: 8
	[DisableAutoCreation]
	public class WorldSerializer : SystemBase
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000020D4 File Offset: 0x000002D4
		protected unsafe override void OnUpdate()
		{
			using (MemoryBinaryWriter memoryBinaryWriter = new MemoryBinaryWriter())
			{
				SerializeUtility.SerializeWorld(base.World.EntityManager, memoryBinaryWriter);
				byte[] array = new byte[memoryBinaryWriter.Length];
				Marshal.Copy((IntPtr)((void*)memoryBinaryWriter.Data), array, 0, memoryBinaryWriter.Length);
			}
			base.EntityManager.DestroyAndResetAllEntities();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002150 File Offset: 0x00000350
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
