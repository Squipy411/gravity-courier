using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        private readonly TimerSystem deliveryTimer = new TimerSystem();
        private readonly HashSet<string> collectedChips = new HashSet<string>();
        private readonly HashSet<string> collectedMemories = new HashSet<string>();
        private LevelDefinition currentLevel;
        private LevelBuildResult buildResult;
        private HUDController hud;
        private PauseMenuUI pauseMenu;
        private LevelCompleteUI completeUI;
        private CourierRushManager rushManager;
        private float elapsed;
        private int deaths;
        private int damageTaken;
        private bool hasCore;
        private bool completed;
        private bool lowTimerWarningPlayed;
        private string latestMemoryText;

        public LevelDefinition CurrentLevel => currentLevel;
        public bool HasCore => hasCore;
        public float DeliveryTimeRemaining => deliveryTimer.TimeRemaining;
        public float Elapsed => elapsed;
        public int Deaths => deaths;
        public int DamageTaken => damageTaken;

        private void Awake()
        {
            Instance = this;
            SaveManager.Load();
            AudioManager.Ensure();
        }

        private void Start()
        {
            GameState.Phase = GamePhase.Playing;
            if (GameState.SelectedMode == GameMode.CourierRush)
            {
                rushManager = gameObject.AddComponent<CourierRushManager>();
                currentLevel = rushManager.CreateRun();
            }
            else
            {
                currentLevel = LevelDatabase.GetCampaignLevel(GameState.SelectedLevelIndex);
            }

            buildResult = new LevelBuilder().Build(currentLevel);
            buildResult.player.GetComponent<PlayerMovement>().SetCheckpoint(currentLevel.playerStart);
            hud = HUDController.Create();
            pauseMenu = PauseMenuUI.Create();
            completeUI = LevelCompleteUI.Create();
            hud.ShowIntro(currentLevel.introMessage);
            hud.SetObjective("Reach the gravity core. Press E to pick it up.");
        }

        private void Update()
        {
            if (completed)
            {
                return;
            }

            if (InputManager.PausePressed)
            {
                TogglePause();
            }

            if (InputManager.MutePressed)
            {
                SaveManager.SaveSettings(SaveManager.Data.masterVolume, !SaveManager.Data.muted, SaveManager.Data.cameraSensitivity, SaveManager.Data.screenShake, SaveManager.Data.assistExtraTime, SaveManager.Data.assistReducedHazards, SaveManager.Data.assistSlowLasers);
            }

            if (GameState.Phase != GamePhase.Playing)
            {
                return;
            }

            elapsed += Time.deltaTime;
            if (hasCore && deliveryTimer.Tick(Time.deltaTime))
            {
                CoreFailed();
            }

            if (hasCore && deliveryTimer.TimeRemaining < 8f && !lowTimerWarningPlayed)
            {
                lowTimerWarningPlayed = true;
                AudioManager.Play(AudioCue.LowTimer, 0.8f);
                CameraShake.Shake(0.24f);
            }

            hud.UpdateHud(currentLevel, elapsed, hasCore, deliveryTimer.TimeRemaining, currentLevel.deliveryTime, collectedChips.Count, currentLevel.dataChips.Count, deaths, damageTaken, RankSystem.Estimate(currentLevel, elapsed, deaths, damageTaken), buildResult.player.GetComponent<PlayerMovement>().BoostCooldown01);
        }

        public void PickupCore(GravityCorePickup pickup)
        {
            if (hasCore || completed)
            {
                return;
            }

            hasCore = true;
            float time = currentLevel.deliveryTime * (GameState.AssistExtraTime ? 1.25f : 1f);
            deliveryTimer.Start(time);
            buildResult.player.SetCarryingCore(true);
            buildResult.deliveryGate.SetActive(true);
            hud.SetObjective("Deliver the core to the active gate before stability reaches zero.");
            AudioManager.Play(AudioCue.CorePickup, 0.9f);
            CameraShake.Shake(0.22f);
        }

        public void DeliverCore(DeliveryGate gate)
        {
            if (!hasCore || completed)
            {
                return;
            }

            completed = true;
            deliveryTimer.Stop();
            hasCore = false;
            buildResult.player.SetCarryingCore(false);
            StartCoroutine(CompleteRoutine());
        }

        public void RestartFromCheckpoint(bool countDeath)
        {
            if (completed)
            {
                return;
            }

            if (countDeath)
            {
                deaths++;
                rushManager?.RegisterDeath();
                AudioManager.Play(AudioCue.FallFail, 0.75f);
            }

            hasCore = false;
            deliveryTimer.Stop();
            lowTimerWarningPlayed = false;
            buildResult.player.SetCarryingCore(false);
            buildResult.deliveryGate.SetActive(false);
            buildResult.player.GetComponent<PlayerMovement>().Respawn();
            hud.SetObjective("Recover the gravity core and restart the delivery route.");
        }

        public void RegisterDamage(int amount)
        {
            damageTaken += amount;
            rushManager?.RegisterDamage(amount);
        }

        public void ActivateCheckpoint(Checkpoint checkpoint)
        {
            rushManager?.MarkRoomCleared(checkpoint.checkpointId, elapsed, collectedChips.Count);
        }

        public void CollectDataChip(string chipId)
        {
            if (collectedChips.Add(chipId))
            {
                rushManager?.RegisterChip();
            }
        }

        public void CollectMemoryLog(string memoryId, string text)
        {
            if (collectedMemories.Add(memoryId))
            {
                latestMemoryText = text;
                SaveManager.UnlockMemory(memoryId);
                AchievementManager.Unlock("Memory Found");
                hud.ShowIntro(text);
            }
        }

        public void TogglePause()
        {
            if (GameState.Phase == GamePhase.Playing)
            {
                GameState.Phase = GamePhase.Paused;
                Time.timeScale = 0f;
                pauseMenu.Show(true);
            }
            else if (GameState.Phase == GamePhase.Paused)
            {
                Resume();
            }
        }

        public void Resume()
        {
            GameState.Phase = GamePhase.Playing;
            Time.timeScale = 1f;
            pauseMenu.Show(false);
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            if (GameState.SelectedMode == GameMode.CourierRush)
            {
                SceneLoader.LoadCourierRush();
            }
            else
            {
                SceneLoader.LoadCampaignLevel(GameState.SelectedLevelIndex);
            }
        }

        public void MainMenu()
        {
            Time.timeScale = 1f;
            SceneLoader.LoadMainMenu();
        }

        private void CoreFailed()
        {
            AudioManager.Play(AudioCue.FallFail, 0.8f);
            CameraShake.Shake(0.42f);
            ParticleSpawner.Burst(buildResult.player.transform.position + Vector3.up, new Color(1f, 0.12f, 0.05f), 32, 0.7f, 4f);
            RestartFromCheckpoint(true);
        }

        private IEnumerator CompleteRoutine()
        {
            GameState.Phase = currentLevel.levelNumber == 18 && GameState.SelectedMode == GameMode.Campaign ? GamePhase.Ending : GamePhase.Complete;
            AudioManager.Play(currentLevel.levelNumber == 18 ? AudioCue.FinalStabilize : AudioCue.DeliveryComplete, 0.9f);
            CameraShake.Shake(currentLevel.levelNumber == 18 ? 0.7f : 0.35f);
            ParticleSpawner.Burst(buildResult.deliveryGate.transform.position, new Color(0.05f, 0.9f, 0.7f), 44, 0.85f, 5f);
            yield return new WaitForSeconds(0.5f);

            LevelSaveEntry previous = GameState.SelectedMode == GameMode.Campaign ? SaveManager.GetLevel(currentLevel.levelNumber) : null;
            float previousTime = previous != null ? previous.bestTime : -1f;
            string rank = RankSystem.Calculate(currentLevel, elapsed, deaths, damageTaken, collectedChips.Count, currentLevel.dataChips.Count, collectedMemories.Count > 0);
            int rushScore = rushManager != null ? rushManager.CalculateFinalScore(elapsed, deaths, damageTaken) : 0;

            var stats = new LevelRunStats
            {
                level = currentLevel,
                completionTime = elapsed,
                bestTime = previousTime,
                deaths = deaths,
                damageTaken = damageTaken,
                chipsCollected = collectedChips.Count,
                totalChips = currentLevel.dataChips.Count,
                memoryFound = collectedMemories.Count > 0,
                rank = rank,
                newBestTime = previousTime < 0f || elapsed < previousTime,
                isCourierRush = GameState.SelectedMode == GameMode.CourierRush,
                rushRoomsCleared = rushManager != null ? rushManager.RoomsCleared : 0,
                rushScore = rushScore,
                endingMessage = EndingMessage()
            };

            if (GameState.SelectedMode == GameMode.Campaign)
            {
                SaveManager.CompleteLevel(currentLevel.levelNumber, elapsed, rank, collectedChips.Count, deaths, damageTaken, collectedMemories.Count > 0);
                AchievementManager.EvaluateLevel(stats);
            }
            else
            {
                SaveManager.SetRushBestScore(rushScore);
                AchievementManager.EvaluateRush(stats.rushRoomsCleared);
            }

            completeUI.Show(stats);
        }

        private string EndingMessage()
        {
            if (GameState.SelectedMode == GameMode.CourierRush)
            {
                return "Courier Rush route archived. Best score updated locally.";
            }

            if (currentLevel.levelNumber == 18)
            {
                return "The core stabilizes. Sky-city fragments drift back into formation. NOVA confirms Bolt-9 was part of the failed rescue repair, not the cause of the collapse. More districts blink awake on the horizon.";
            }

            if (currentLevel.unlockOnComplete == AbilityUnlock.DoubleJump)
            {
                return "Ability repaired: Double Jump. Bolt-9 can now correct midair routes.";
            }

            if (currentLevel.unlockOnComplete == AbilityUnlock.RechargeRings)
            {
                return "Ability repaired: Air boost recharge rings now restore boost during airborne routes.";
            }

            if (currentLevel.unlockOnComplete == AbilityUnlock.StrongBoost)
            {
                return "Ability repaired: Strong Boost. Acceleration and route correction improved.";
            }

            return string.IsNullOrEmpty(latestMemoryText) ? currentLevel.storyMessage : latestMemoryText;
        }
    }
}
