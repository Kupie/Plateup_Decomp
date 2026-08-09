using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cinemachine;
using Controllers;
using JetBrains.Annotations;
using Kitchen.NetworkSupport;
using KitchenData;
using KitchenMods;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000322 RID: 802
	public class GameCreator : MonoBehaviour
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0002A8B9 File Offset: 0x00028AB9
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0002A8C1 File Offset: 0x00028AC1
		[HideInInspector]
		public World CurrentWorld { get; private set; }

		// Token: 0x060009AC RID: 2476 RVA: 0x0002A8CA File Offset: 0x00028ACA
		public void JoinOwnWorld(bool networked = true)
		{
			this.QueueJoin(GameSetupMode.Server, networked, NonNetworkedTarget.Host);
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002A8DE File Offset: 0x00028ADE
		public void JoinOtherWorld(INetworkTarget target)
		{
			this.QueueJoin(GameSetupMode.Client, true, target);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0002A8E9 File Offset: 0x00028AE9
		private void QueueJoin(GameSetupMode mode, bool networked, INetworkTarget target)
		{
			this.RequestJoinMode = mode;
			this.RequestJoinTarget = target;
			this.RequestAllowNetworking = networked;
			this.HasQueuedJoinRequest = true;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002A908 File Offset: 0x00028B08
		private async void InitialiseGame()
		{
			while (Platform.Current == null)
			{
				await Task.Delay(100);
			}
			string[] array = ((PlatformSettings.IsEditor && this.DebugCommandLine != "") ? this.DebugCommandLine.Split(new char[] { ' ' }) : null);
			GameInfo.CurrentScene = SceneType.Null;
			ModuleDirectory.Main = this.ModuleDirectory;
			Preferences.Load();
			if (Localisation.CurrentLocale == Locale.Default || !PlatformSettings.SupportsLanguageSelection)
			{
				try
				{
					Localisation.CurrentLocale = HandleCommandLine.ParseForLocale(array);
				}
				catch
				{
					Localisation.CurrentLocale = Locale.English;
				}
			}
			this.PerformInitialSetup();
			if (!this.ShowErrorIfAnyFailedMods())
			{
				this.FindInitialEntrypoint(array);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0002A941 File Offset: 0x00028B41
		private void Start()
		{
			this.InitialiseGame();
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0002A94C File Offset: 0x00028B4C
		private async void FindInitialEntrypoint(string[] args)
		{
			try
			{
				INetworkTarget networkTarget = await HandleCommandLine.ParseForConnectionTarget(args);
				if (networkTarget != null && !networkTarget.IsHostMode)
				{
					Session.JoinGame(networkTarget, true);
				}
				else
				{
					this.MainMenu.BeginSplash();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				this.MainMenu.BeginSplash();
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0002A990 File Offset: 0x00028B90
		private void PerformInitialSetup()
		{
			Debug.Log("Initialising PlateUp! " + Application.version);
			Session.GameCreator = this;
			this.InputSource = new InputSource();
			this.InputSource.Setup(true);
			ProfileStore.Main.Load();
			Players.Main = new Players();
			this.ModLoader = new ModLoader();
			if (Application.isEditor)
			{
				this.Data.Populate();
			}
			this.GameData = this.Data.BuildGameData();
			GameData.Main = this.GameData;
			CinemachineFramingTransposer cinemachineFramingTransposer = this.CinemachineCamera.AddCinemachineComponent<CinemachineFramingTransposer>();
			cinemachineFramingTransposer.m_AdjustmentMode = CinemachineFramingTransposer.AdjustmentMode.DollyThenZoom;
			cinemachineFramingTransposer.m_GroupFramingSize = 1.2f;
			cinemachineFramingTransposer.m_MinimumDistance = 30f;
			cinemachineFramingTransposer.m_MaximumDistance = 40f;
			cinemachineFramingTransposer.m_MinimumFOV = 10f;
			cinemachineFramingTransposer.m_MaximumFOV = 25f;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002AA64 File Offset: 0x00028C64
		private bool ShowErrorIfAnyFailedMods()
		{
			List<Mod> failed = this.ModLoader.GetFailedMods();
			if (failed.Count == 0)
			{
				return false;
			}
			string loc = GameData.Main.GlobalLocalisation["ERROR_FAILED_TO_LOAD_MODS"];
			this.ModLoader.PopulateNames(failed).ContinueWith(delegate(Task<List<Mod>> x)
			{
				List<string> list = ((x.Status == TaskStatus.RanToCompletion) ? x.Result : failed).Select(delegate(Mod x)
				{
					string text4 = ((x.ID == 0UL) ? "local" : x.ID.ToString());
					return x.Name + " (" + text4 + ")";
				}).ToList<string>();
				string text = "\n- ";
				string text2 = text + string.Join(text, list);
				string text3 = string.Format(loc, text2);
				this.MainMenu.BeginError(text3);
			});
			return true;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0002AADC File Offset: 0x00028CDC
		private void InjectMods(World world)
		{
			ModInjectionContext modInjectionContext = new ModInjectionContext
			{
				World = world,
				Constructor = this.Data
			};
			this.ModLoader.InjectMods(modInjectionContext);
			GameData gameData = modInjectionContext.Constructor.BuildGameData();
			if (GameData.Main != null)
			{
				GameData.Main.Dispose();
			}
			GameData.Main = gameData;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002AB38 File Offset: 0x00028D38
		private async void CreateGameWorld(GameSetupMode mode, INetworkTarget target)
		{
			if (this.CurrentWorld != null && this.CurrentWorld.IsCreated)
			{
				try
				{
					this.CurrentWorld.Dispose();
				}
				catch (Exception)
				{
				}
			}
			World createdWorld = new WorldBootstrapper("Game", mode).CreatedWorld;
			this.InjectMods(createdWorld);
			World.DefaultGameObjectInjectionWorld = createdWorld;
			EntityManager entityManager = createdWorld.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPersistThroughSceneChanges),
				typeof(SAssetDirectory),
				typeof(CDoNotPersist)
			});
			entityManager.AddSharedComponentData<CViewDirectory>(entity, new CViewDirectory
			{
				Directory = this.Directory,
				UIContainer = this.UIContainer,
				UIBounds = ViewHelpers.GetOrthoCameraBounds(this.UICamera),
				UICamera = this.UICamera
			});
			RouterManager existingSystem = createdWorld.GetExistingSystem<RouterManager>();
			existingSystem.SetViewBoundsMaintainer(new ViewBoundsMaintainer(this.TargetGroup));
			existingSystem.AddInputSource(this.InputSource);
			existingSystem.SetupRouters(target, this.RequestAllowNetworking);
			if (mode == GameSetupMode.Server)
			{
				Persistence.Progress.Load(createdWorld.EntityManager);
				bool flag = Session.RetainedPlayers.Any(delegate(RetainedPlayer p)
				{
					PlayerProfile playerProfile2;
					return !ProfileStore.Main.TryGetProfile(p.PlayerProfile, out playerProfile2) || playerProfile2.RequiresTutorial;
				});
				this.InstantJoinDefaultPlayers(createdWorld);
				Entity entity2 = entityManager.CreateEntity(new ComponentType[] { typeof(SPerformSceneTransition) });
				entityManager.AddComponentData<SPerformSceneTransition>(entity2, new SPerformSceneTransition
				{
					NextScene = (flag ? SceneType.Tutorial : SceneType.Franchise)
				});
			}
			foreach (RetainedPlayer retainedPlayer in Session.RetainedPlayers)
			{
				ProfileIdentifier playerProfile = retainedPlayer.PlayerProfile;
				ProfileAccessor.SetNeedsTutorial(playerProfile, false);
				Players.Main.AddLocalPlayer(retainedPlayer.InputPlayerID, playerProfile);
			}
			Session.NetworkedPlayState = ((mode == GameSetupMode.Client) ? NetworkedPlayState.Client : (this.RequestAllowNetworking ? NetworkedPlayState.Host : NetworkedPlayState.NotNetworked));
			this.CurrentWorld = createdWorld;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0002AB84 File Offset: 0x00028D84
		public void InstantJoinDefaultPlayers(World world)
		{
			foreach (RetainedPlayer retainedPlayer in Session.RetainedPlayers)
			{
				Player player;
				if (world.GetExistingSystem<PlayerManager>().GetPlayer(retainedPlayer.InputPlayerID, out player, true, InputSourceIdentifier.Identifier))
				{
					this.InstantJoinPlayer(retainedPlayer.InputPlayerID, retainedPlayer.PlayerProfile);
				}
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002ABFC File Offset: 0x00028DFC
		public void InstantJoinPlayer(int player_id, ProfileIdentifier profile)
		{
			this.InputSource.MakeRequest(player_id, GameStateRequest.InstantJoin);
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002AC0C File Offset: 0x00028E0C
		private void Update()
		{
			InputSource inputSource = this.InputSource;
			if (inputSource != null)
			{
				inputSource.Update();
			}
			if (Platform.Current != null)
			{
				Platform.Current.Update();
				Platform.Current.UpdateUsers(Players.Main.LocalUsers);
				NetworkInviteData invite = Session.GetInvite();
				Platform.Current.CurrentInvitation = invite;
				Platform.Current.NetworkPlayState = Session.NetworkedPlayState;
				Session.GetConnectedPlayers(ref this._RemoteUserCache);
				Platform.Current.RemotePeerCount = this._RemoteUserCache.Count;
				foreach (PlatformUser platformUser in Platform.Current.GetUsersToRemove())
				{
					InputSourceIdentifier.Default.MakeRequest(platformUser, GameStateRequest.Disconnect);
				}
			}
			Session.CheckForPlatformConnectionRequest();
			if (this.HasQueuedJoinRequest)
			{
				this.HasQueuedJoinRequest = false;
				this.CreateGameWorld(this.RequestJoinMode, this.RequestJoinTarget);
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0002AD04 File Offset: 0x00028F04
		private void OnDestroy()
		{
			InputSource inputSource = this.InputSource;
			if (inputSource != null)
			{
				inputSource.Destroy();
			}
			GameData gameData = this.GameData;
			if (gameData != null)
			{
				gameData.Dispose();
			}
			ModLoader modLoader = this.ModLoader;
			if (modLoader != null)
			{
				modLoader.Dispose();
			}
			Session.CleanUp();
			Preferences.CleanUp();
		}

		// Token: 0x04000880 RID: 2176
		[SerializeField]
		[UsedImplicitly]
		private string DebugCommandLine = "";

		// Token: 0x04000881 RID: 2177
		[SerializeField]
		private MainMenuView MainMenu;

		// Token: 0x04000882 RID: 2178
		[SerializeField]
		private AssetDirectory Directory;

		// Token: 0x04000883 RID: 2179
		[SerializeField]
		private ModuleDirectory ModuleDirectory;

		// Token: 0x04000884 RID: 2180
		[SerializeField]
		private CinemachineTargetGroup TargetGroup;

		// Token: 0x04000885 RID: 2181
		[SerializeField]
		private GameDataConstructor Data;

		// Token: 0x04000886 RID: 2182
		[SerializeField]
		private CinemachineVirtualCamera CinemachineCamera;

		// Token: 0x04000887 RID: 2183
		[SerializeField]
		public Camera UICamera;

		// Token: 0x04000888 RID: 2184
		[SerializeField]
		private Transform UIContainer;

		// Token: 0x04000889 RID: 2185
		[SerializeField]
		public InputSource InputSource;

		// Token: 0x0400088B RID: 2187
		private ModLoader ModLoader;

		// Token: 0x0400088C RID: 2188
		private GameData GameData;

		// Token: 0x0400088D RID: 2189
		private bool HasQueuedJoinRequest;

		// Token: 0x0400088E RID: 2190
		public bool RequestAllowNetworking;

		// Token: 0x0400088F RID: 2191
		private GameSetupMode RequestJoinMode;

		// Token: 0x04000890 RID: 2192
		private INetworkTarget RequestJoinTarget;

		// Token: 0x04000891 RID: 2193
		private List<NetworkTargetDescription> _RemoteUserCache = new List<NetworkTargetDescription>();
	}
}
