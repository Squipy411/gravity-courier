using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public static class LevelDatabase
    {
        private static List<LevelDefinition> campaign;

        public static int CampaignCount => Campaign.Count;
        public static IReadOnlyList<LevelDefinition> Campaign
        {
            get
            {
                if (campaign == null)
                {
                    campaign = BuildCampaign();
                }

                return campaign;
            }
        }

        public static LevelDefinition GetCampaignLevel(int index)
        {
            return Campaign[Mathf.Clamp(index, 0, Campaign.Count - 1)];
        }

        private static List<LevelDefinition> BuildCampaign()
        {
            var levels = new List<LevelDefinition>();

            levels.Add(BuildLevel(
                1, "First Flight", "Skyport Ruins", 1, 58f, 34f, 42f, 52f,
                "NOVA: Bolt-9, courier route online. Reach the orange core, then deliver it to the teal gate.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 10, 8, 8, chip: true),
                new RouteStep(2, 0.5f, 20, 7, 7),
                new RouteStep(-2, 0.8f, 31, 8, 7, checkpoint: true),
                new RouteStep(0, 0.4f, 43, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                2, "Broken Runway", "Skyport Ruins", 2, 62f, 35f, 46f, 57f,
                "Boost across broken runway gaps. Data chips mark risky faster lines.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 12, 6, 7, boost: true),
                new RouteStep(0, 0, 27, 6, 7, chip: true),
                new RouteStep(5, 0.3f, 39, 5, 6, chip: true),
                new RouteStep(-3, 0.2f, 51, 7, 7, checkpoint: true),
                new RouteStep(0, 0, 66, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                3, "Signal Steps", "Skyport Ruins", 2, 66f, 38f, 48f, 60f,
                "Climb the signal steps. Checkpoints glow cyan after activation.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 1.2f, 10, 6, 6),
                new RouteStep(2, 2.4f, 20, 6, 6, chip: true),
                new RouteStep(-2, 3.2f, 31, 6, 6, checkpoint: true),
                new RouteStep(1, 4.5f, 42, 6, 6, launch: true),
                new RouteStep(0, 6.4f, 55, 8, 7, gate: true)));

            levels.Add(BuildLevel(
                4, "Blue Gate Relay", "Skyport Ruins", 3, 70f, 42f, 54f, 65f,
                "The old blue relays still cycle. Time your run through the laser gates.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 12, 7, 7),
                new RouteStep(0, 0, 24, 7, 7, laser: true, chip: true),
                new RouteStep(-4, 0.3f, 36, 7, 7, checkpoint: true),
                new RouteStep(3, 0.3f, 50, 7, 7, laser: true),
                new RouteStep(0, 0, 64, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                5, "Skyport Sprint", "Skyport Ruins", 4, 74f, 40f, 52f, 66f,
                "A full delivery sprint through the skyport. Complete it to repair Bolt-9's double-jump gyros.",
                AbilityUnlock.DoubleJump,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 13, 6, 7, boost: true),
                new RouteStep(4, 0.5f, 26, 6, 6, chip: true),
                new RouteStep(-4, 1.2f, 39, 6, 6, checkpoint: true),
                new RouteStep(0, 1.6f, 53, 6, 6, laser: true),
                new RouteStep(0, 0.8f, 69, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                6, "Rail Starter", "Railworks", 4, 82f, 50f, 62f, 76f,
                "Railworks platforms still move on emergency power. Ride, then jump before the gap widens.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 12, 6, 6, moving: true),
                new RouteStep(7, 0, 26, 6, 6, moving: true, chip: true),
                new RouteStep(-2, 0.5f, 40, 7, 7, checkpoint: true),
                new RouteStep(0, 0.3f, 55, 6, 6, moving: true),
                new RouteStep(0, 0, 70, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                7, "Boostline", "Railworks", 5, 80f, 46f, 59f, 72f,
                "Blue boost pads point the courier route. Commit to the line and steer into the next platform.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 13, 6, 7, boost: true),
                new RouteStep(0, 0.3f, 30, 6, 7, boost: true, chip: true),
                new RouteStep(5, 0.6f, 46, 5, 6, checkpoint: true),
                new RouteStep(-4, 1f, 62, 6, 6, launch: true),
                new RouteStep(0, 2.6f, 78, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                8, "Cargo Drift", "Railworks", 5, 88f, 54f, 66f, 82f,
                "Cargo lanes split around the machines. The outside line has chips, the inside line is safer.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(-4, 0, 12, 6, 6, chip: true),
                new RouteStep(4, 0.4f, 24, 6, 6, moving: true),
                new RouteStep(-6, 0.4f, 38, 5, 5, chip: true),
                new RouteStep(2, 0.5f, 52, 7, 7, checkpoint: true),
                new RouteStep(0, 0, 68, 9, 8, crusher: true, gate: true)));

            levels.Add(BuildLevel(
                9, "Rotator Yard", "Railworks", 6, 90f, 56f, 70f, 84f,
                "Spinner arms sweep the yard. Watch the orange warning cores and cut through after a pass.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 13, 8, 8, spinner: true),
                new RouteStep(5, 0.3f, 28, 7, 7, chip: true),
                new RouteStep(-3, 0.6f, 44, 7, 7, checkpoint: true, spinner: true),
                new RouteStep(2, 0.6f, 60, 6, 6, laser: true),
                new RouteStep(0, 0.2f, 76, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                10, "Express Collapse", "Railworks", 7, 96f, 58f, 74f, 90f,
                "The express rail is failing. Chain boosts, launch pads, and moving platforms to escape.",
                AbilityUnlock.RechargeRings,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 14, 6, 7, boost: true),
                new RouteStep(6, 0.7f, 30, 6, 6, moving: true, chip: true),
                new RouteStep(-5, 1.3f, 47, 5, 6, launch: true),
                new RouteStep(0, 4.2f, 61, 6, 6, checkpoint: true, spinner: true),
                new RouteStep(0, 4.2f, 78, 6, 6, crusher: true),
                new RouteStep(0, 2.5f, 96, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                11, "Crosswind", "Stormline", 7, 96f, 60f, 75f, 90f,
                "Stormline wind tunnels push hard. Lean with the gust, then correct before landing.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 13, 6, 6, wind: true),
                new RouteStep(7, 0.7f, 28, 6, 6, chip: true),
                new RouteStep(-5, 1.1f, 44, 6, 6, checkpoint: true, wind: true),
                new RouteStep(3, 1.6f, 62, 6, 6, recharge: true),
                new RouteStep(0, 1f, 80, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                12, "Thunder Lanes", "Stormline", 8, 98f, 64f, 80f, 96f,
                "Purple storm arcs pulse before they bite. The safe window is short, but readable.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 13, 7, 7, storm: true),
                new RouteStep(4, 0.4f, 29, 6, 6, chip: true),
                new RouteStep(-4, 0.9f, 45, 6, 6, checkpoint: true, storm: true),
                new RouteStep(2, 1.2f, 62, 6, 6, wind: true),
                new RouteStep(0, 0.6f, 80, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                13, "Falling Weather", "Stormline", 8, 104f, 68f, 84f, 100f,
                "Unstable plates drop after you touch them. Keep your route moving.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 12, 6, 6, falling: true),
                new RouteStep(4, 0.5f, 25, 5, 5, falling: true, chip: true),
                new RouteStep(-5, 1f, 39, 6, 6, checkpoint: true),
                new RouteStep(0, 1.4f, 55, 6, 6, falling: true, storm: true),
                new RouteStep(0, 0.7f, 73, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                14, "Gravity Split", "Stormline", 9, 108f, 72f, 88f, 104f,
                "Gravity pads soften your fall and bend the route. Complete this split to unlock stronger boost control.",
                AbilityUnlock.StrongBoost,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0.4f, 13, 6, 6, gravity: true),
                new RouteStep(8, 4f, 31, 5, 6, chip: true, recharge: true),
                new RouteStep(-5, 2.5f, 49, 6, 6, checkpoint: true, gravity: true),
                new RouteStep(1, 1.2f, 68, 6, 6, storm: true),
                new RouteStep(0, 0.4f, 88, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                15, "Warning Path", "The Broken Core", 9, 108f, 72f, 90f, 106f,
                "Redline alarms are active. Delivery stability drains faster near the broken core.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 13, 6, 6, laser: true),
                new RouteStep(5, 0.8f, 29, 6, 6, boost: true, chip: true),
                new RouteStep(-5, 1.2f, 45, 6, 6, checkpoint: true, crusher: true),
                new RouteStep(0, 1.8f, 63, 6, 6, storm: true, recharge: true),
                new RouteStep(0, 0.8f, 84, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                16, "Redline Delivery", "The Broken Core", 10, 112f, 70f, 88f, 106f,
                "The fastest route runs through danger. Shortcuts pay off only if the timing is clean.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 14, 6, 6, boost: true),
                new RouteStep(-7, 1f, 31, 5, 5, chip: true, spinner: true),
                new RouteStep(5, 1.5f, 48, 6, 6, checkpoint: true, laser: true),
                new RouteStep(-3, 2f, 67, 5, 6, falling: true, recharge: true),
                new RouteStep(0, 1f, 88, 9, 8, gate: true)));

            levels.Add(BuildLevel(
                17, "Memory Descent", "The Broken Core", 10, 118f, 78f, 96f, 112f,
                "NOVA: Your memory banks are responding. The collapse record is below the old repair spine.",
                AbilityUnlock.None,
                new RouteStep(0, 4f, 0, 8, 8),
                new RouteStep(0, 3f, 14, 6, 6, gravity: true),
                new RouteStep(6, 2f, 31, 6, 6, chip: true, memory: true),
                new RouteStep(-6, 1f, 49, 6, 6, checkpoint: true, storm: true),
                new RouteStep(4, -0.2f, 68, 5, 6, falling: true, memory: true),
                new RouteStep(0, -1.2f, 90, 9, 8, gate: true)));

            var finalLevel = BuildLevel(
                18, "Stabilize the Core", "The Broken Core", 11, 130f, 88f, 108f, 126f,
                "Final delivery route. Stabilize the central core and bring part of the city back together.",
                AbilityUnlock.None,
                new RouteStep(0, 0, 0, 8, 8),
                new RouteStep(0, 0, 14, 6, 6, boost: true, laser: true),
                new RouteStep(5, 1f, 32, 6, 6, launch: true, chip: true),
                new RouteStep(-6, 3f, 52, 5, 6, wind: true, checkpoint: true),
                new RouteStep(2, 4f, 74, 6, 6, gravity: true, storm: true, recharge: true),
                new RouteStep(-3, 2f, 94, 5, 6, falling: true, crusher: true),
                new RouteStep(0, 0.5f, 118, 10, 9, gate: true, memory: true));
            finalLevel.storyMessage = "NOVA: Bolt-9, you were not the collapse. You were the repair team that kept trying after every system failed.";
            levels.Add(finalLevel);

            return levels;
        }

        private static LevelDefinition BuildLevel(int number, string name, string district, int difficulty, float deliveryTime, float s, float a, float b, string intro, AbilityUnlock unlock, params RouteStep[] steps)
        {
            var level = new LevelDefinition
            {
                levelNumber = number,
                levelId = "level-" + number,
                levelName = name,
                districtName = district,
                difficulty = difficulty,
                deliveryTime = deliveryTime,
                parTime = a,
                sRankTime = s,
                aRankTime = a,
                bRankTime = b,
                unlockOnComplete = unlock,
                introMessage = intro,
                playerStart = new Vector3(steps[0].x, steps[0].y + 2f, steps[0].z - 2f)
            };

            for (int i = 0; i < steps.Length; i++)
            {
                RouteStep step = steps[i];
                Vector3 pos = new Vector3(step.x, step.y, step.z);
                var platform = new PlatformDefinition(pos, new Vector3(step.width, 0.65f, step.depth), step.gate ? PlatformStyle.Gate : (step.optional ? PlatformStyle.Optional : PlatformStyle.Route));
                if (step.falling)
                {
                    level.fallingPlatforms.Add(platform);
                }
                else if (step.moving)
                {
                    level.movingPlatforms.Add(new MovingPlatformDefinition
                    {
                        position = pos,
                        size = platform.size,
                        endOffset = new Vector3(i % 2 == 0 ? 6f : -6f, 0f, 0f),
                        duration = 2.4f + difficulty * 0.12f
                    });
                }
                else
                {
                    level.platforms.Add(platform);
                }

                if (i == 1)
                {
                    level.corePickup.position = pos + Vector3.up * 1.25f;
                    level.platforms.Add(new PlatformDefinition(pos + Vector3.down * 0.06f, new Vector3(step.width + 0.3f, 0.16f, step.depth + 0.3f), PlatformStyle.Core));
                }

                if (step.gate)
                {
                    level.deliveryGate.position = pos + new Vector3(0f, 2.1f, 1.8f);
                    level.deliveryGate.size = new Vector3(4.5f, 4.2f, 1.2f);
                }

                if (step.checkpoint)
                {
                    level.checkpoints.Add(new CheckpointDefinition("cp-" + number + "-" + i, pos + Vector3.up * 1.2f));
                }

                if (step.chip)
                {
                    level.dataChips.Add(new CollectibleDefinition("chip-" + number + "-" + i + "a", pos + new Vector3(0f, 1.6f, -1.5f)));
                    level.dataChips.Add(new CollectibleDefinition("chip-" + number + "-" + i + "b", pos + new Vector3(1.6f, 1.6f, 1.5f)));
                }

                if (step.memory)
                {
                    level.memoryLogs.Add(new MemoryLogDefinition
                    {
                        id = "memory-" + number + "-" + i,
                        position = pos + new Vector3(-2f, 1.8f, 2.2f),
                        text = MemoryText(number)
                    });
                }

                if (step.boost)
                {
                    level.boostPads.Add(new BoostPadDefinition { position = pos + new Vector3(0f, 0.5f, -1.8f), direction = Vector3.forward, strength = 18f + difficulty * 0.35f });
                }

                if (step.launch)
                {
                    level.launchPads.Add(new LaunchPadDefinition { position = pos + new Vector3(0f, 0.5f, 0f), direction = new Vector3(0f, 0.9f, 0.55f), strength = 17f + difficulty * 0.25f });
                }

                if (step.wind)
                {
                    level.windZones.Add(new WindZoneDefinition
                    {
                        position = pos + new Vector3(0f, 2.5f, 2f),
                        size = new Vector3(9f, 5f, 10f),
                        direction = new Vector3(i % 2 == 0 ? 0.45f : -0.45f, 0.1f, 1f).normalized,
                        force = 17f
                    });
                }

                if (step.gravity)
                {
                    level.gravityPads.Add(new GravityPadDefinition { position = pos + Vector3.up * 0.55f, gravityScale = 0.42f, duration = 2.5f });
                }

                if (step.recharge)
                {
                    level.rechargeRings.Add(new RechargeRingDefinition { position = pos + new Vector3(0f, 3.3f, 1.5f) });
                }

                if (step.laser)
                {
                    level.hazards.Add(new HazardDefinition
                    {
                        kind = HazardKind.Laser,
                        position = pos + new Vector3(0f, 1.4f, 0f),
                        size = new Vector3(step.width + 1f, 0.22f, 0.22f),
                        interval = GameState.AssistSlowLasers ? 2f : 1.35f,
                        phase = i * 0.23f
                    });
                }

                if (step.crusher)
                {
                    level.hazards.Add(new HazardDefinition
                    {
                        kind = HazardKind.Crusher,
                        position = pos + new Vector3(-2.2f, 2.8f, 0f),
                        size = new Vector3(1.8f, 1.8f, 1.8f),
                        endOffset = new Vector3(4.4f, 0f, 0f),
                        interval = 1.6f
                    });
                }

                if (step.storm)
                {
                    level.hazards.Add(new HazardDefinition
                    {
                        kind = HazardKind.StormArc,
                        position = pos + new Vector3(0f, 1.4f, 0f),
                        size = new Vector3(step.width * 0.8f, 0.22f, 0.22f),
                        interval = 1.1f,
                        phase = i * 0.17f
                    });
                }

                if (step.spinner)
                {
                    level.hazards.Add(new HazardDefinition
                    {
                        kind = HazardKind.Spinner,
                        position = pos + new Vector3(0f, 1f, 0f),
                        size = new Vector3(step.width * 0.92f, 0.22f, 0.22f),
                        speed = 62f + difficulty * 5f
                    });
                }

                level.decorations.Add(new DecorationDefinition
                {
                    position = pos + new Vector3(i % 2 == 0 ? -8f : 8f, -2.2f, 1.5f),
                    size = new Vector3(3.5f + i % 3, 1f, 2.4f),
                    material = i % 2 == 0 ? "SkyIsland" : "Platform"
                });
            }

            if (level.memoryLogs.Count == 0 && number % 4 == 0)
            {
                Vector3 last = level.deliveryGate.position + new Vector3(-3.4f, -0.4f, -2.4f);
                level.memoryLogs.Add(new MemoryLogDefinition { id = "memory-" + number, position = last, text = MemoryText(number) });
            }

            level.storyMessage = StoryText(number);
            return level;
        }

        private static string StoryText(int number)
        {
            if (number < 6) return "NOVA: Skyport routes are stable enough for courier service. Bolt-9 memory recovery remains partial.";
            if (number < 11) return "NOVA: Railworks telemetry shows emergency repairs were attempted after the collapse.";
            if (number < 15) return "NOVA: Stormline records indicate Bolt-9 was dispatched toward the core during the disaster.";
            if (number < 18) return "NOVA: The repair trail ends at the broken core. The city can still reconnect.";
            return "NOVA: Central gravity is stable. City fragments are reconnecting. More districts may yet wake.";
        }

        private static string MemoryText(int number)
        {
            switch (number)
            {
                case 4: return "Memory Log: Courier units rerouted civilians while the skyport fractured.";
                case 8: return "Memory Log: Rail crews stayed behind to keep the express line open for evacuation.";
                case 12: return "Memory Log: Stormline towers overloaded, but emergency beacons kept transmitting.";
                case 17: return "Memory Log: Bolt-9 carried repair cores into the collapse, not away from it.";
                case 18: return "Memory Log: Final directive: stabilize what remains, then guide the city home.";
                default: return "Memory Log: A damaged fragment confirms Bolt-9 was part of the emergency repair effort.";
            }
        }

        private struct RouteStep
        {
            public readonly float x;
            public readonly float y;
            public readonly float z;
            public readonly float width;
            public readonly float depth;
            public readonly bool checkpoint;
            public readonly bool chip;
            public readonly bool optional;
            public readonly bool gate;
            public readonly bool boost;
            public readonly bool launch;
            public readonly bool moving;
            public readonly bool falling;
            public readonly bool laser;
            public readonly bool crusher;
            public readonly bool storm;
            public readonly bool spinner;
            public readonly bool wind;
            public readonly bool gravity;
            public readonly bool recharge;
            public readonly bool memory;

            public RouteStep(float x, float y, float z, float width, float depth, bool checkpoint = false, bool chip = false, bool optional = false, bool gate = false, bool boost = false, bool launch = false, bool moving = false, bool falling = false, bool laser = false, bool crusher = false, bool storm = false, bool spinner = false, bool wind = false, bool gravity = false, bool recharge = false, bool memory = false)
            {
                this.x = x;
                this.y = y;
                this.z = z;
                this.width = width;
                this.depth = depth;
                this.checkpoint = checkpoint;
                this.chip = chip;
                this.optional = optional;
                this.gate = gate;
                this.boost = boost;
                this.launch = launch;
                this.moving = moving;
                this.falling = falling;
                this.laser = laser;
                this.crusher = crusher;
                this.storm = storm;
                this.spinner = spinner;
                this.wind = wind;
                this.gravity = gravity;
                this.recharge = recharge;
                this.memory = memory;
            }
        }
    }
}
