using System;
using UnityEngine;
using UnityEngine.Events;

public class StoryRadio : MonoBehaviour
{
    [Serializable] public class Transmission
    {
        public string channelID;
        public string objectiveID;
        public AudioClip clip;
        public UnityEvent onConnected;
    }
    [SerializeField] private AudioSource speaker;
    [SerializeField] private Transmission[] transmissions;
    private CommunicationManager communications;
    private void Start()
    {
        communications = CommunicationManager.Instance;
        if (communications != null) communications.OnChannelConnected += Connected;
    }
    private void OnDestroy()
    {
        if (communications != null) communications.OnChannelConnected -= Connected;
    }
    private void Connected(RadioTuner radio, RadioChannel channel)
    {
        if (!radio.IsTuning) return;
        foreach (var entry in transmissions)
        {
            if (entry.channelID != channel.channelID || !(QuestManager.Instance?.CanReport(entry.objectiveID) ?? false)) continue;
            if (speaker != null && entry.clip != null) speaker.PlayOneShot(entry.clip);
            entry.onConnected?.Invoke();
            QuestManager.Instance.ReportProgress(entry.objectiveID);
            break;
        }
    }
}
