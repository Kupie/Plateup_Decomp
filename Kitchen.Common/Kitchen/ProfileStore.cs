using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;

namespace Kitchen
{
	// Token: 0x020000EA RID: 234
	public class ProfileStore
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000B2AE File Offset: 0x000094AE
		public static ProfileStore Main { get; } = new ProfileStore();

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000293 RID: 659 RVA: 0x0000B2B8 File Offset: 0x000094B8
		// (remove) Token: 0x06000294 RID: 660 RVA: 0x0000B2F0 File Offset: 0x000094F0
		public event Action<ProfileIdentifier> OnProfileChanged = delegate(ProfileIdentifier identifier)
		{
		};

		// Token: 0x06000295 RID: 661 RVA: 0x0000B328 File Offset: 0x00009528
		public ProfileStore()
		{
			InputSourceIdentifier.DefaultInputSource.OnBindingChange += this.OnBindingChange;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000B398 File Offset: 0x00009598
		private void OnBindingChange(int player, string action)
		{
			PlayerProfile profile = Players.Main.Get(player).Profile;
			if (profile.IsRealProfile)
			{
				this.ControlOverrides[profile.Identifier] = InputSourceIdentifier.DefaultInputSource.GetBindingString(player);
				this.Save();
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000B3E4 File Offset: 0x000095E4
		public void ApplyBindings(int player_id, ProfileIdentifier name)
		{
			if (string.IsNullOrEmpty(name))
			{
				InputSourceIdentifier.DefaultInputSource.ClearBindings(player_id);
				return;
			}
			string text;
			if (!this.ControlOverrides.TryGetValue(name, out text))
			{
				InputSourceIdentifier.DefaultInputSource.ClearBindings(player_id);
				return;
			}
			InputSourceIdentifier.DefaultInputSource.SetBindingString(player_id, text);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000B432 File Offset: 0x00009632
		public bool HasProfile(ProfileIdentifier name)
		{
			return this.Profiles.ContainsKey(name);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000B440 File Offset: 0x00009640
		public bool TryGetProfile(ProfileIdentifier name, out PlayerProfile profile)
		{
			bool flag = this.Profiles.TryGetValue(name, out profile);
			if (flag)
			{
				profile.Identifier = name;
			}
			return flag;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000B459 File Offset: 0x00009659
		public void Delete(ProfileIdentifier name)
		{
			if (this.Profiles.ContainsKey(name))
			{
				this.Profiles.Remove(name);
			}
			if (this.ControlOverrides.ContainsKey(name))
			{
				this.ControlOverrides.Remove(name);
			}
			this.Save();
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000B498 File Offset: 0x00009698
		public void SetProfile(ProfileIdentifier name, PlayerProfile profile)
		{
			PlayerProfile playerProfile;
			if (this.Profiles.TryGetValue(name, out playerProfile) && profile == playerProfile)
			{
				return;
			}
			this.Profiles[name] = profile;
			this.OnProfileChanged(name);
			this.Save();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000B4DE File Offset: 0x000096DE
		public List<PlayerProfile> AllProfiles()
		{
			return this.Profiles.Values.ToList<PlayerProfile>();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000B4F0 File Offset: 0x000096F0
		public List<ProfileIdentifier> AvailableProfiles()
		{
			IEnumerable<ProfileIdentifier> current_profiles = from p in Players.Main.All()
				where p.IsLocalUser && p.HasProfile
				select p.Profile.Identifier;
			return (from e in this.Profiles.Values
				where !current_profiles.Contains(e.Identifier)
				select e into p
				select p.Identifier).ToList<ProfileIdentifier>();
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000B5A0 File Offset: 0x000097A0
		public void Save()
		{
			Dictionary<ProfileIdentifier, PlayerProfile> dictionary = new Dictionary<ProfileIdentifier, PlayerProfile>();
			foreach (KeyValuePair<ProfileIdentifier, PlayerProfile> keyValuePair in this.Profiles)
			{
				if (keyValuePair.Value.IsRealProfile)
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			this.ProfileSave.Save(dictionary, this.ControlOverrides);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000B62C File Offset: 0x0000982C
		public void Load()
		{
			ValueTuple<Dictionary<ProfileIdentifier, PlayerProfile>, Dictionary<ProfileIdentifier, string>> valueTuple = this.ProfileSave.Load();
			this.Profiles = valueTuple.Item1;
			this.ControlOverrides = valueTuple.Item2;
		}

		// Token: 0x0400023D RID: 573
		private Dictionary<ProfileIdentifier, PlayerProfile> Profiles = new Dictionary<ProfileIdentifier, PlayerProfile>();

		// Token: 0x0400023E RID: 574
		private Dictionary<ProfileIdentifier, string> ControlOverrides = new Dictionary<ProfileIdentifier, string>();

		// Token: 0x0400023F RID: 575
		private ProfileSave ProfileSave = new ProfileSave();
	}
}
