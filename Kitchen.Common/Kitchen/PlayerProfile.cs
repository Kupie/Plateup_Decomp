using System;
using KitchenData;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000E6 RID: 230
	[MessagePackObject(false)]
	[Serializable]
	public struct PlayerProfile : IEquatable<PlayerProfile>
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000AB98 File Offset: 0x00008D98
		public static PlayerProfile Default
		{
			get
			{
				return new PlayerProfile
				{
					Name = "New Chef",
					Identifier = (ProfileIdentifier)"New Chef",
					Colour = Color.HSVToRGB(0f, 0.75f, 0.75f)
				};
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000ABE6 File Offset: 0x00008DE6
		[IgnoreMember]
		public bool IsRealProfile
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		public bool Equals(PlayerProfile other)
		{
			return this.Name == other.Name && this.Identifier == other.Identifier && this.Colour.Equals(other.Colour) && this.Cosmetics.IsEquivalent(other.Cosmetics) && this.RequiresTutorial == other.RequiresTutorial && this.Flags == other.Flags;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000AC70 File Offset: 0x00008E70
		public override bool Equals(object obj)
		{
			if (obj is PlayerProfile)
			{
				PlayerProfile playerProfile = (PlayerProfile)obj;
				return this.Equals(playerProfile);
			}
			return false;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000AC98 File Offset: 0x00008E98
		public override int GetHashCode()
		{
			return (((((((((((this.Name != null) ? this.Name.GetHashCode() : 0) * 397) ^ this.Identifier.GetHashCode()) * 397) ^ this.Colour.GetHashCode()) * 397) ^ this.Cosmetics.GetHashCode()) * 397) ^ this.RequiresTutorial.GetHashCode()) * 397) ^ (int)this.Flags;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000AD22 File Offset: 0x00008F22
		public static bool operator ==(PlayerProfile left, PlayerProfile right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000AD2C File Offset: 0x00008F2C
		public static bool operator !=(PlayerProfile left, PlayerProfile right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000232 RID: 562
		[Key(0)]
		public string Name;

		// Token: 0x04000233 RID: 563
		[Key(1)]
		public Color Colour;

		// Token: 0x04000234 RID: 564
		[Key(2)]
		public PlayerOutfit Outfit;

		// Token: 0x04000235 RID: 565
		[Key(3)]
		public bool RequiresTutorial;

		// Token: 0x04000236 RID: 566
		[Key(4)]
		public DataObjectList Cosmetics;

		// Token: 0x04000237 RID: 567
		[Key(5)]
		public ProfileFlags Flags;

		// Token: 0x04000238 RID: 568
		[IgnoreMember]
		public ProfileIdentifier Identifier;
	}
}
