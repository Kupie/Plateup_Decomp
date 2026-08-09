using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004E5 RID: 1253
	public readonly struct MemoryManagerHandle
	{
		// Token: 0x06000E84 RID: 3716 RVA: 0x0003E52F File Offset: 0x0003C72F
		public MemoryManagerHandle(int key, bool extended_logging = false)
		{
			this.Key = key;
			this.ExtendedLogging = extended_logging;
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0003E53F File Offset: 0x0003C73F
		public T Register<T>(T obj) where T : global::UnityEngine.Object
		{
			if (this.ExtendedLogging)
			{
				Debug.LogError(string.Format("[MemoryManagementHandle] {0}: Registering {1}", this.Key, obj));
			}
			MemoryManager.Register(this, obj);
			return obj;
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0003E57C File Offset: 0x0003C77C
		public T Register<T>(T obj, out bool made_assignment) where T : global::UnityEngine.Object
		{
			if (this.ExtendedLogging)
			{
				Debug.LogError(string.Format("[MemoryManagementHandle] {0}: Registering {1}", this.Key, obj));
			}
			made_assignment = MemoryManager.Register(this, obj);
			return obj;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0003E5BA File Offset: 0x0003C7BA
		public void Dispose()
		{
			if (this.ExtendedLogging)
			{
				Debug.LogError(string.Format("[MemoryManagementHandle] {0}: Disposing", this.Key));
			}
			MemoryManager.Dispose(this);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0003E5E9 File Offset: 0x0003C7E9
		public static implicit operator MemoryManagerHandle(global::UnityEngine.Object obj)
		{
			return new MemoryManagerHandle(obj.GetInstanceID(), false);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0003E5F8 File Offset: 0x0003C7F8
		public override bool Equals(object obj)
		{
			if (obj is MemoryManagerHandle)
			{
				MemoryManagerHandle memoryManagerHandle = (MemoryManagerHandle)obj;
				return memoryManagerHandle.Key == this.Key;
			}
			return false;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0003E624 File Offset: 0x0003C824
		public override int GetHashCode()
		{
			return this.Key;
		}

		// Token: 0x04000C7D RID: 3197
		public readonly int Key;

		// Token: 0x04000C7E RID: 3198
		public readonly bool ExtendedLogging;
	}
}
