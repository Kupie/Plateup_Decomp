using System;
using System.Collections.Generic;
using Controllers;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200016E RID: 366
	public class PlayerDisconnectView : MonoBehaviour
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0001296C File Offset: 0x00010B6C
		private ControllerIcons Icons
		{
			get
			{
				return GameData.Main.GlobalLocalisation.ControllerIcons;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0001297D File Offset: 0x00010B7D
		public bool IsActive
		{
			get
			{
				return this.MissingPlayer != 0;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle MemoryManagerHandle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00012990 File Offset: 0x00010B90
		private void OnDestroy()
		{
			this.MemoryManagerHandle.Dispose();
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x000129AC File Offset: 0x00010BAC
		private void Update()
		{
			if (InputSourceIdentifier.DefaultInputSource == null)
			{
				return;
			}
			if (!this.IsActive)
			{
				InputSourceIdentifier.DefaultInputSource.DisconnectedPlayers(this.DisconnectedPlayers);
				using (List<int>.Enumerator enumerator = this.DisconnectedPlayers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int num = enumerator.Current;
						if (Players.Main.Has(num))
						{
							this.CreateForPlayer(num);
							break;
						}
					}
					return;
				}
			}
			if (!InputSourceIdentifier.DefaultInputSource.IsPlayerDisconnected(this.MissingPlayer))
			{
				this.Clear();
				return;
			}
			if (InputSourceIdentifier.DefaultInputSource.AnyPlayerPressingMenu())
			{
				InputSourceIdentifier.DefaultInputSource.MakeRequest(this.MissingPlayer, GameStateRequest.Disconnect);
				this.Clear();
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00012A6C File Offset: 0x00010C6C
		private void CreateForPlayer(int player)
		{
			this.Text.text = GameData.Main.GlobalLocalisation.GetPlatformPrompt("DISCONNECTION_PROMPT");
			PlayerInfo playerInfo = Players.Main.Get(player);
			this.MemoryManagerHandle.Register<Material>(this.Panel.material).SetColor(PlayerDisconnectView.Highlight, playerInfo.Profile.Colour);
			this.Container.SetActive(true);
			this.MissingPlayer = player;
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				InputSourceIdentifier.DefaultInputSource.MakeRequest(player, GameStateRequest.InLocalMenu);
				this.GlobalLock = InputSourceIdentifier.DefaultInputSource.SetLock(PlayerLockState.PauseAndLockMenu);
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00012B09 File Offset: 0x00010D09
		private void Clear()
		{
			this.Container.SetActive(false);
			if (InputSourceIdentifier.DefaultInputSource != null)
			{
				InputSourceIdentifier.DefaultInputSource.ReleaseLock(this.GlobalLock);
			}
			this.MissingPlayer = 0;
		}

		// Token: 0x040003EC RID: 1004
		public int MissingPlayer;

		// Token: 0x040003ED RID: 1005
		public InputLock.Lock GlobalLock;

		// Token: 0x040003EE RID: 1006
		public GameObject Container;

		// Token: 0x040003EF RID: 1007
		public Renderer Panel;

		// Token: 0x040003F0 RID: 1008
		public TextMeshPro Text;

		// Token: 0x040003F1 RID: 1009
		private List<int> DisconnectedPlayers = new List<int>();

		// Token: 0x040003F2 RID: 1010
		private static readonly int Highlight = Shader.PropertyToID("_Highlight");

		// Token: 0x040003F3 RID: 1011
		[SerializeField]
		private SwapOutDefaultButtonPrompt PromptSwapper;
	}
}
