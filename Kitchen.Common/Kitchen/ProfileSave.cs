using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020000E8 RID: 232
	[MessagePackObject(false)]
	[Serializable]
	public class ProfileSave
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0000AE34 File Offset: 0x00009034
		[return: TupleElementNames(new string[] { "profiles", "control_overrides" })]
		public ValueTuple<Dictionary<ProfileIdentifier, PlayerProfile>, Dictionary<ProfileIdentifier, string>> Load()
		{
			ProfileSave profileSave;
			if (Persistence.Profile.Load<ProfileSave>(out profileSave) && profileSave != null)
			{
				this.Profiles = profileSave.Profiles;
				this.ControlOverrides = profileSave.ControlOverrides;
			}
			if (this.Profiles == null)
			{
				this.Profiles = new Dictionary<string, PlayerProfile>();
			}
			if (this.ControlOverrides == null)
			{
				this.ControlOverrides = new Dictionary<string, string>();
			}
			Dictionary<ProfileIdentifier, PlayerProfile> dictionary = new Dictionary<ProfileIdentifier, PlayerProfile>();
			Dictionary<ProfileIdentifier, string> dictionary2 = new Dictionary<ProfileIdentifier, string>();
			foreach (KeyValuePair<string, PlayerProfile> keyValuePair in this.Profiles)
			{
				PlayerProfile value = keyValuePair.Value;
				value.Identifier = (ProfileIdentifier)keyValuePair.Key;
				dictionary.Add(value.Identifier, value);
			}
			foreach (KeyValuePair<string, string> keyValuePair2 in this.ControlOverrides)
			{
				dictionary2.Add((ProfileIdentifier)keyValuePair2.Key, keyValuePair2.Value);
			}
			return new ValueTuple<Dictionary<ProfileIdentifier, PlayerProfile>, Dictionary<ProfileIdentifier, string>>(dictionary, dictionary2);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000AF64 File Offset: 0x00009164
		public void Save(Dictionary<ProfileIdentifier, PlayerProfile> profiles, Dictionary<ProfileIdentifier, string> control_overrides)
		{
			this.ControlOverrides.Clear();
			this.Profiles.Clear();
			foreach (KeyValuePair<ProfileIdentifier, PlayerProfile> keyValuePair in profiles)
			{
				this.Profiles.Add(keyValuePair.Key, keyValuePair.Value);
			}
			foreach (KeyValuePair<ProfileIdentifier, string> keyValuePair2 in control_overrides)
			{
				this.ControlOverrides.Add(keyValuePair2.Key, keyValuePair2.Value);
			}
			Persistence.Profile.Save<ProfileSave>(this);
		}

		// Token: 0x0400023A RID: 570
		[Key(0)]
		public Dictionary<string, PlayerProfile> Profiles = new Dictionary<string, PlayerProfile>();

		// Token: 0x0400023B RID: 571
		[Key(1)]
		public Dictionary<string, string> ControlOverrides = new Dictionary<string, string>();
	}
}
