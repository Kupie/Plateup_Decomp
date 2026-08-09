using System;
using Controllers;
using Kitchen.NetworkSupport;
using MessagePack;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000E0 RID: 224
	[MessagePackObject(false)]
	[Serializable]
	public struct PlayerInfo
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000A07D File Offset: 0x0000827D
		[IgnoreMember]
		public bool HasProfile
		{
			get
			{
				return this.Profile.IsRealProfile;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000A08A File Offset: 0x0000828A
		[IgnoreMember]
		public bool IsLocalUser
		{
			get
			{
				return this.Identifier == InputSourceIdentifier.Identifier;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000A09C File Offset: 0x0000829C
		[IgnoreMember]
		public string Name
		{
			get
			{
				if (!this.HasProfile)
				{
					return this.Username;
				}
				return this.Profile.Name;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000A0B8 File Offset: 0x000082B8
		[IgnoreMember]
		public bool IsJoining
		{
			get
			{
				return this.JoinProgress > -0.5f;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000A0C7 File Offset: 0x000082C7
		[IgnoreMember]
		public string PrimaryName
		{
			get
			{
				if (!this.IsLocalUser)
				{
					return this.Profile.Name;
				}
				if (PlatformSettings.OnlyUseSingleNames)
				{
					return this.Username;
				}
				return this.Profile.Name;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000A0F6 File Offset: 0x000082F6
		[IgnoreMember]
		public string SecondaryName
		{
			get
			{
				if (!PlatformSettings.OnlyUseSingleNames)
				{
					return this.Username;
				}
				if (this.IsLocalUser)
				{
					return Platform.Current.GetInfoString(InputSourceIdentifier.Default.GetPlatformUser(this.ID));
				}
				return "";
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000A12E File Offset: 0x0000832E
		public void UpdateFromRemote(PlayerInfo remote_update)
		{
			this.Connection = remote_update.Connection;
			this.JoinProgress = remote_update.JoinProgress;
			this.Index = remote_update.Index;
			this.IsReportedDisconnectedByServer = false;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000A15B File Offset: 0x0000835B
		public void RemovedByRemote()
		{
			this.IsReportedDisconnectedByServer = true;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000A164 File Offset: 0x00008364
		public static PlayerInfo Default(int id)
		{
			PlatformUser platformUser = InputSourceIdentifier.Default.GetPlatformUser(id);
			return new PlayerInfo
			{
				ID = id,
				Connection = ConnectionType.Local,
				Identifier = InputSourceIdentifier.Identifier,
				Username = Platform.Current.GetDisplayName(platformUser),
				Profile = PlayerProfile.Default,
				JoinProgress = 0f
			};
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000A1CC File Offset: 0x000083CC
		public string ColouredNameString()
		{
			string text = ColorUtility.ToHtmlStringRGB(this.Profile.Colour);
			return string.Concat(new string[] { "<color=#", text, ">", this.Name, "</color>" });
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000A21A File Offset: 0x0000841A
		public bool IsChangedFrom(PlayerInfo other)
		{
			return this.IsNonJoiningProgressChangedFrom(other) || Math.Abs(this.JoinProgress - other.JoinProgress) > 0.001f;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000A240 File Offset: 0x00008440
		public bool IsNonJoiningProgressChangedFrom(PlayerInfo other)
		{
			return this.ID != other.ID || this.Connection != other.Connection || this.Identifier != other.Identifier || this.Username != other.Username || this.Profile != other.Profile || this.Index != other.Index;
		}

		// Token: 0x04000215 RID: 533
		[Key(1)]
		public int ID;

		// Token: 0x04000216 RID: 534
		[Key(2)]
		public ConnectionType Connection;

		// Token: 0x04000217 RID: 535
		[Key(3)]
		public SourceIdentifier Identifier;

		// Token: 0x04000218 RID: 536
		[Key(4)]
		public string Username;

		// Token: 0x04000219 RID: 537
		[Key(5)]
		public PlayerProfile Profile;

		// Token: 0x0400021A RID: 538
		[Key(6)]
		public float JoinProgress;

		// Token: 0x0400021B RID: 539
		[Key(7)]
		public int Index;

		// Token: 0x0400021C RID: 540
		[Key(9)]
		public bool IsReportedDisconnectedByServer;

		// Token: 0x0400021D RID: 541
		[IgnoreMember]
		public bool HasAppliedBindings;
	}
}
