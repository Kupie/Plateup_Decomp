using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using KitchenData;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005D3 RID: 1491
	public class MusicSource : MonoBehaviour
	{
		// Token: 0x060011C1 RID: 4545 RVA: 0x00049750 File Offset: 0x00047950
		public void PlayNewTrack(bool play_menu = false)
		{
			this.State = MusicState.Loop;
			Season current_season = Seasons.GetSeason();
			bool has_setting_tracks = this.SoundTracks.Any((MusicTrack i) => i.Settings != null && i.Settings.Contains(GameInfo.CurrentSetting));
			bool has_season_menu_tracks = this.SoundTracks.Any((MusicTrack i) => i.IsMenuTrack && i.Season == current_season);
			List<ValueTuple<MusicTrack, int>> list = this.SoundTracks.Select((MusicTrack track, int index) => new ValueTuple<MusicTrack, int>(track, index)).Where(delegate([TupleElementNames(new string[] { "track", "index" })] ValueTuple<MusicTrack, int> pair)
			{
				if (play_menu)
				{
					if (!pair.Item1.IsMenuTrack)
					{
						return false;
					}
					if (!has_season_menu_tracks)
					{
						return pair.Item1.Season == Season.Normal;
					}
					return pair.Item1.Season == current_season;
				}
				else
				{
					if (pair.Item1.IsMenuTrack)
					{
						return false;
					}
					bool flag = !pair.Item1.Settings.IsNullOrEmpty<RestaurantSetting>();
					if (has_setting_tracks)
					{
						return flag && pair.Item1.Settings.Contains(GameInfo.CurrentSetting);
					}
					return !flag;
				}
			}).ToList<ValueTuple<MusicTrack, int>>();
			this.CurrentTrack = ((list.Count == 0) ? 0 : list.Random<ValueTuple<MusicTrack, int>>().Item2);
			Debug.LogWarning("Playing " + this.SoundTracks[this.CurrentTrack].name);
			this.PlayClip(this.SoundTracks[this.CurrentTrack].Intro);
			this.SourceBackground.TransitionTime = 1f;
			this.SourceBackground.Stop();
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00049882 File Offset: 0x00047A82
		public void RequestOutro()
		{
			if (this.State == MusicState.None)
			{
				return;
			}
			this.State = MusicState.OutroQueued;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00049894 File Offset: 0x00047A94
		public void Stop()
		{
			this.State = MusicState.None;
			this.SourceA.Stop();
			this.SourceB.Stop();
			this.SourceBackground.TransitionTime = 10f;
			this.SourceBackground.Play();
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x000498CE File Offset: 0x00047ACE
		public void Start()
		{
			this.SourceA = this.CreateSource();
			this.SourceB = this.CreateSource();
			this.CreateBackground();
			this.PlayNewTrack(true);
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x000498F5 File Offset: 0x00047AF5
		private AudioSource CreateSource()
		{
			GameObject gameObject = new GameObject("Sound Source");
			gameObject.transform.SetParent(base.transform);
			AudioSource audioSource = gameObject.AddComponent<AudioSource>();
			audioSource.loop = false;
			audioSource.volume = 0f;
			return audioSource;
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0004992C File Offset: 0x00047B2C
		private void CreateBackground()
		{
			GameObject gameObject = new GameObject("Background Source");
			gameObject.transform.SetParent(base.transform);
			SoundSource soundSource = gameObject.AddComponent<SoundSource>();
			soundSource.Configure(SoundCategory.Music, this.BackgroundClip);
			soundSource.TransitionTime = 10f;
			soundSource.VolumeMultiplier = 0.5f;
			soundSource.ShouldLoop = true;
			soundSource.Stop();
			this.SourceBackground = soundSource;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x00049991 File Offset: 0x00047B91
		private AudioSource ActiveSource
		{
			get
			{
				return this.GetSource(true);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0004999A File Offset: 0x00047B9A
		private AudioSource InactiveSource
		{
			get
			{
				return this.GetSource(false);
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x000499A3 File Offset: 0x00047BA3
		private AudioSource GetSource(bool current = true)
		{
			if (this.SourceA.isPlaying != current)
			{
				return this.SourceB;
			}
			return this.SourceA;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x000499C0 File Offset: 0x00047BC0
		private double ClipDuration(AudioClip clip)
		{
			return (double)clip.samples / (double)clip.frequency;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x000499D4 File Offset: 0x00047BD4
		protected void Update()
		{
			float volume = VolumeManagement.GetVolume(SoundCategory.Music);
			this.ActiveSource.volume = volume;
			this.InactiveSource.volume = volume;
			if (this.State == MusicState.None)
			{
				return;
			}
			if (AudioSettings.dspTime > this.NextClipScheduleTime - 1.0)
			{
				if (this.State == MusicState.OutroPlaying)
				{
					this.SourceBackground.Play();
					this.State = MusicState.None;
				}
				else
				{
					this.QueueClip(this.GetNextClip());
					if (this.State == MusicState.OutroQueued)
					{
						this.State = MusicState.OutroPlaying;
					}
				}
			}
			if (this.ActiveSource.clip != null)
			{
				this.PositionInClip = this.ActiveSource.time / this.ActiveSource.clip.length;
			}
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00049A8E File Offset: 0x00047C8E
		private AudioClip GetNextClip()
		{
			if (this.State == MusicState.OutroQueued)
			{
				return this.SoundTracks[this.CurrentTrack].Outro;
			}
			return this.SoundTracks[this.CurrentTrack].Loops.Random<AudioClip>();
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00049ACB File Offset: 0x00047CCB
		private void QueueClip(AudioClip clip)
		{
			this.InactiveSource.Stop();
			this.InactiveSource.clip = clip;
			this.InactiveSource.PlayScheduled(this.NextClipScheduleTime);
			this.NextClipScheduleTime += this.ClipDuration(clip);
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00049B0C File Offset: 0x00047D0C
		private void PlayClip(AudioClip clip)
		{
			this.SourceB.Stop();
			this.SourceA.clip = clip;
			this.SourceA.PlayScheduled(AudioSettings.dspTime + 5.0);
			this.NextClipScheduleTime = AudioSettings.dspTime + 5.0 + this.ClipDuration(clip);
			this.SourceA.SetScheduledEndTime(this.NextClipScheduleTime);
		}

		// Token: 0x04000F17 RID: 3863
		private AudioSource SourceA;

		// Token: 0x04000F18 RID: 3864
		private AudioSource SourceB;

		// Token: 0x04000F19 RID: 3865
		private SoundSource SourceBackground;

		// Token: 0x04000F1A RID: 3866
		public AudioClip BackgroundClip;

		// Token: 0x04000F1B RID: 3867
		public List<MusicTrack> SoundTracks = new List<MusicTrack>();

		// Token: 0x04000F1C RID: 3868
		private MusicState State;

		// Token: 0x04000F1D RID: 3869
		private int CurrentTrack;

		// Token: 0x04000F1E RID: 3870
		[Range(0f, 1f)]
		public float PositionInClip;

		// Token: 0x04000F1F RID: 3871
		private double NextClipScheduleTime;
	}
}
