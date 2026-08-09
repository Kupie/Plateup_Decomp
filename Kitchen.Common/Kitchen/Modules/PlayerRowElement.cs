using System;
using KitchenData;
using Platforms;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000611 RID: 1553
	public class PlayerRowElement : Element
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06001301 RID: 4865 RVA: 0x0004E200 File Offset: 0x0004C400
		// (remove) Token: 0x06001302 RID: 4866 RVA: 0x0004E238 File Offset: 0x0004C438
		public event Action OnKick = delegate
		{
		};

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06001303 RID: 4867 RVA: 0x0004E270 File Offset: 0x0004C470
		// (remove) Token: 0x06001304 RID: 4868 RVA: 0x0004E2A8 File Offset: 0x0004C4A8
		public event Action OnRemovePlayer = delegate
		{
		};

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x0004E2E0 File Offset: 0x0004C4E0
		public override void Initialise()
		{
			base.Initialise();
			this.Kick.Initialise();
			this.RemovePlayer.Initialise();
			this.OpenPlatformProfile.Initialise();
			this.Kick.OnActivate += delegate
			{
				this.OnKick();
			};
			this.RemovePlayer.OnActivate += delegate
			{
				this.OnRemovePlayer();
			};
			this.OpenPlatformProfile.OnActivate += this.OpenProfileCard;
			this.Kick.SetLabel(GameData.Main.GlobalLocalisation["MENU_KICK_PLAYER"]);
			this.RemovePlayer.SetLabel(GameData.Main.GlobalLocalisation["MENU_REMOVE_INPUT"]);
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x0004E39C File Offset: 0x0004C59C
		public void AddSubmodules(ModuleSet set)
		{
			set.AddModule(this.OpenPlatformProfile, base.Position + this.OpenPlatformProfile.Position);
			set.AddModule(this.Kick, base.Position + this.Kick.Position);
			set.AddModule(this.RemovePlayer, base.Position + this.RemovePlayer.Position);
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0004E410 File Offset: 0x0004C610
		public void SetPeer(string username)
		{
			this.Kick.SetSelectable(Session.NetworkedPlayState.IsOwnGame(), false);
			this.RemovePlayer.SetSelectable(false, false);
			this.OpenPlatformProfile.SetLabel(username);
			this.OpenPlatformProfile.SetSelectable(PlatformSettings.SupportsUsernameLookup, true);
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0004E460 File Offset: 0x0004C660
		public void SetPlayer(string username, PlayerInfo player)
		{
			this.PlayerInfo = player;
			this.Kick.SetSelectable(!player.IsLocalUser && Session.NetworkedPlayState.IsOwnGame(), false);
			this.RemovePlayer.SetSelectable(!player.IsLocalUser && Session.NetworkedPlayState.IsOwnGame(), false);
			this.OpenPlatformProfile.SetLabel(player.PrimaryName);
			this.OpenPlatformProfile.SetColour(player.Profile.Colour);
			this.OpenPlatformProfile.SetSelectable(PlatformSettings.SupportsUsernameLookup, true);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x000034D0 File Offset: 0x000016D0
		public void OpenProfileCard()
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x0004E4F4 File Offset: 0x0004C6F4
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds
				{
					center = ((this != null) ? base.transform.localPosition : Vector3.zero),
					size = new Vector3(6f, 0.6f, 0.1f)
				};
			}
		}

		// Token: 0x04001028 RID: 4136
		[Header("References")]
		[SerializeField]
		private TextMeshPro PlayerName;

		// Token: 0x04001029 RID: 4137
		[SerializeField]
		private ButtonElement Kick;

		// Token: 0x0400102A RID: 4138
		[SerializeField]
		private ButtonElement RemovePlayer;

		// Token: 0x0400102B RID: 4139
		[SerializeField]
		private ButtonElement OpenPlatformProfile;

		// Token: 0x0400102C RID: 4140
		private PlayerInfo PlayerInfo;
	}
}
