using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// One-time scene authoring utility. All generated references are serialized in Level1.
public static class RotwaterSetup
{
    static GameObject Find(string name) => Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(g => g.scene == SceneManager.GetActiveScene() && g.name == name);
    static T Component<T>(GameObject g) where T:Component => g.GetComponent<T>() ?? Undo.AddComponent<T>(g);
    static GameObject Obj(string name, Transform parent, Vector3 position, bool cube = false)
    {
        var g = Find(name); if(g) return g;
        g = cube ? GameObject.CreatePrimitive(PrimitiveType.Cube) : new GameObject(name);
        g.name=name; Undo.RegisterCreatedObjectUndo(g,"Rotwater setup"); g.transform.SetParent(parent,true); g.transform.position=position; return g;
    }
    static void Set(UnityEngine.Object o,string field,object value)
    {
        var s=new SerializedObject(o); var p=s.FindProperty(field); if(p==null) throw new Exception(o.name+": missing "+field);
        if(value is string str)p.stringValue=str; else if(value is int i)p.intValue=i; else if(value is float f)p.floatValue=f; else if(value is bool b)p.boolValue=b; else if(value is Vector3 v)p.vector3Value=v; else p.objectReferenceValue=value as UnityEngine.Object;
        s.ApplyModifiedProperties(); EditorUtility.SetDirty(o);
    }
    static ItemData Item(string id,string name,ItemType type,bool stack=false)
    {
        var a=AssetDatabase.FindAssets("t:ItemData").Select(x=>AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(x))).FirstOrDefault(x=>x && (x.itemID==id || x.itemName==name));
        if(a)return a; a=ScriptableObject.CreateInstance<ItemData>(); a.itemID=id;a.itemName=name;a.itemType=type;a.isStackable=stack; AssetDatabase.CreateAsset(a,"Assets/Items/"+name+".asset");return a;
    }
    static UnityEvent Event(UnityEngine.Object o,string field)
    { return (UnityEvent)o.GetType().GetField(field,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public).GetValue(o); }
    static void Wire(UnityEngine.Object o,string field,UnityAction action)
    { var e=Event(o,field); if(e==null){e=new UnityEvent();o.GetType().GetField(field,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(o,e);} UnityEventTools.AddPersistentListener(e,action);EditorUtility.SetDirty(o); }
    static void Active(UnityEvent e,GameObject g,bool active){UnityEventTools.AddBoolPersistentListener(e,g.SetActive,active);}
    static StoryInteractable Interact(GameObject g,string id,ItemData item=null,int amount=1)
    {if(!g.GetComponentInChildren<Collider>())Component<BoxCollider>(g);var c=Component<StoryInteractable>(g);Set(c,"objectiveID",id);Set(c,"requiredItem",item);Set(c,"requiredAmount",amount);Set(c,"once",true);return c;}
    static void Trigger(Transform parent,string name,string id,Vector3 pos,Vector3 size)
    {var g=Obj(name,parent,pos);g.layer=2;var b=Component<BoxCollider>(g);b.isTrigger=true;b.size=size;Set(Component<QuestObjectiveTrigger>(g),"objectiveID",id);}
    static GameObject Pickup(string name,ItemData item,Transform parent,Vector3 pos)
    {var g=Obj(name,parent,pos,true);g.transform.localScale=Vector3.one*.25f;Set(Component<WorldItem>(g),"itemData",item);return g;}
    static CacheInteractable Cache(GameObject g,string id,CrowbarMinigame mini)
    {if(!g.GetComponentInChildren<Collider>())Component<BoxCollider>(g);var c=Component<CacheInteractable>(g);Set(c,"objectiveID",id);Set(c,"crowbarMinigame",mini);return c;}
    static void SetField(object o,string name,object value){o.GetType().GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(o,value);EditorUtility.SetDirty((UnityEngine.Object)o);}
    static GameObject Panel(string name,string message,Transform parent)
    {var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var r=(RectTransform)g.transform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;g.GetComponent<Image>().color=Color.black;var t=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));t.transform.SetParent(g.transform,false);var tr=(RectTransform)t.transform;tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=tr.offsetMax=Vector2.zero;var tmp=t.GetComponent<TextMeshProUGUI>();tmp.text=message;tmp.fontSize=38;tmp.alignment=TextAlignmentOptions.Center;tmp.color=Color.white;g.SetActive(false);return g;}
    [MenuItem("Tools/Rotwater/Configure Level1")]
    public static void Run()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().path!="Assets/Scenes/Level1.unity"){EditorUtility.DisplayDialog("Rotwater","Open Level1 outside Play Mode first.","OK");return;}
        if(Find("RotwaterSetupComplete")){EditorUtility.DisplayDialog("Rotwater","Already configured. Restore your backup before running again.","OK");return;}
        string[] required={"Player","ResearchStation","SupplyCache","BoardedGate","Cave","FishingLocation","Research_DeadFish","Research_HealthyFish","StoryEvents","RadioDialogue","Atmosphere","EndingController","QuestSystem","CrowbarSystem","CommunicationManager"};
        if(required.Any(n=>!Find(n))){EditorUtility.DisplayDialog("Missing objects",string.Join(", ",required.Where(n=>!Find(n))),"OK");return;}
        if(!EditorUtility.DisplayDialog("Configure Rotwater","Commit or back up your project first. This modifies Level1 and quest assets.","Configure","Cancel"))return;
        var player=Find("Player");var station=Find("ResearchStation").transform.position;var table=Find("Research_DeadFish").transform.position;var cave=Find("Cave").transform.position;var gate=Find("BoardedGate");var cache=Find("SupplyCache");var fishing=Find("FishingLocation").transform.position;
        var triggers=Obj("StoryTriggers",null,Vector3.zero).transform;var interactions=Obj("StoryInteractables",null,Vector3.zero).transform;
        var rod=Item("fishing_rod","Fishing Rod",ItemType.Equipment);var radio=Item("radio","Radio",ItemType.Equipment);var crowbar=Item("crowbar","Crowbar",ItemType.Equipment);var knife=Item("hunting_knife","Hunting Knife",ItemType.Equipment);var live=Item("80085","Brown Trout",ItemType.Specimen,true);var dead=Item("dead_trout","Dead Trout",ItemType.Specimen);var fuse=Item("spare_fuse","Spare Fuse",ItemType.Key);var flash=Item("1","Flashlight",ItemType.Equipment);var note=Item("maintenance_note","Maintenance Note",ItemType.Quest);var briefing=Item("briefing","Investigation Briefing",ItemType.Quest);
        var quests=AssetDatabase.FindAssets("t:QuestData",new[]{"Assets/Quests"}).Select(x=>AssetDatabase.LoadAssetAtPath<QuestData>(AssetDatabase.GUIDToAssetPath(x))).Where(x=>x.questID.StartsWith("day1_q")).OrderBy(x=>x.questID).ToList();
        var items=new System.Collections.Generic.Dictionary<string,ItemData>{{"collect_rod",rod},{"collect_radio",radio},{"collect_crowbar",crowbar},{"catch_trout",live},{"collect_dead_trout",dead},{"collect_flashlight",flash},{"collect_knife",knife},{"collect_fuse",fuse}};
        foreach(var q in quests){foreach(var o in q.objectives){o.requiredAmont=o.objectiveID=="catch_trout"?2:1;if(items.TryGetValue(o.objectiveID,out var item))o.requiredItem=item;}EditorUtility.SetDirty(q);}
        var qm=Component<QuestManager>(Find("QuestSystem"));SetField(qm,"questSequence",quests);Set(qm,"activeQuest",quests[0]);
        var wr=Find("World_Radio");if(wr && wr.GetComponent<RadioTuner>())Undo.DestroyObjectImmediate(wr.GetComponent<RadioTuner>());
        foreach(var pair in new[]{("World_Radio",radio),("World_FishingRod",rod),("World_Crowbar",crowbar)})if(Find(pair.Item1))Set(Component<WorldItem>(Find(pair.Item1)),"itemData",pair.Item2);
        foreach(var n in new[]{"Held_Radio","Held_FishingRod","Held_Crowbar","Held_HuntingKnife"})if(Find(n))Find(n).SetActive(false);
        if(Find("Held_Radio"))Set(Component<RadioTuner>(Find("Held_Radio")),"heldLocalPosition",Vector3.zero);
        if(!Resources.FindObjectsOfTypeAll<WorldItem>().Any(w=>w.gameObject.scene==player.scene && w.ItemData==briefing))Pickup("World_Briefing",briefing,interactions,table+Vector3.right*.5f);
        var deadPickup=Pickup("World_DeadTrout",dead,interactions,fishing+Vector3.right*5+Vector3.up*.4f);
        Interact(Find("Research_DeadFish"),"examine_dead_trout",dead);Interact(Find("Research_HealthyFish"),"examine_live_trout",live,2);Interact(Obj("Research_Notes",interactions,table+Vector3.forward*.6f,true),"record_findings").transform.localScale=Vector3.one*.25f;
        var mini=Component<CrowbarMinigame>(Find("CrowbarSystem"));var supply=Cache(cache,"open_cache",mini);Set(supply,"contentsPrefab",null);
        var loot=Obj("CacheLoot",interactions,cache.transform.position+Vector3.up);int j=0;foreach(var it in new[]{knife,flash,fuse,note})Pickup("World_"+it.itemName.Replace(" ",""),it,loot.transform,loot.transform.position+Vector3.right*(j++*.35f));loot.SetActive(false);var se=new UnityEvent();Active(se,loot,true);SetField(supply,"onOpened",se);
        var gc=Cache(gate,"open_gate",mini);var ge=new UnityEvent();if(Find("BlockingBoards"))Active(ge,Find("BlockingBoards"),false);foreach(var n in new[]{"Gate_Left","Gate_Right"})if(Find(n))Active(ge,Find(n),false);SetField(gc,"onOpened",ge);
        var tower=Obj("RelayStation_Placeholder",interactions,gate.transform.position+gate.transform.forward*5);var cabinet=Obj("ElectricalCabinet",tower.transform,tower.transform.position+Vector3.up,true);var cc=Cache(cabinet,"open_cabinet",mini);var socket=Obj("FuseSocket",tower.transform,cabinet.transform.position,true);socket.transform.localScale=Vector3.one*.35f;Interact(socket,"repair_relay",fuse);socket.SetActive(false);var emergency=Item("emergency_note","Emergency Frequency Note",ItemType.Quest);emergency.description="Wildlife emergency frequency: 157.8 MHz";EditorUtility.SetDirty(emergency);var en=Pickup("World_EmergencyNote",emergency,tower.transform,socket.transform.position+Vector3.right*.5f);en.SetActive(false);var ce=new UnityEvent();Active(ce,cabinet,false);Active(ce,socket,true);Active(ce,en,true);SetField(cc,"onOpened",ce);
        var body=new[]{Find("DeadBody"),Find("DeadBody (1)")}.Where(g=>g).OrderBy(g=>Vector3.Distance(g.transform.position,cave)).FirstOrDefault()??Obj("CaveBody",interactions,cave+Vector3.up*.4f,true);Interact(body,"examine_body");
        Trigger(triggers,"Trigger_FishingArea","reach_fishing_area",fishing, new Vector3(14,8,14));Trigger(triggers,"Trigger_Riverbank","reach_riverbank",deadPickup.transform.position,new Vector3(8,8,8));Trigger(triggers,"Trigger_ResearchStation","return_to_station",table,new Vector3(7,6,7));Trigger(triggers,"Trigger_Cache","reach_cache",cache.transform.position,new Vector3(12,8,12));Trigger(triggers,"Trigger_Tower","reach_tower",gate.transform.position,new Vector3(12,8,12));Trigger(triggers,"Trigger_Lodges","reach_lodges",Vector3.Lerp(tower.transform.position,cave,.75f),new Vector3(20,10,20));Trigger(triggers,"Trigger_Cave","reach_cave",cave,new Vector3(20,10,20));Trigger(triggers,"Trigger_Escape","escape_to_station",table,new Vector3(7,6,7));
        var comm=Component<CommunicationManager>(Find("CommunicationManager"));SetField(comm,"channels",new System.Collections.Generic.List<RadioChannel>{new RadioChannel{channelID="BASE",contactName="Ranger Base",frequencyMHz=152.3f},new RadioChannel{channelID="EMERGENCY",contactName="Wildlife Emergency",frequencyMHz=157.8f}});
        var sr=Component<StoryRadio>(Find("RadioDialogue"));var speaker=Component<AudioSource>(sr.gameObject);speaker.playOnAwake=false;speaker.spatialBlend=0;Set(sr,"speaker",speaker);SetField(sr,"transmissions",new[]{"contact_supervisor","report_findings","report_cache","test_relay","receive_distress"}.Select(id=>new StoryRadio.Transmission{channelID=id=="receive_distress"?"EMERGENCY":"BASE",objectiveID=id,onConnected=new UnityEvent()}).ToArray());
        var atm=Component<HorrorAtmosphere>(Find("Atmosphere"));var camera=player.GetComponentInChildren<Camera>(true);if(camera){var lightObj=Obj("Flashlight",camera.transform,camera.transform.position);lightObj.transform.localRotation=Quaternion.identity;var lamp=Component<Light>(lightObj);lamp.type=LightType.Spot;lamp.range=25;lamp.spotAngle=55;lamp.enabled=false;Set(atm,"flashlight",lamp);var toggle=Component<FlashlightInput>(player);Set(toggle,"flashlightItem",flash);Set(toggle,"lamp",lamp);}var health=Component<PlayerHealth>(player);var input=player.GetComponent<PlayerInput>();Set(health,"input",input);player.tag="Player";
        var enemy=Obj("HorrorEnemy",interactions,cave+Vector3.forward*3);var agent=Component<NavMeshAgent>(enemy);agent.speed=4.5f;agent.stoppingDistance=1.2f;Set(Component<Enemy>(enemy),"target",health);enemy.SetActive(false);
        var ev=Component<QuestStoryEvents>(Find("StoryEvents"));var entries=new[]{5,6,7,8}.Select(i=>new QuestStoryEvents.Entry{questID="day1_q0"+i,onStarted=new UnityEvent(),onCompleted=new UnityEvent()}).ToArray();UnityEventTools.AddPersistentListener(entries[0].onStarted,atm.ApplyFog);UnityEventTools.AddPersistentListener(entries[1].onStarted,atm.SilenceBirds);UnityEventTools.AddPersistentListener(entries[2].onStarted,atm.SilenceRiver);Active(entries[2].onStarted,enemy,true);Active(entries[3].onStarted,enemy,false);SetField(ev,"entries",entries);
        var end=Component<StoryEnding>(Find("EndingController"));Set(end,"input",input);var door=Obj("DoorLockInteraction",interactions,table+Vector3.back*2,true);door.transform.localScale=Vector3.one*.3f;Wire(Interact(door,"lock_station"),"onInteract",end.Begin);
        var canvas=Obj("StoryCanvas",null,Vector3.zero);var cv=Component<Canvas>(canvas);cv.renderMode=RenderMode.ScreenSpaceOverlay;cv.sortingOrder=100;Component<CanvasScaler>(canvas);Component<GraphicRaycaster>(canvas);var credits=Panel("CreditsPanel","R O T W A T E R\n\nTHE INVESTIGATION HAS ONLY BEGUN",canvas.transform);Set(end,"credits",credits);var death=Panel("DeathPanel","YOU DID NOT MAKE IT BACK",canvas.transform);Set(health,"deathPanel",death);
        var btn=new GameObject("Restart",typeof(RectTransform),typeof(Image),typeof(Button));btn.transform.SetParent(death.transform,false);var br=(RectTransform)btn.transform;br.anchoredPosition=new Vector2(0,-100);br.sizeDelta=new Vector2(220,60);UnityEventTools.AddPersistentListener(btn.GetComponent<Button>().onClick,health.Restart);var bt=new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI));bt.transform.SetParent(btn.transform,false);var btr=(RectTransform)bt.transform;btr.anchorMin=Vector2.zero;btr.anchorMax=Vector2.one;btr.offsetMin=btr.offsetMax=Vector2.zero;var label=bt.GetComponent<TextMeshProUGUI>();label.text="Restart";label.color=Color.black;label.alignment=TextAlignmentOptions.Center;
        var runes=Obj("AncientRunes",interactions,table+Vector3.up*1.5f);runes.SetActive(false);var beats=new[]{0f,3f,4f,5f,5f,4f,5f,4f}.Select(d=>new StoryEnding.Beat{delay=d,action=new UnityEvent()}).ToArray();Active(beats[3].action,Find("Research_DeadFish"),false);Active(beats[3].action,Find("Research_HealthyFish"),false);Active(beats[4].action,runes,true);foreach(var pair in new[]{(2,"EndingSupervisor"),(5,"EndingKnock"),(6,"EndingFinalVoice")}){var audio=Component<AudioSource>(Obj(pair.Item2,end.transform,end.transform.position));audio.playOnAwake=false;audio.spatialBlend=0;UnityEventTools.AddPersistentListener(beats[pair.Item1].action,audio.Play);}SetField(end,"beats",beats);
        Obj("RotwaterSetupComplete",null,Vector3.zero);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveScene(SceneManager.GetActiveScene());EditorUtility.DisplayDialog("Rotwater","Scene saved. Check placeholder positions, assign audio, bake NavMesh and test all quests. See README.","OK");
    }
}
