using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [System.Serializable]
    public class DialogueLine
    {
        public string id;
        public AudioClip clip;
        public bool isRadio;
        public bool playOnce = true;
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource playerVoice;
    [SerializeField] private AudioSource radioVoice;

    [Header("Dialogue")]
    [SerializeField] private DialogueLine[] dialogueLines;

    [Header("Opening Dialogue")]
    [SerializeField] private string openingLine = "P01";
    [SerializeField] private float openingDelay = 2f;

    [Header("Settings")]
    [SerializeField] private float dialogueGap = 0.5f;

    private Dictionary<string, DialogueLine> dialogue =
        new Dictionary<string, DialogueLine>();

    private Queue<DialogueLine> queue =
        new Queue<DialogueLine>();

    private HashSet<string> playedLines =
        new HashSet<string>();

    private bool isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        foreach (DialogueLine line in dialogueLines)
        {
            if (!string.IsNullOrEmpty(line.id))
                dialogue[line.id] = line;
        }
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(openingDelay);

        PlayDialogue(openingLine);
    }

    public void PlayDialogue(string id)
    {
        if (!dialogue.TryGetValue(id, out DialogueLine line))
        {
            Debug.LogWarning("Dialogue not found: " + id);
            return;
        }

        if (line.clip == null)
            return;

        if (line.playOnce && playedLines.Contains(id))
            return;

        if (line.playOnce)
            playedLines.Add(id);

        queue.Enqueue(line);

        if (!isPlaying)
            StartCoroutine(ProcessDialogue());
    }

    public void PlaySequence(string ids)
    {
        foreach (string id in ids.Split(','))
        {
            PlayDialogue(id.Trim());
        }
    }

    private IEnumerator ProcessDialogue()
    {
        isPlaying = true;

        while (queue.Count > 0)
        {
            DialogueLine line = queue.Dequeue();

            AudioSource source = line.isRadio
                ? radioVoice
                : playerVoice;

            if (source == null)
                continue;

            source.clip = line.clip;
            source.Play();

            yield return new WaitWhile(
                () => source.isPlaying
            );

            yield return new WaitForSeconds(dialogueGap);
        }

        isPlaying = false;
    }
}