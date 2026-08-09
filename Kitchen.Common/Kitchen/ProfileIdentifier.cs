using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020000E7 RID: 231
	[MessagePackObject(false)]
	[Serializable]
	public struct ProfileIdentifier : IEquatable<ProfileIdentifier>
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000AD3C File Offset: 0x00008F3C
		public static ProfileIdentifier Generic
		{
			get
			{
				return new ProfileIdentifier
				{
					_Value = "PROFILE"
				};
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000AD60 File Offset: 0x00008F60
		public static ProfileIdentifier Default
		{
			get
			{
				return new ProfileIdentifier
				{
					_Value = "Player"
				};
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000AD84 File Offset: 0x00008F84
		public static ProfileIdentifier New(string x)
		{
			return new ProfileIdentifier
			{
				_Value = x
			};
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000ADA2 File Offset: 0x00008FA2
		public static implicit operator string(ProfileIdentifier x)
		{
			return x._Value;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000ADAC File Offset: 0x00008FAC
		public static explicit operator ProfileIdentifier(string x)
		{
			return new ProfileIdentifier
			{
				_Value = x
			};
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000ADA2 File Offset: 0x00008FA2
		public override string ToString()
		{
			return this._Value;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000ADCA File Offset: 0x00008FCA
		public bool Equals(ProfileIdentifier other)
		{
			return this._Value == other._Value;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000ADE0 File Offset: 0x00008FE0
		public override bool Equals(object obj)
		{
			if (obj is ProfileIdentifier)
			{
				ProfileIdentifier profileIdentifier = (ProfileIdentifier)obj;
				return this.Equals(profileIdentifier);
			}
			return false;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000AE05 File Offset: 0x00009005
		public override int GetHashCode()
		{
			if (this._Value != null)
			{
				return this._Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000AE1C File Offset: 0x0000901C
		public static bool operator ==(ProfileIdentifier left, ProfileIdentifier right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000AE26 File Offset: 0x00009026
		public static bool operator !=(ProfileIdentifier left, ProfileIdentifier right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000239 RID: 569
		[Key(0)]
		public string _Value;
	}
}
