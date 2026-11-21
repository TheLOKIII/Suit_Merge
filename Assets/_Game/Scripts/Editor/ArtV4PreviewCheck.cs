using System;
using System.IO;
using System.Linq;
using SuitMerge.View.ArtV4;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SuitMerge.EditorTools
{
    // Batch smoke check: exercise all 3 themes × Loading/Home/Board after import.
    public static class ArtV4PreviewCheck
    {
        private const string Key="SuitMerge.ArtV4.PreviewCheck";
        private static double next;
        private static int step, pending=-1, errors;
        [Serializable] private class Report { public int combinations,errors; public bool passed; }
        [InitializeOnLoadMethod] private static void Install()
        {
            if(!SessionState.GetBool(Key,false))return;
            EditorApplication.playModeStateChanged-=State;
            EditorApplication.playModeStateChanged+=State;
            Application.logMessageReceived-=Log; Application.logMessageReceived+=Log;
            if(EditorApplication.isPlaying)Begin();
        }
        public static void Run()
        {
            SessionState.SetBool(Key,true);Install();
            EditorSceneManager.OpenScene("Assets/_Game/ArtV4/Scenes/ArtV4Preview.unity");
            EditorApplication.isPlaying=true;
        }
        private static void State(PlayModeStateChange state) { if(state==PlayModeStateChange.EnteredPlayMode)Begin(); }
        private static void Begin() { next=EditorApplication.timeSinceStartup+.5;EditorApplication.update-=Tick;EditorApplication.update+=Tick; }
        private static void Log(string message,string trace,LogType type) { if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors++; }
        private static void Tick()
        {
            if(EditorApplication.timeSinceStartup<next)return;
            try
            {
                var preview=UnityEngine.Object.FindFirstObjectByType<ArtV4Preview>();
                if(preview==null)throw new Exception("Preview did not start");
                if(pending>=0)
                {
                    var host=GameObject.Find("Art v4 — visual preview");
                    if(host==null)throw new Exception("Canvas missing");
                    var images=host.GetComponentsInChildren<Image>(true);
                    if(images.Any(i=>i.sprite==null))throw new Exception("Unassigned image in combination "+pending);
                    if(images.Length<10||host.GetComponentsInChildren<TextMeshProUGUI>(true).Length<5)throw new Exception("Incomplete preview hierarchy");
                    Debug.Log("ART_V4_PREVIEW_CHECK: theme "+pending/3+", view "+pending%3+", "+images.Length+" images");pending=-1;
                }
                if(step==9){Finish();return;}
                preview.ShowPreview(step/3,step%3);pending=step++;next=EditorApplication.timeSinceStartup+.35;
            }
            catch(Exception e){errors++;Debug.LogException(e);Finish();}
        }
        private static void Finish()
        {
            EditorApplication.update-=Tick;Application.logMessageReceived-=Log;SessionState.SetBool(Key,false);
            File.WriteAllText("ArtV4/Revision2/preview-validation.json",JsonUtility.ToJson(new Report{combinations=step,errors=errors,passed=step==9&&errors==0},true));
            Debug.Log("ART_V4_PREVIEW_CHECK_DONE: "+step+" combinations, "+errors+" errors.");EditorApplication.Exit(step==9&&errors==0?0:1);
        }
    }
}
