using System;
using System.Collections.Generic;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004A0 RID: 1184
	public struct SystemReference : IEquatable<SystemReference>
	{
		// Token: 0x06000D43 RID: 3395 RVA: 0x0003AAA0 File Offset: 0x00038CA0
		private static int GetHash(Type t)
		{
			int hashCode;
			if (!SystemReference.HashCodeCache.TryGetValue(t, out hashCode))
			{
				hashCode = t.Name.GetHashCode();
				SystemReference.HashCodeCache[t] = hashCode;
			}
			return hashCode;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0003AAD5 File Offset: 0x00038CD5
		private SystemReference(GenericSystemBase sys)
		{
			this.Hash = SystemReference.GetHash(sys.GetType());
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0003AAE8 File Offset: 0x00038CE8
		public static string GetName(int hash)
		{
			foreach (KeyValuePair<Type, int> keyValuePair in SystemReference.HashCodeCache)
			{
				if (keyValuePair.Value == hash)
				{
					return keyValuePair.Key.Name;
				}
			}
			return "";
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0003AB54 File Offset: 0x00038D54
		public static implicit operator SystemReference(int hash)
		{
			return new SystemReference
			{
				Hash = hash
			};
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0003AB74 File Offset: 0x00038D74
		public static implicit operator SystemReference(ComponentSystemBase system)
		{
			return new SystemReference
			{
				Hash = SystemReference.GetHash(system.GetType())
			};
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0003AB9C File Offset: 0x00038D9C
		public static implicit operator SystemReference(Type system)
		{
			return new SystemReference
			{
				Hash = SystemReference.GetHash(system)
			};
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0003ABBF File Offset: 0x00038DBF
		public static implicit operator int(SystemReference reference)
		{
			return reference.Hash;
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0003ABC7 File Offset: 0x00038DC7
		public bool Equals(SystemReference other)
		{
			return this.Hash == other.Hash;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0003ABD8 File Offset: 0x00038DD8
		public override bool Equals(object obj)
		{
			if (obj is SystemReference)
			{
				SystemReference systemReference = (SystemReference)obj;
				return this.Equals(systemReference);
			}
			return false;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0003ABBF File Offset: 0x00038DBF
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x04000C02 RID: 3074
		private static readonly Dictionary<Type, int> HashCodeCache = new Dictionary<Type, int>();

		// Token: 0x04000C03 RID: 3075
		private int Hash;
	}
}
