#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;

using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BattlePrototypeBuilder
{
    private const string ScenePath = "Assets/_Game/Scenes/BattlePrototype.unity";
    private static readonly Color Navy = new(0.035f, 0.055f, 0.11f, 1f);
    private static readonly Color Panel = new(0.09f, 0.12f, 0.2f, 0.94f);
    private static readonly Color Gold = new(0.95f, 0.7f, 0.2f, 1f);

    [MenuItem("Tools/Tower of Star/Build Battle Prototype")]
    public static void Build()
    {
        EnsureFolders();
        CardData strike = CreateCard("Strike", "Deal 6 damage.", 1, CardType.Attack, 6);
        CardData defend = CreateCard("Defend", "Gain 5 Block.", 1, CardType.Block, 5);
        CardData heavy = CreateCard("HeavyStrike", "Deal 10 damage.", 2, CardType.Attack, 10, "Heavy Strike");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        strike = AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Game/ScriptableObjects/Cards/Strike.asset");
        defend = AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Game/ScriptableObjects/Cards/Defend.asset");
        heavy = AssetDatabase.LoadAssetAtPath<CardData>("Assets/_Game/ScriptableObjects/Cards/HeavyStrike.asset");
        GameObject prefab = CreateCardPrefab();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraGO.tag = "MainCamera";
        Camera cam = cameraGO.GetComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 5.4f; cam.backgroundColor = Navy; cam.clearFlags = CameraClearFlags.SolidColor; cameraGO.transform.position = new Vector3(0, 0, -10);
        var lightGO = new GameObject("Directional Light", typeof(Light)); lightGO.GetComponent<Light>().type = LightType.Directional; lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

        GameObject systems = new("Systems");
        GameObject battleGO = Child(systems, "BattleManager"); BattleManager battle = battleGO.AddComponent<BattleManager>();
        GameObject turnGO = Child(systems, "TurnManager"); TurnManager turn = turnGO.AddComponent<TurnManager>();
        GameObject deckGO = Child(systems, "DeckManager"); DeckManager deck = deckGO.AddComponent<DeckManager>();
        SetList(deck, "starterDeck", new Object[] { strike,strike,strike,strike,strike, defend,defend,defend,defend, heavy });

        GameObject world = new("World");
        CreateWorldSprite(world.transform, "Background", new Vector3(0,0,2), new Vector3(18,10,1), new Color(0.055f,0.08f,0.15f));
        GameObject playerGO = Child(world, "Player"); playerGO.transform.position = new Vector3(-4,0,0); PlayerCharacter player = playerGO.AddComponent<PlayerCharacter>(); Set(player, "characterName", "The Wanderer"); Set(player, "maxHP", 50);
        CreateWorldSprite(playerGO.transform, "CharacterVisual", Vector3.zero, new Vector3(2.2f,3.2f,1), new Color(0.2f,0.65f,0.95f)); Child(playerGO, "StatusAnchor").transform.localPosition = new Vector3(0,2,0);
        GameObject enemyGO = Child(world, "Enemy"); enemyGO.transform.position = new Vector3(4,0,0); EnemyCharacter enemy = enemyGO.AddComponent<EnemyCharacter>(); Set(enemy, "characterName", "Training Dummy"); Set(enemy, "maxHP", 35); Set(enemy, "attackDamage", 7);
        CreateWorldSprite(enemyGO.transform, "CharacterVisual", Vector3.zero, new Vector3(2.2f,3.2f,1), new Color(0.9f,0.3f,0.3f)); Child(enemyGO, "StatusAnchor").transform.localPosition = new Vector3(0,2,0);

        GameObject canvasGO = new("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(BattleUI)); canvasGO.layer = 5;
        Canvas canvas = canvasGO.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920,1080); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; scaler.matchWidthOrHeight = 0.5f;
        BattleUI ui = canvasGO.GetComponent<BattleUI>();
        TMP_Text turnText = Text(canvasGO.transform,"TopHUD/TurnText","Player Turn",32,TextAlignmentOptions.Center,new Vector2(0.5f,1),new Vector2(0,-38),new Vector2(500,55));
        TMP_Text message = Text(canvasGO.transform,"TopHUD/BattleMessageText","Prepare for battle.",22,TextAlignmentOptions.Center,new Vector2(0.5f,1),new Vector2(0,-86),new Vector2(850,45));
        Image playerHud = Box(canvasGO.transform,"PlayerHUD",Panel,new Vector2(0,1),new Vector2(245,-160),new Vector2(390,155));
        TMP_Text playerName = Text(playerHud.transform,"PlayerNameText","The Wanderer",25,TextAlignmentOptions.Left,new Vector2(.5f,.5f),new Vector2(0,45),new Vector2(340,38));
        TMP_Text playerHP = Text(playerHud.transform,"PlayerHPText","HP",21,TextAlignmentOptions.Left,new Vector2(.5f,.5f),new Vector2(-70,5),new Vector2(200,35));
        TMP_Text playerBlock = Text(playerHud.transform,"PlayerBlockText","Block: 0",21,TextAlignmentOptions.Right,new Vector2(.5f,.5f),new Vector2(95,5),new Vector2(140,35));
        Image playerFill = Bar(playerHud.transform,"PlayerHPBar",new Vector2(0,-42));
        Image enemyHud = Box(canvasGO.transform,"EnemyHUD",Panel,new Vector2(1,1),new Vector2(-245,-160),new Vector2(390,185));
        TMP_Text enemyName = Text(enemyHud.transform,"EnemyNameText","Training Dummy",25,TextAlignmentOptions.Right,new Vector2(.5f,.5f),new Vector2(0,58),new Vector2(340,38));
        TMP_Text enemyHP = Text(enemyHud.transform,"EnemyHPText","HP",21,TextAlignmentOptions.Right,new Vector2(.5f,.5f),new Vector2(0,20),new Vector2(340,35));
        Image enemyFill = Bar(enemyHud.transform,"EnemyHPBar",new Vector2(0,-18));
        TMP_Text intent = Text(enemyHud.transform,"EnemyIntentText","Intent: Attack 7",22,TextAlignmentOptions.Center,new Vector2(.5f,.5f),new Vector2(0,-60),new Vector2(340,38)); intent.color = Gold;
        Image energyHud = Box(canvasGO.transform,"EnergyHUD",new Color(.12f,.3f,.55f,.96f),new Vector2(0,0),new Vector2(125,150),new Vector2(190,100));
        TMP_Text energy = Text(energyHud.transform,"EnergyText","Energy: 3 / 3",25,TextAlignmentOptions.Center,new Vector2(.5f,.5f),Vector2.zero,new Vector2(170,70));
        Image handArea = Box(canvasGO.transform,"HandArea",new Color(0,0,0,.18f),new Vector2(.5f,0),new Vector2(0,155),new Vector2(1120,315));
        GameObject container = ChildUI(handArea.transform,"CardContainer"); RectTransform crt=(RectTransform)container.transform; crt.anchorMin=new Vector2(.5f,.5f); crt.anchorMax=crt.anchorMin; crt.sizeDelta=new Vector2(1100,285); crt.anchoredPosition=Vector2.zero;
        HorizontalLayoutGroup hlg=container.AddComponent<HorizontalLayoutGroup>(); hlg.spacing=18; hlg.childAlignment=TextAnchor.MiddleCenter; hlg.childControlWidth=false; hlg.childControlHeight=false; hlg.childForceExpandWidth=false; hlg.childForceExpandHeight=false;
        Image drawBox = Box(canvasGO.transform,"PileHUD/DrawPileButton",new Color(.18f,.2f,.3f,1),new Vector2(0,0),new Vector2(120,340),new Vector2(150,190)); drawBox.gameObject.AddComponent<Button>();
        TMP_Text drawText = Text(drawBox.transform,"DrawPileCountText","Draw\n5",24,TextAlignmentOptions.Center,new Vector2(.5f,.5f),Vector2.zero,new Vector2(130,150));
        Image discardBox = Box(canvasGO.transform,"PileHUD/DiscardPileButton",new Color(.28f,.18f,.22f,1),new Vector2(1,0),new Vector2(-320,340),new Vector2(150,190)); discardBox.gameObject.AddComponent<Button>();
        TMP_Text discardText = Text(discardBox.transform,"DiscardPileCountText","Discard\n0",24,TextAlignmentOptions.Center,new Vector2(.5f,.5f),Vector2.zero,new Vector2(130,150));
        Button endTurn = ButtonUI(canvasGO.transform,"EndTurnButton","END TURN",new Vector2(1,0),new Vector2(-140,120),new Vector2(230,80),new Color(.75f,.22f,.16f,1));
        Image resultPanel = Box(canvasGO.transform,"ResultPanel",new Color(.02f,.03f,.07f,.97f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(620,350));
        TMP_Text resultText = Text(resultPanel.transform,"ResultText","Victory",52,TextAlignmentOptions.Center,new Vector2(.5f,.5f),new Vector2(0,65),new Vector2(500,90));
        Button restart = ButtonUI(resultPanel.transform,"RestartButton","RESTART",new Vector2(.5f,.5f),new Vector2(0,-75),new Vector2(260,75),new Color(.2f,.55f,.35f,1)); resultPanel.gameObject.SetActive(false);
        UnityEventTools.AddPersistentListener(restart.onClick, battle.RestartBattle);
        new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));

        Set(ui,"turnText",turnText); Set(ui,"battleMessageText",message); Set(ui,"playerNameText",playerName); Set(ui,"playerHPText",playerHP); Set(ui,"playerBlockText",playerBlock); Set(ui,"enemyNameText",enemyName); Set(ui,"enemyHPText",enemyHP); Set(ui,"enemyIntentText",intent); Set(ui,"energyText",energy); Set(ui,"drawPileCountText",drawText); Set(ui,"discardPileCountText",discardText); Set(ui,"resultText",resultText); Set(ui,"playerHPFill",playerFill); Set(ui,"enemyHPFill",enemyFill); Set(ui,"cardContainer",container.transform); Set(ui,"cardPrefab",prefab); Set(ui,"endTurnButton",endTurn); Set(ui,"resultPanel",resultPanel.gameObject);
        Set(battle,"player",player); Set(battle,"enemy",enemy); Set(battle,"turnManager",turn); Set(battle,"deck",deck); Set(battle,"ui",ui);
        EditorSceneManager.SaveScene(scene, ScenePath); AddToBuild(ScenePath); AssetDatabase.SaveAssets(); Selection.activeObject = battleGO;
        Debug.Log("BattlePrototype built successfully: 10-card deck, prefab, UI and references created.");
    }

    private static void EnsureFolders() { string[] paths={"Assets/_Game/Scripts/Cards","Assets/_Game/Scripts/Characters","Assets/_Game/Scripts/Battle","Assets/_Game/Scripts/UI","Assets/_Game/Editor","Assets/_Game/ScriptableObjects/Cards","Assets/_Game/Prefabs/Cards"}; foreach(string p in paths){string cur="Assets"; foreach(string part in p.Substring(7).Split('/')){string next=cur+"/"+part;if(!AssetDatabase.IsValidFolder(next))AssetDatabase.CreateFolder(cur,part);cur=next;}} }
    private static CardData CreateCard(string file,string desc,int cost,CardType type,int value,string display=null){string path=$"Assets/_Game/ScriptableObjects/Cards/{file}.asset"; CardData c=AssetDatabase.LoadAssetAtPath<CardData>(path); if(c==null){c=ScriptableObject.CreateInstance<CardData>();AssetDatabase.CreateAsset(c,path);} Set(c,"cardName",display??file);Set(c,"description",desc);Set(c,"energyCost",cost);Set(c,"cardType",type);Set(c,"value",value);AssetDatabase.SaveAssets();return AssetDatabase.LoadAssetAtPath<CardData>(path);}
    private static GameObject CreateCardPrefab(){string path="Assets/_Game/Prefabs/Cards/CardView.prefab"; GameObject root=new("CardView",typeof(RectTransform),typeof(Image),typeof(Button),typeof(CanvasGroup),typeof(CardView)); RectTransform rt=root.GetComponent<RectTransform>();rt.sizeDelta=new Vector2(190,270);root.GetComponent<Image>().color=new Color(.88f,.82f,.68f,1); TMP_Text n=Text(root.transform,"CardName","Card",22,TextAlignmentOptions.Center,new Vector2(.5f,1),new Vector2(0,-28),new Vector2(160,42));TMP_Text c=Text(root.transform,"EnergyCost","1",26,TextAlignmentOptions.Center,new Vector2(0,1),new Vector2(24,-25),new Vector2(42,42));c.color=Gold;TMP_Text d=Text(root.transform,"Description","Description",19,TextAlignmentOptions.Center,new Vector2(.5f,.5f),new Vector2(0,5),new Vector2(155,115));TMP_Text tv=Text(root.transform,"TypeValue","Attack 6",18,TextAlignmentOptions.Center,new Vector2(.5f,0),new Vector2(0,27),new Vector2(155,38));CardView v=root.GetComponent<CardView>();Set(v,"cardNameText",n);Set(v,"costText",c);Set(v,"descriptionText",d);Set(v,"typeValueText",tv);Set(v,"button",root.GetComponent<Button>());Set(v,"canvasGroup",root.GetComponent<CanvasGroup>());PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);AssetDatabase.SaveAssets();return AssetDatabase.LoadAssetAtPath<GameObject>(path);}
    private static GameObject Child(GameObject p,string n){GameObject g=new(n);g.transform.SetParent(p.transform,false);return g;} private static GameObject ChildUI(Transform p,string n){GameObject g=new(n,typeof(RectTransform));g.layer=5;g.transform.SetParent(p,false);return g;}
    private static void CreateWorldSprite(Transform p,string n,Vector3 pos,Vector3 scale,Color col){GameObject g=new(n,typeof(SpriteRenderer));g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;SpriteRenderer r=g.GetComponent<SpriteRenderer>();r.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");r.color=col;r.sortingOrder=pos.z>0?-10:0;}
    private static Image Box(Transform p,string path,Color color,Vector2 anchor,Vector2 pos,Vector2 size){Transform parent=p;string[] parts=path.Split('/');for(int i=0;i<parts.Length-1;i++){Transform found=parent.Find(parts[i]);parent=found??ChildUI(parent,parts[i]).transform;}GameObject g=new(parts[^1],typeof(RectTransform),typeof(Image));g.layer=5;g.transform.SetParent(parent,false);RectTransform r=(RectTransform)g.transform;r.anchorMin=anchor;r.anchorMax=anchor;r.anchoredPosition=pos;r.sizeDelta=size;Image image=g.GetComponent<Image>();image.color=color;return image;}
    private static TMP_Text Text(Transform p,string path,string value,float size,TextAlignmentOptions align,Vector2 anchor,Vector2 pos,Vector2 dims){Transform parent=p;string[] parts=path.Split('/');for(int i=0;i<parts.Length-1;i++){Transform found=parent.Find(parts[i]);parent=found??ChildUI(parent,parts[i]).transform;}GameObject g=new(parts[^1],typeof(RectTransform),typeof(TextMeshProUGUI));g.layer=5;g.transform.SetParent(parent,false);RectTransform r=(RectTransform)g.transform;r.anchorMin=anchor;r.anchorMax=anchor;r.anchoredPosition=pos;r.sizeDelta=dims;TMP_Text t=g.GetComponent<TMP_Text>();t.text=value;t.fontSize=size;t.alignment=align;t.color=Color.white;t.textWrappingMode=TextWrappingModes.Normal;return t;}
    private static Image Bar(Transform p,string n,Vector2 pos){Image bg=Box(p,n,new Color(.15f,.05f,.07f,1),new Vector2(.5f,.5f),pos,new Vector2(340,24));Image fill=Box(bg.transform,"Fill",new Color(.18f,.8f,.3f,1),new Vector2(0,.5f),Vector2.zero,new Vector2(340,20));RectTransform r=fill.rectTransform;r.pivot=new Vector2(0,.5f);fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;return fill;}
    private static Button ButtonUI(Transform p,string n,string label,Vector2 a,Vector2 pos,Vector2 size,Color col){Image img=Box(p,n,col,a,pos,size);Button b=img.gameObject.AddComponent<Button>();Text(img.transform,"Text",label,24,TextAlignmentOptions.Center,new Vector2(.5f,.5f),Vector2.zero,size-new Vector2(20,10));return b;}
    private static void Set(Object o,string prop,object value){SerializedObject so=new(o);SerializedProperty p=so.FindProperty(prop);if(p==null){Debug.LogError($"Missing property {prop} on {o}");return;}if(value is Object obj)p.objectReferenceValue=obj;else if(value is string s)p.stringValue=s;else if(value is int i)p.intValue=i;else if(value is System.Enum e)p.enumValueIndex=System.Convert.ToInt32(e);so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(o);}
    private static void SetList(Object o,string prop,Object[] values){SerializedObject so=new(o);SerializedProperty p=so.FindProperty(prop);p.arraySize=values.Length;for(int i=0;i<values.Length;i++)p.GetArrayElementAtIndex(i).objectReferenceValue=values[i];so.ApplyModifiedPropertiesWithoutUndo();}
    private static void AddToBuild(string path){List<EditorBuildSettingsScene> scenes=new(EditorBuildSettings.scenes);if(!scenes.Exists(s=>s.path==path))scenes.Add(new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=scenes.ToArray();}
}
#endif
