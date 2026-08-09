using System;

namespace Kitchen
{
	// Token: 0x0200055A RID: 1370
	public struct MessageIdentifier : IEquatable<MessageIdentifier>
	{
		// Token: 0x06001039 RID: 4153 RVA: 0x00043D60 File Offset: 0x00041F60
		public bool Equals(MessageIdentifier other)
		{
			return this.Identifier.Equals(other.Identifier) && this.Type == other.Type && object.Equals(this.ResponseType, other.ResponseType);
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x00043D98 File Offset: 0x00041F98
		public override bool Equals(object obj)
		{
			if (obj is MessageIdentifier)
			{
				MessageIdentifier messageIdentifier = (MessageIdentifier)obj;
				return this.Equals(messageIdentifier);
			}
			return false;
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x00043DC0 File Offset: 0x00041FC0
		public override int GetHashCode()
		{
			return (((this.Identifier.GetHashCode() * 397) ^ (int)this.Type) * 397) ^ ((this.ResponseType != null) ? this.ResponseType.GetHashCode() : 0);
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x00043E0E File Offset: 0x0004200E
		public static bool operator ==(MessageIdentifier left, MessageIdentifier right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x00043E18 File Offset: 0x00042018
		public static bool operator !=(MessageIdentifier left, MessageIdentifier right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000DAD RID: 3501
		public ViewIdentifier Identifier;

		// Token: 0x04000DAE RID: 3502
		public MessageType Type;

		// Token: 0x04000DAF RID: 3503
		public Type ResponseType;
	}
}
