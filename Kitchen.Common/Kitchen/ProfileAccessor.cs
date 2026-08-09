using System;
using KitchenData;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000E9 RID: 233
	public static class ProfileAccessor
	{
		// Token: 0x06000286 RID: 646 RVA: 0x0000B060 File Offset: 0x00009260
		private static PlayerProfile GetOrCreateProfile(ProfileIdentifier identifier, string name = null)
		{
			PlayerProfile playerProfile;
			if (ProfileStore.Main.TryGetProfile(identifier, out playerProfile))
			{
				if (name != null)
				{
					playerProfile.Name = name;
				}
				return playerProfile;
			}
			PlayerProfile @default = PlayerProfile.Default;
			@default.Identifier = identifier;
			@default.Name = name ?? identifier;
			@default.RequiresTutorial = true;
			ProfileAccessor.Set(identifier, @default);
			return @default;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000B0B9 File Offset: 0x000092B9
		public static bool IsValidProfileName(string new_profile)
		{
			return !string.IsNullOrEmpty(new_profile) && !ProfileStore.Main.HasProfile((ProfileIdentifier)new_profile);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000B0DA File Offset: 0x000092DA
		public static PlayerProfile EnsureProfile(PlatformUser user)
		{
			return ProfileAccessor.GetOrCreateProfile((ProfileIdentifier)Platform.Current.GetIdentifierString(user), Platform.Current.GetDisplayName(user));
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000B0FC File Offset: 0x000092FC
		public static bool CreateProfile(string new_profile, PlayerProfile base_profile)
		{
			if (!ProfileAccessor.IsValidProfileName(new_profile))
			{
				return false;
			}
			ProfileIdentifier profileIdentifier = (ProfileIdentifier)new_profile;
			base_profile.Identifier = profileIdentifier;
			base_profile.Name = new_profile;
			ProfileStore.Main.SetProfile(profileIdentifier, base_profile);
			return true;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000B137 File Offset: 0x00009337
		public static bool CreateAndActivateProfile(int player_id, string new_profile)
		{
			if (!ProfileAccessor.CreateProfile(new_profile, Players.Main.Get(player_id).Profile))
			{
				return false;
			}
			Players.Main.SetActiveProfile(player_id, (ProfileIdentifier)new_profile);
			return true;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000B168 File Offset: 0x00009368
		public static void SetNeedsTutorial(int player_id, bool needs_tutorial)
		{
			ProfileIdentifier profileIdentifier;
			if (Players.Main.TryGetActiveProfile(player_id, out profileIdentifier))
			{
				ProfileAccessor.SetNeedsTutorial(profileIdentifier, needs_tutorial);
				return;
			}
			Debug.LogWarning(string.Format("Tried to set needs_tutorial state for non-existent player {0}", player_id));
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000B1A4 File Offset: 0x000093A4
		public static void SetNeedsTutorial(ProfileIdentifier identifier, bool needs_tutorial)
		{
			PlayerProfile orCreateProfile = ProfileAccessor.GetOrCreateProfile(identifier, null);
			orCreateProfile.RequiresTutorial = needs_tutorial;
			ProfileAccessor.Set(identifier, orCreateProfile);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000B1C8 File Offset: 0x000093C8
		public static void SetCosmetic(int player_id, PlayerCosmetic cosmetic)
		{
			ProfileIdentifier profileIdentifier;
			if (Players.Main.TryGetActiveProfile(player_id, out profileIdentifier))
			{
				ProfileAccessor.SetCosmetic(profileIdentifier, cosmetic);
				return;
			}
			Debug.LogWarning(string.Format("Tried to set cosmetic state for non-existent player {0}", player_id));
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B204 File Offset: 0x00009404
		public static void SetCosmetic(ProfileIdentifier identifier, PlayerCosmetic cosmetic)
		{
			PlayerProfile orCreateProfile = ProfileAccessor.GetOrCreateProfile(identifier, null);
			orCreateProfile.Cosmetics = CPlayerCosmetics.Set(orCreateProfile.Cosmetics, cosmetic.CosmeticType, cosmetic.ID);
			ProfileAccessor.Set(identifier, orCreateProfile);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000B240 File Offset: 0x00009440
		public static void SetColour(int player_id, Color colour)
		{
			ProfileIdentifier profileIdentifier;
			if (Players.Main.TryGetActiveProfile(player_id, out profileIdentifier))
			{
				ProfileAccessor.SetColour(profileIdentifier, colour);
				return;
			}
			Debug.LogWarning(string.Format("Tried to set colour state for non-existent player {0}", player_id));
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000B27C File Offset: 0x0000947C
		public static void SetColour(ProfileIdentifier identifier, Color colour)
		{
			PlayerProfile orCreateProfile = ProfileAccessor.GetOrCreateProfile(identifier, null);
			orCreateProfile.Colour = colour;
			ProfileAccessor.Set(identifier, orCreateProfile);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000B2A0 File Offset: 0x000094A0
		private static void Set(ProfileIdentifier identifier, PlayerProfile profile)
		{
			ProfileStore.Main.SetProfile(identifier, profile);
		}
	}
}
