using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001A RID: 26
	[MessagePackObject(false)]
	[MessagePackFormatter(typeof(Seed.SeedFormatter))]
	[Serializable]
	public struct Seed : IEquatable<Seed>
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002B8E File Offset: 0x00000D8E
		[IgnoreMember]
		public bool IsSet
		{
			get
			{
				return this.Value.Length > 0;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002B9E File Offset: 0x00000D9E
		[IgnoreMember]
		public int IntValue
		{
			get
			{
				return this.Value.GetHashCode();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002BB1 File Offset: 0x00000DB1
		[IgnoreMember]
		public string StrValue
		{
			get
			{
				return this.Value.Value;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002BBE File Offset: 0x00000DBE
		public Seed(string s)
		{
			if (s.Length > 8)
			{
				s = s.Substring(0, 8);
			}
			this.Value = s;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public static Seed Generate(int source_random)
		{
			FixedString32 fixedString = default(FixedString32);
			global::UnityEngine.Random.State state = global::UnityEngine.Random.state;
			global::UnityEngine.Random.InitState(source_random);
			for (int i = 0; i < 8; i++)
			{
				char c = "bdghjmqrtvwxy346789"[global::UnityEngine.Random.Range(0, "bdghjmqrtvwxy346789".Length)];
				byte b = Convert.ToByte(c);
				fixedString.Add(in b);
			}
			global::UnityEngine.Random.state = state;
			return new Seed
			{
				Value = fixedString
			};
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002C51 File Offset: 0x00000E51
		public bool Equals(Seed other)
		{
			return this.Value.Equals(other.Value);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002C64 File Offset: 0x00000E64
		public override bool Equals(object obj)
		{
			if (obj is Seed)
			{
				Seed seed = (Seed)obj;
				return this.Equals(seed);
			}
			return false;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C89 File Offset: 0x00000E89
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002C9C File Offset: 0x00000E9C
		public static bool operator ==(Seed left, Seed right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002CA6 File Offset: 0x00000EA6
		public static bool operator !=(Seed left, Seed right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000039 RID: 57
		public const int MaxLength = 8;

		// Token: 0x0400003A RID: 58
		public const string Characters = "abcdefghijklmnopqrstuvwxyz123456789";

		// Token: 0x0400003B RID: 59
		public const string FriendlyCharacters = "bdghjmqrtvwxy346789";

		// Token: 0x0400003C RID: 60
		[Key(0)]
		public FixedString32 Value;

		// Token: 0x02000115 RID: 277
		private class SeedFormatter : IMessagePackFormatter<Seed>, IMessagePackFormatter
		{
			// Token: 0x060002F6 RID: 758 RVA: 0x0000C06A File Offset: 0x0000A26A
			public void Serialize(ref MessagePackWriter writer, Seed value, MessagePackSerializerOptions options)
			{
				options.Resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.StrValue, options);
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000C085 File Offset: 0x0000A285
			public Seed Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
			{
				return new Seed(options.Resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options));
			}
		}
	}
}
