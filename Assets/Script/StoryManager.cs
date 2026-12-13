using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class StoryManager : MonoBehaviour
{
    [Header("Story UI")]
    public GameObject storyPanel;
    public TMP_Text storyText;
    public Button nextButton;
    public Button skipButton;

    [Header("Typewriter Effect")]
    [Min(0.001f)] public float typingSpeed = 0.04f;

    [Header("Typing Sound")]
    public AudioClip typingSound;
    [Range(0f, 1f)] public float soundVolume = 0.25f;
    [Min(1)] public int soundEveryLetters = 3;

    [Header("Story Content")]
    [TextArea(3, 6)]
    public string[] dialogues =
    {
        "Ngày xưa, Ooo từng là một vương quốc tràn ngập ánh sáng.",
        "Nhưng Nữ Hoàng Nhật Thực đã phá vỡ Ngôi Sao Vĩnh Hằng, khiến bóng tối bao trùm vùng đất.",
        "Những sinh vật bị nguyền rủa xuất hiện khắp nơi.",
        "Giữa bóng tối, một chiến binh trẻ thức tỉnh, mang theo hy vọng cuối cùng của Ooo.",
        "Hành trình giải cứu vương quốc bắt đầu..."
    };

    private AudioSource audioSource;
    private Coroutine typingCoroutine;
    private int storyIndex;
    private bool isTyping;
    private bool isStoryOpen;
    private float previousTimeScale;

    void Start()
    {
        if (storyPanel == null || storyText == null ||
            nextButton == null || skipButton == null)
        {
            Debug.LogError("StoryManager: Chưa gán đủ Story UI trong Inspector!");
            enabled = false;
            return;
        }

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f; // Âm thanh 2D, không phụ thuộc vị trí Player

        nextButton.onClick.AddListener(NextDialogue);
        skipButton.onClick.AddListener(EndStory);

        if (dialogues == null || dialogues.Length == 0)
        {
            storyPanel.SetActive(false);
            return;
        }

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        isStoryOpen = true;
        storyIndex = 0;
        storyPanel.SetActive(true);
        ShowDialogue();
    }

    void ShowDialogue()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(dialogues[storyIndex]));
    }

    IEnumerator TypeText(string sentence)
    {
        isTyping = true;
        storyText.text = sentence;
        storyText.maxVisibleCharacters = 0;
        storyText.ForceMeshUpdate();

        int total = storyText.textInfo.characterCount;
        int letterCount = 0;

        for (int i = 1; i <= total; i++)
        {
            storyText.maxVisibleCharacters = i;
            char currentChar = storyText.textInfo.characterInfo[i - 1].character;

            // Không phát tiếng ở khoảng trắng và dấu câu.
            if (!char.IsWhiteSpace(currentChar) && !char.IsPunctuation(currentChar))
            {
                letterCount++;
                if (typingSound != null && letterCount % soundEveryLetters == 0)
                {
                    audioSource.PlayOneShot(typingSound, soundVolume);
                }
            }

            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void NextDialogue()
    {
        if (!isStoryOpen) return;

        if (isTyping)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }

            audioSource.Stop();
            storyText.maxVisibleCharacters = int.MaxValue;
            isTyping = false;
            return;
        }

        storyIndex++;
        if (storyIndex < dialogues.Length)
            ShowDialogue();
        else
            EndStory();
    }

    public void EndStory()
    {
        if (!isStoryOpen) return;

        isStoryOpen = false;
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        audioSource.Stop();
        Time.timeScale = previousTimeScale;
        storyPanel.SetActive(false);
    }

    void OnDisable()
    {
        if (isStoryOpen)
        {
            isStoryOpen = false;
            Time.timeScale = previousTimeScale;
            if (audioSource != null) audioSource.Stop();
        }
    }

    void OnDestroy()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextDialogue);
        if (skipButton != null)
            skipButton.onClick.RemoveListener(EndStory);
    }
}
