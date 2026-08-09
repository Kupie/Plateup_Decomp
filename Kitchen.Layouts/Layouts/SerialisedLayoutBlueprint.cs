using System;
using Kitchen.Serialisation;
using MessagePack;

namespace Kitchen.Layouts
{
	// Token: 0x02000008 RID: 8
	[MessagePackObject(false)]
	[Serializable]
	public struct SerialisedLayoutBlueprint : IEquatable<SerialisedLayoutBlueprint>
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002396 File Offset: 0x00000596
		public bool Equals(SerialisedLayoutBlueprint other)
		{
			return object.Equals(this.Data, other.Data);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000023AC File Offset: 0x000005AC
		public override bool Equals(object obj)
		{
			if (obj is SerialisedLayoutBlueprint)
			{
				SerialisedLayoutBlueprint serialisedLayoutBlueprint = (SerialisedLayoutBlueprint)obj;
				return this.Equals(serialisedLayoutBlueprint);
			}
			return false;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023D1 File Offset: 0x000005D1
		public override int GetHashCode()
		{
			if (this.Data == null)
			{
				return 0;
			}
			return this.Data.GetHashCode();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023E8 File Offset: 0x000005E8
		public static bool operator ==(SerialisedLayoutBlueprint left, SerialisedLayoutBlueprint right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000023F2 File Offset: 0x000005F2
		public static bool operator !=(SerialisedLayoutBlueprint left, SerialisedLayoutBlueprint right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000023FF File Offset: 0x000005FF
		[SerializationConstructor]
		public SerialisedLayoutBlueprint(byte[] data)
		{
			this.Data = data;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002408 File Offset: 0x00000608
		public SerialisedLayoutBlueprint(LayoutBlueprint blueprint)
		{
			this.Data = MessagePackUtility.Serialize<LayoutBlueprint>(blueprint, false);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002417 File Offset: 0x00000617
		public LayoutBlueprint Deserialise()
		{
			return MessagePackUtility.Deserialize<LayoutBlueprint>(this.Data, false);
		}

		// Token: 0x04000027 RID: 39
		[Key(0)]
		public byte[] Data;
	}
}
