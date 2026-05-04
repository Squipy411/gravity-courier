using UnityEngine;

namespace GravityCourier
{
    public class LevelBuildResult
    {
        public GameObject root;
        public PlayerController player;
        public DeliveryGate deliveryGate;
        public GravityCorePickup corePickup;
    }

    public class LevelBuilder
    {
        public LevelBuildResult Build(LevelDefinition level)
        {
            ClearExistingLevel();
            var result = new LevelBuildResult();
            result.root = new GameObject("Runtime Level Root");

            ConfigureWorld(level);
            BuildPlatforms(level, result.root.transform);
            BuildMovingPlatforms(level, result.root.transform);
            BuildFallingPlatforms(level, result.root.transform);
            BuildPads(level, result.root.transform);
            BuildHazards(level, result.root.transform);
            BuildCollectibles(level, result.root.transform);
            BuildCheckpoints(level, result.root.transform);
            BuildDecorations(level, result.root.transform);
            result.corePickup = BuildCore(level, result.root.transform);
            result.deliveryGate = BuildGate(level, result.root.transform);
            result.player = BuildPlayer(level.playerStart);
            BuildCamera(result.player.transform);
            BuildFallZone();

            return result;
        }

        private static void ClearExistingLevel()
        {
            GameObject existing = GameObject.Find("Runtime Level Root");
            if (existing != null)
            {
                Object.Destroy(existing);
            }
        }

        private static void ConfigureWorld(LevelDefinition level)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.012f + level.difficulty * 0.0009f;
            RenderSettings.fogColor = level.districtName == "The Broken Core"
                ? new Color(0.18f, 0.08f, 0.1f)
                : new Color(0.55f, 0.68f, 0.85f);
            RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.56f);

            var lightObject = new GameObject("Sun Key Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = level.districtName == "The Broken Core" ? 0.85f : 1.1f;
            light.color = level.districtName == "Stormline" ? new Color(0.75f, 0.8f, 1f) : Color.white;
            lightObject.transform.rotation = Quaternion.Euler(48f, -35f, 12f);

            var fillObject = new GameObject("Courier Fill Light");
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.intensity = 0.35f;
            fill.color = new Color(0.2f, 0.55f, 1f);
            fillObject.transform.rotation = Quaternion.Euler(30f, 130f, 0f);
        }

        private static void BuildPlatforms(LevelDefinition level, Transform parent)
        {
            foreach (PlatformDefinition definition in level.platforms)
            {
                CreatePlatform(definition, parent, false);
            }
        }

        private static void BuildMovingPlatforms(LevelDefinition level, Transform parent)
        {
            foreach (MovingPlatformDefinition definition in level.movingPlatforms)
            {
                GameObject go = CreatePlatform(new PlatformDefinition(definition.position, definition.size, PlatformStyle.Route), parent, false);
                var mover = go.AddComponent<MovingPlatform>();
                mover.startPosition = definition.position;
                mover.endPosition = definition.position + definition.endOffset;
                mover.duration = definition.duration;
            }
        }

        private static void BuildFallingPlatforms(LevelDefinition level, Transform parent)
        {
            foreach (PlatformDefinition definition in level.fallingPlatforms)
            {
                GameObject go = CreatePlatform(definition, parent, false);
                go.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Danger");
                go.AddComponent<FallingPlatform>();
                var trigger = new GameObject("Falling Platform Trigger");
                trigger.transform.SetParent(go.transform, false);
                trigger.transform.localPosition = new Vector3(0f, 0.6f, 0f);
                var box = trigger.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(1f, 0.35f, 1f);
                trigger.AddComponent<FallingPlatformTrigger>().platform = go.GetComponent<FallingPlatform>();
            }
        }

        private static GameObject CreatePlatform(PlatformDefinition definition, Transform parent, bool trigger)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = definition.style + " Platform";
            go.transform.SetParent(parent, true);
            go.transform.position = definition.position;
            go.transform.localScale = definition.size;
            var renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = MaterialForStyle(definition.style);
            var collider = go.GetComponent<Collider>();
            collider.isTrigger = trigger;
            go.AddComponent<RuntimePlatform>().style = definition.style;

            var edge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            edge.name = "Neon Edge";
            edge.transform.SetParent(go.transform, false);
            edge.transform.localPosition = new Vector3(0f, 0.52f, 0f);
            edge.transform.localScale = new Vector3(1.02f, 0.08f, 1.02f);
            edge.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get(definition.style == PlatformStyle.Gate ? "GateGlow" : "PlatformEdge");
            Object.Destroy(edge.GetComponent<Collider>());
            return go;
        }

        private static Material MaterialForStyle(PlatformStyle style)
        {
            switch (style)
            {
                case PlatformStyle.Optional: return MaterialLibrary.Get("Optional");
                case PlatformStyle.Danger: return MaterialLibrary.Get("Danger");
                case PlatformStyle.Core: return MaterialLibrary.Get("CoreGlow");
                case PlatformStyle.Gate: return MaterialLibrary.Get("GateGlow");
                case PlatformStyle.Route: return MaterialLibrary.Get("Route");
                default: return MaterialLibrary.Get("Platform");
            }
        }

        private static void BuildPads(LevelDefinition level, Transform parent)
        {
            foreach (BoostPadDefinition definition in level.boostPads)
            {
                GameObject pad = CreateTriggerCylinder("Boost Pad", definition.position, new Vector3(1.7f, 0.18f, 1.7f), MaterialLibrary.Get("BoostGlow"), parent);
                var boost = pad.AddComponent<BoostPad>();
                boost.direction = definition.direction;
                boost.strength = definition.strength;
                AddArrow(pad.transform, definition.direction, MaterialLibrary.Get("BoostGlow"));
            }

            foreach (LaunchPadDefinition definition in level.launchPads)
            {
                GameObject pad = CreateTriggerCylinder("Launch Pad", definition.position, new Vector3(1.8f, 0.2f, 1.8f), MaterialLibrary.Get("LaunchGlow"), parent);
                var launch = pad.AddComponent<LaunchPad>();
                launch.direction = definition.direction;
                launch.strength = definition.strength;
            }

            foreach (WindZoneDefinition definition in level.windZones)
            {
                GameObject zone = new GameObject("Wind Zone");
                zone.transform.SetParent(parent, true);
                zone.transform.position = definition.position;
                var box = zone.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = definition.size;
                var wind = zone.AddComponent<WindZone>();
                wind.direction = definition.direction;
                wind.force = definition.force;
                AddZoneVisual(zone.transform, definition.size, MaterialLibrary.Get("Wind"));
            }

            foreach (GravityPadDefinition definition in level.gravityPads)
            {
                GameObject pad = CreateTriggerCylinder("Gravity Pad", definition.position, new Vector3(1.9f, 0.2f, 1.9f), MaterialLibrary.Get("Gravity"), parent);
                var gravity = pad.AddComponent<GravityPad>();
                gravity.gravityScale = definition.gravityScale;
                gravity.duration = definition.duration;
            }

            if (SaveManager.Data == null || SaveManager.Data.rechargeRingsUnlocked)
            {
                foreach (RechargeRingDefinition definition in level.rechargeRings)
                {
                    GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    ring.name = "Recharge Ring";
                    ring.transform.SetParent(parent, true);
                    ring.transform.position = definition.position;
                    ring.transform.localScale = new Vector3(1.3f, 0.08f, 1.3f);
                    ring.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("BoostGlow");
                    var collider = ring.GetComponent<Collider>();
                    collider.isTrigger = true;
                    ring.AddComponent<RechargeRing>();
                    ring.AddComponent<FloatingAnimation>().spin = 65f;
                }
            }
        }

        private static void BuildHazards(LevelDefinition level, Transform parent)
        {
            if (GameState.AssistReducedHazards)
            {
                return;
            }

            foreach (HazardDefinition definition in level.hazards)
            {
                switch (definition.kind)
                {
                    case HazardKind.Laser:
                    {
                        GameObject laser = CreateHazardCube("Laser Barrier", definition.position, definition.size, MaterialLibrary.Get("LaserGlow"), parent);
                        var component = laser.AddComponent<LaserBarrier>();
                        component.interval = definition.interval;
                        component.phase = definition.phase;
                        break;
                    }
                    case HazardKind.Crusher:
                    {
                        GameObject crusher = CreateHazardCube("Moving Crusher", definition.position, definition.size, MaterialLibrary.Get("Danger"), parent);
                        var component = crusher.AddComponent<MovingCrusher>();
                        component.startPosition = definition.position;
                        component.endPosition = definition.position + definition.endOffset;
                        component.interval = definition.interval;
                        break;
                    }
                    case HazardKind.StormArc:
                    {
                        GameObject storm = CreateHazardCube("Storm Arc", definition.position, definition.size, MaterialLibrary.Get("StormGlow"), parent);
                        var component = storm.AddComponent<StormArc>();
                        component.interval = definition.interval;
                        component.phase = definition.phase;
                        break;
                    }
                    case HazardKind.Spinner:
                    {
                        var root = new GameObject("Spinning Hazard");
                        root.transform.SetParent(parent, true);
                        root.transform.position = definition.position;
                        var spinner = root.AddComponent<SpinningHazard>();
                        spinner.speed = definition.speed;
                        GameObject arm = CreateHazardCube("Spinner Arm", definition.position, definition.size, MaterialLibrary.Get("Danger"), root.transform);
                        arm.transform.localPosition = Vector3.zero;
                        arm.transform.localScale = definition.size;
                        arm.AddComponent<Hazard>();
                        break;
                    }
                }
            }
        }

        private static GameObject CreateHazardCube(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            go.GetComponent<Collider>().isTrigger = true;
            return go;
        }

        private static void BuildCollectibles(LevelDefinition level, Transform parent)
        {
            foreach (CollectibleDefinition definition in level.dataChips)
            {
                GameObject chip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chip.name = "Data Chip";
                chip.transform.SetParent(parent, true);
                chip.transform.position = definition.position;
                chip.transform.localScale = Vector3.one * 0.55f;
                chip.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Chip");
                chip.GetComponent<Collider>().isTrigger = true;
                var dataChip = chip.AddComponent<DataChip>();
                dataChip.chipId = definition.id;
                chip.AddComponent<FloatingAnimation>().spin = 95f;
            }

            foreach (MemoryLogDefinition definition in level.memoryLogs)
            {
                GameObject log = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                log.name = "Memory Log";
                log.transform.SetParent(parent, true);
                log.transform.position = definition.position;
                log.transform.localScale = Vector3.one * 0.75f;
                log.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Memory");
                log.GetComponent<Collider>().isTrigger = true;
                var memory = log.AddComponent<MemoryLog>();
                memory.memoryId = definition.id;
                memory.text = definition.text;
                log.AddComponent<FloatingAnimation>().spin = 55f;
            }
        }

        private static void BuildCheckpoints(LevelDefinition level, Transform parent)
        {
            foreach (CheckpointDefinition definition in level.checkpoints)
            {
                GameObject cp = CreateTriggerCylinder("Checkpoint", definition.position, new Vector3(1.65f, 0.18f, 1.65f), MaterialLibrary.Get("PlatformEdge"), parent);
                var checkpoint = cp.AddComponent<Checkpoint>();
                checkpoint.checkpointId = definition.id;
            }
        }

        private static GravityCorePickup BuildCore(LevelDefinition level, Transform parent)
        {
            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            core.name = "Gravity Core Pickup";
            core.transform.SetParent(parent, true);
            core.transform.position = level.corePickup.position;
            core.transform.localScale = Vector3.one * 1.05f;
            core.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("CoreGlow");
            core.GetComponent<Collider>().isTrigger = true;
            core.AddComponent<FloatingAnimation>().spin = 75f;
            var light = core.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.45f, 0.1f);
            light.range = 5f;
            light.intensity = 2f;
            return core.AddComponent<GravityCorePickup>();
        }

        private static DeliveryGate BuildGate(LevelDefinition level, Transform parent)
        {
            GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gate.name = "Delivery Gate";
            gate.transform.SetParent(parent, true);
            gate.transform.position = level.deliveryGate.position;
            gate.transform.localScale = level.deliveryGate.size;
            gate.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("PlatformEdge");
            gate.GetComponent<Collider>().isTrigger = true;
            var lightObject = new GameObject("Gate Light");
            lightObject.transform.SetParent(gate.transform, false);
            lightObject.transform.localPosition = Vector3.zero;
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.05f, 0.9f, 0.7f);
            light.range = 7f;
            light.intensity = 2.5f;
            return gate.AddComponent<DeliveryGate>();
        }

        private static PlayerController BuildPlayer(Vector3 position)
        {
            GameObject player = new GameObject("Bolt-9 Player");
            player.transform.position = position;
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.42f;
            controller.stepOffset = 0.35f;
            controller.slopeLimit = 48f;
            player.AddComponent<PlayerVisuals>();
            player.AddComponent<PlayerMovement>();
            player.AddComponent<PlayerHealth>();
            return player.AddComponent<PlayerController>();
        }

        private static void BuildCamera(Transform target)
        {
            GameObject cameraObject = new GameObject("Courier Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = target.position + new Vector3(0f, 4f, -8f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.fieldOfView = 62f;
            var follow = cameraObject.AddComponent<PlayerCamera>();
            follow.target = target;
        }

        private static void BuildFallZone()
        {
            GameObject fall = new GameObject("Fall Zone");
            fall.transform.position = new Vector3(0f, -18f, 55f);
            var box = fall.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(220f, 8f, 260f);
            fall.AddComponent<FallZone>();
        }

        private static void BuildDecorations(LevelDefinition level, Transform parent)
        {
            foreach (DecorationDefinition decoration in level.decorations)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "Floating Ruin";
                go.transform.SetParent(parent, true);
                go.transform.position = decoration.position;
                go.transform.localScale = decoration.size;
                go.transform.rotation = Quaternion.Euler(Random.Range(-6f, 6f), Random.Range(0f, 180f), Random.Range(-6f, 6f));
                go.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get(decoration.material);
                Object.Destroy(go.GetComponent<Collider>());
            }

            for (int i = 0; i < 18; i++)
            {
                GameObject cloud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                cloud.name = "Storm Cloud";
                cloud.transform.SetParent(parent, true);
                float z = i * 10f + Random.Range(-5f, 5f);
                cloud.transform.position = new Vector3(Random.Range(-45f, 45f), -9f + Random.Range(-1f, 1f), z);
                cloud.transform.localScale = new Vector3(Random.Range(5f, 10f), 1.2f, Random.Range(3f, 7f));
                cloud.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Cloud");
                Object.Destroy(cloud.GetComponent<Collider>());
            }
        }

        private static GameObject CreateTriggerCylinder(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            go.GetComponent<Collider>().isTrigger = true;
            return go;
        }

        private static void AddArrow(Transform parent, Vector3 direction, Material material)
        {
            GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arrow.name = "Direction Arrow";
            arrow.transform.SetParent(parent, false);
            arrow.transform.localPosition = Vector3.up * 0.8f;
            arrow.transform.localScale = new Vector3(0.35f, 0.08f, 1.1f);
            arrow.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            arrow.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(arrow.GetComponent<Collider>());
        }

        private static void AddZoneVisual(Transform parent, Vector3 size, Material material)
        {
            for (int i = 0; i < 4; i++)
            {
                GameObject vane = GameObject.CreatePrimitive(PrimitiveType.Cube);
                vane.name = "Wind Vane";
                vane.transform.SetParent(parent, false);
                vane.transform.localPosition = new Vector3(-size.x * 0.35f + i * size.x * 0.23f, 0f, 0f);
                vane.transform.localScale = new Vector3(0.08f, size.y * 0.85f, 0.08f);
                vane.GetComponent<Renderer>().sharedMaterial = material;
                Object.Destroy(vane.GetComponent<Collider>());
                vane.AddComponent<FloatingAnimation>().amplitude = 0.4f;
            }
        }

    }
}
