using System.IO;
using StatuaNagrod;
using StatuaNagrod.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gra.Editor
{
    // Menu Tools > Gra > Utwórz scenę walki: buduje od zera prostą scenę do testu łapania potwora.
    public static class GameSceneBuilder
    {
        private const string ScenePath = "Assets/_Game/Scenes/Walka.unity";
        private const string SampleMaterialPath = "Assets/_Game/Data/StatuaNagrod/Materials/Material_LuskaSmoka.asset";
        private const string SampleStatuePath = "Assets/_Game/Data/StatuaNagrod/Statues/Statua_Materialow.asset";
        private const string MonsterPath = "Assets/_Game/Data/Monsters/Potwor_Testowy.asset";

        [MenuItem("Tools/Gra/Utwórz scenę walki")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EnsureFolder("Assets/_Game/Scenes");
            EnsureFolder("Assets/_Game/Data/Monsters");

            MonsterDefinition definition = AssetDatabase.LoadAssetAtPath<MonsterDefinition>(MonsterPath);
            if (definition == null)
            {
                definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                AssetDatabase.CreateAsset(definition, MonsterPath);
                AssetDatabase.SaveAssets();
            }

            LinkSampleMaterial(definition);

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightObject = new GameObject("Światło");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Teren";
            ground.transform.localScale = new Vector3(6f, 1f, 6f);
            SetTint(ground, new Color(0.35f, 0.6f, 0.3f));

            var player = new GameObject("Gracz");
            player.transform.position = new Vector3(0f, 0.1f, 0f);
            player.tag = "Player";
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.35f;
            character.center = new Vector3(0f, 0.9f, 0f);
            PlayerController playerController = player.AddComponent<PlayerController>();

            var cameraObject = new GameObject("Kamera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCamera rig = cameraObject.AddComponent<ThirdPersonCamera>();
            cameraObject.transform.position = new Vector3(0f, 3f, -6f);
            SetReference(rig, "target", player.transform);
            SetReference(playerController, "cameraRig", rig);

            GameObject monster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            monster.name = "Potwór";
            monster.transform.position = new Vector3(0f, 1.1f, 8f);
            Monster monsterComponent = monster.AddComponent<Monster>();
            SetReference(monsterComponent, "definition", definition);

            // Dodatkowe potwory, skały i drzewa do rozbijania.
            AddMonster(definition, new Vector3(-8f, 1.1f, 12f));
            AddMonster(definition, new Vector3(9f, 1.1f, 14f));
            AddRock(new Vector3(-5f, 0f, 4f));
            AddRock(new Vector3(6f, 0f, 5f));
            AddRock(new Vector3(-10f, 0f, -4f));
            AddTree(new Vector3(4f, 0f, -6f));
            AddTree(new Vector3(-6f, 0f, -8f));

            var systems = new GameObject("Systemy");
            systems.AddComponent<InventoryHolder>();
            systems.AddComponent<BackpackWindow>();
            systems.AddComponent<StatueBridge>();
            OgnikHolder.Create(new Vector3(3f, 1.2f, -3f));
            AddStatue();
            PartyHolder partyHolder = systems.AddComponent<PartyHolder>();
            var holderSerialized = new SerializedObject(partyHolder);
            SerializedProperty catalog = holderSerialized.FindProperty("catalog");
            catalog.arraySize = 1;
            catalog.GetArrayElementAtIndex(0).objectReferenceValue = definition;
            holderSerialized.ApplyModifiedPropertiesWithoutUndo();
            systems.AddComponent<GameHud>();

            Selection.activeGameObject = player;
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            Debug.Log("Gra: scena walki zapisana w " + ScenePath + ". Naciśnij Play.");
        }

        // Podpina materiał z przykładowych danych statuy do potwora testowego (tylko gdy pole jest puste).
        private static void LinkSampleMaterial(MonsterDefinition definition)
        {
            if (definition == null)
                return;

            var serialized = new SerializedObject(definition);
            SerializedProperty field = serialized.FindProperty("statueMaterial");
            if (field == null || field.objectReferenceValue != null)
                return;

            var material = AssetDatabase.LoadAssetAtPath<MaterialDefinition>(SampleMaterialPath);
            if (material == null)
            {
                Debug.LogWarning("Gra: nie ma przykładowych danych statuy (" + SampleMaterialPath
                                 + "). Uruchom Tools > Statua Nagród > Utwórz przykładowe dane, a potem zbuduj scenę jeszcze raz.");
                return;
            }

            field.objectReferenceValue = material;
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        // Statua Nagród obok punktu startu (po drugiej stronie niż Ognik) wraz z systemami statuy.
        private static void AddStatue()
        {
            var statue = AssetDatabase.LoadAssetAtPath<StatueDefinition>(SampleStatuePath);
            if (statue == null)
            {
                Debug.LogWarning("Gra: nie ma statuy " + SampleStatuePath
                                 + ". Uruchom Tools > Statua Nagród > Utwórz przykładowe dane, a potem zbuduj scenę jeszcze raz.");
                return;
            }

            var statueSystems = new GameObject("Systemy statuy");
            statueSystems.AddComponent<PlayerStateHolder>();
            statueSystems.AddComponent<RewardLookup>();

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Statua nagród";
            body.transform.position = new Vector3(-3f, 1f, -3f);
            body.transform.localScale = new Vector3(1.1f, 1.4f, 1.1f);
            Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
            SetTint(body, new Color(1f, 0.82f, 0.3f));

            StatueInteractable interactable = body.AddComponent<StatueInteractable>();
            SetReference(interactable, "statue", statue);
        }

        private static void AddMonster(MonsterDefinition definition, Vector3 position)
        {
            GameObject monster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            monster.name = "Potwór";
            monster.transform.position = position;
            SetReference(monster.AddComponent<Monster>(), "definition", definition);
        }

        private static void AddRock(Vector3 position)
        {
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Skała";
            rock.transform.position = position + new Vector3(0f, 0.5f, 0f);
            rock.transform.localScale = new Vector3(1.5f, 1.1f, 1.3f);
            SetTint(rock, new Color(0.55f, 0.55f, 0.58f));
            AddBreakable(rock, "kamien", "Kamień", 1, 3);
        }

        private static void AddTree(Vector3 position)
        {
            var tree = new GameObject("Drzewo");
            tree.transform.position = position;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Pień";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1f, 0f);
            trunk.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
            SetTint(trunk, new Color(0.45f, 0.3f, 0.15f));

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Korona";
            crown.transform.SetParent(tree.transform, false);
            crown.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            crown.transform.localScale = new Vector3(2f, 2f, 2f);
            Object.DestroyImmediate(crown.GetComponent<SphereCollider>());
            SetTint(crown, new Color(0.2f, 0.55f, 0.2f));

            AddBreakable(tree, "drewno", "Drewno", 1, 3);
        }

        private static void AddBreakable(GameObject target, string itemId, string itemName, int min, int max)
        {
            Breakable breakable = target.AddComponent<Breakable>();
            var serialized = new SerializedObject(breakable);
            SerializedProperty drops = serialized.FindProperty("drops");
            drops.arraySize = 1;
            SerializedProperty entry = drops.GetArrayElementAtIndex(0);
            entry.FindPropertyRelative("itemId").stringValue = itemId;
            entry.FindPropertyRelative("itemName").stringValue = itemName;
            entry.FindPropertyRelative("minAmount").intValue = min;
            entry.FindPropertyRelative("maxAmount").intValue = max;
            entry.FindPropertyRelative("chancePercent").floatValue = 100f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTint(GameObject target, Color color)
        {
            ColorTint tint = target.AddComponent<ColorTint>();
            var serialized = new SerializedObject(tint);
            serialized.FindProperty("color").colorValue = color;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetReference(Object owner, string field, Object value)
        {
            var serialized = new SerializedObject(owner);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogWarning("Gra: brak pola " + field + " w " + owner.GetType().Name);
                return;
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
