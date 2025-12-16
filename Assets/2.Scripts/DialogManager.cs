using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

public class DialogManager : MonoBehaviour
{
    [Header("UI 연결")]
    public Text dialogText;
    public Text nameText;
    public GameObject dialogPanel;
    //public GameObject clickButton;

    [Header("타이핑 설정")]
    public float typingSpeed = 0.02f; // 타이핑 속도 빠르게 조정
    public AudioSource typeSound;

    [Header("진행 텀 설정")]
    public float postTypingDelay = 0.2f;   // 입력 잠금 시간
    public float gotoDelay = 1.0f;         // GOTO 전환 시간

    [Header("선택지 관련")]
    public GameObject choicePanel;
    public Button choiceButton1;
    public Button choiceButton2;
    public Button choiceButton3;

    [Header("데이터 연결")]
    public DialogLoader dialogLoader;
    public ChoiceLoader choiceLoader;

    [Header("캐릭터 이미지 관련")]
    public Image characterImage;
    public List<CharacterPortrait> portraits = new List<CharacterPortrait>();

    [Header("배경 관련")]
    public Image backgroundImage; // 배경 이미지 표시용
    [Tooltip("Resources/Backgrounds 폴더 내 배경 스프라이트 이름으로 불러옵니다.")]
    public string backgroundFolder = "Backgrounds";

    // 저장
    public string currentChapterName;
    public int currentIndex;
    public string currentBackgroundName;

    private int currentLine = 0;
    private bool isTyping = false;
    public bool lineFinished = false;
    private bool isChoiceActive = false;
    private Coroutine typingCoroutine;
    private string lastValidBackground = "";
    // 조사 창이 열려 있을 때 대사 클릭을 막는 용도
    public bool isInvestigationActive = false;
    public SplinterManager splinterManager;

    // GOTO 클릭 대기용 변수
    private bool isWaitingForGoto = false;
    private int pendingGotoLine = -1;

    // END 클릭 대기용 변수
    private bool isWaitingForEndClick = false;

    [Header("조사 버튼 목록")]
    public List<InvestigateButton> investigateButtons;
    private bool investigationButtonsLocked = false;

    public static DialogManager Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (dialogLoader == null) dialogLoader = GetComponent<DialogLoader>();
        if (choiceLoader == null) choiceLoader = GetComponent<ChoiceLoader>();

        dialogLoader.LoadDialogue();
        choiceLoader.LoadChoices();

        dialogPanel.SetActive(true);
        choicePanel.SetActive(false);
        //clickButton.SetActive(false);
        StartTyping();
    }

    void Update()
    {
        // 선택지 모드면 클릭 무시
        if (isChoiceActive) return;

        // 타이핑 중이면 클릭 무시
        if (isTyping) return;

        // 클릭 입력이 아니면 무시
        if (!Input.GetMouseButtonDown(0) && !Input.GetKeyDown(KeyCode.Space))
            return;

        // 조사 모드일 경우, 반드시 dialogPanel 위 클릭만 허용
        if (isInvestigationActive)
        {
            if (!IsPointerOverDialoguePanel())
                return;
        }
        else
        {
            // 평소에는 UI 위 클릭 시 무시
            if (EventSystem.current.IsPointerOverGameObject())
                return;
        }

        // END 대기
        if (isWaitingForEndClick)
        {
            isWaitingForEndClick = false;
            CloseDialogue();
            return;
        }

        // GOTO 대기
        if (isWaitingForGoto)
        {
            isWaitingForGoto = false;
            currentLine = pendingGotoLine;
            pendingGotoLine = -1;
            StartTyping();
            return;
        }

        // 다음 줄로
        if (lineFinished)
        {
            lineFinished = false;
            NextLine();
        }
    }

    private bool IsPointerOverDialoguePanel()
    {
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (var r in results)
        {
            if (r.gameObject == dialogPanel || r.gameObject.transform.IsChildOf(dialogPanel.transform))
                return true;
        }
        return false;
    }



    void StartTyping()
    {
        if (typeSound != null)
        {
            typeSound.loop = false;
            typeSound.Play();
        }
        // 이전 타이핑 중이면 중단
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine());
        LockInvestigationButtons();

    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        lineFinished = false;
        dialogText.text = "";

        var lineData = dialogLoader.lines[currentLine];

        // 이름 및 캐릭터, 배경 업데이트
        nameText.text = lineData.character;
        UpdateCharacterImage(lineData.character);
        UpdateBackground(lineData.background);

        // 타이핑 효과
        foreach (char c in lineData.line)
        {
            dialogText.text += c;
            yield return new WaitForSeconds(typingSpeed);

            //if (typeSound && typeSound.clip)
            //    typeSound.PlayOneShot(typeSound.clip);
            
        }
        //// 타이핑 효과
        //foreach (char c in lineData.line)
        //{
        //    dialogText.text += c;
        //    if (typeSound != null)
        //    {
        //        typeSound.loop = true;
        //        typeSound.Play();
        //    }
        //    //if (typeSound && typeSound.clip)
        //    //    typeSound.PlayOneShot(typeSound.clip);
        //    yield return new WaitForSeconds(typingSpeed);
        //}

        // 대화 내용 백업 저장
        if (DialogueBackup.Instance != null)
            DialogueBackup.Instance.AddDialogue(lineData.character, lineData.line);

        // 타이핑 종료 후 대기
        isTyping = false;
        UnlockInvestigationButtons();
        lineFinished = true;
        yield return new WaitForSeconds(postTypingDelay);

        // 명령 처리
        if (!string.IsNullOrEmpty(lineData.command))
        {
            string[] commands = lineData.command.Split('|');

            foreach (var raw in commands)
            {
                string command = raw.Trim().ToUpperInvariant();

                // 씬 이동 처리
                if (command.StartsWith("GOTO_SCENE"))
                {
                    string sceneName = command.Substring(command.IndexOf(":") + 1).Trim();
                    Debug.Log($"[SCENE 이동 발생] → {sceneName}");
                    SceneManager.LoadScene(sceneName);
                    yield break;
                }

                // TAG 처리
                else if (command.StartsWith("TAG:"))
                {
                    string tagName = command.Substring(4).Trim();
                    // TAG 등록은 DialogLoader에서 이미 되어있음 → 무시해도 됨
                }

                // CHOICE 처리
                else if (command.StartsWith("CHOICE"))
                {
                    int id;
                    if (TryParseAfterColon(command, out id))
                    {
                        lineFinished = false;
                        isChoiceActive = true;
                        yield return new WaitForSeconds(0.05f);
                        ShowChoices(id);
                        yield break;
                    }
                }

                // GOTO 처리
                else if (command.StartsWith("GOTO"))
                {
                    int nextId;
                    if (TryParseAfterColon(command, out nextId))
                    {
                        pendingGotoLine = nextId;
                        isWaitingForGoto = true;
                        yield break;
                    }
                }

                // END 처리
                else if (command == "END")
                {
                    isTyping = false;
                    lineFinished = false;
                    isChoiceActive = false;
                    isWaitingForGoto = false;
                    pendingGotoLine = -1;
                    isWaitingForEndClick = true;

                    yield break;
                }

                // SPLINTER 처리
                else if (command.StartsWith("SPLINTER"))
                {
                    string id = command.Substring(command.IndexOf(":") + 1).Trim();
                    id = id.ToLower();
                    Debug.Log("획득한 기억 파편 = " + id);

                    if (splinterManager != null)
                        splinterManager.AddSplinter(id);
                }

                // ITEM 처리
                else if (command.StartsWith("ITEM"))
                {
                    string id = command.Substring(command.IndexOf(":") + 1).Trim().ToLower();
                    Debug.Log("획득한 아이템 : " + id);

                    if (InventoryManager.Instance != null)
                        InventoryManager.Instance.AddItem(id);

                    yield return new WaitForSeconds(0.1f);
                }

                // LIKE 처리 (우정 수치)
                else if (command.StartsWith("LIKE"))
                {
                    string[] parts = command.Split(':');
                    if (parts.Length == 3)
                    {
                        string target = parts[1].Trim();
                        int value;
                        if (int.TryParse(parts[2], out value))
                        {
                            AffectionManager.Instance.AddAffection(target, value);
                            Debug.Log($"[우정 수치] {target} {value:+#;-#;0}");
                        }
                    }
                }

                // BGM 처리
                else if (command.StartsWith("BGM"))
                {
                    string bgmName = command.Substring(command.IndexOf(":") + 1).Trim();
                    Debug.Log($"[BGM 명령 발생] {bgmName}");

                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlayBGM(bgmName);
                    else
                        Debug.LogError("AudioManager.Instance가 NULL 입니다!");

                    yield return new WaitForSeconds(0.1f);
                }

                // 조건 분기 (우정 수치 가장 높은 캐릭터)
                else if (command.StartsWith("CONDITION:MAX_AFF"))
                {
                    string[] parts = command.Split('=');
                    if (parts.Length < 2)
                        continue;

                    string targetName = parts[1].Trim();   // 우주 / 태양 / 은하

                    string maxCharacter = GetMaxAffectionCharacter();

                    // 조건 불충족 → 다음 줄로 즉시 이동
                    if (maxCharacter != targetName)
                    {
                        Debug.Log($"[조건 불충족] {targetName} ≠ MAX → 다음 라인으로 이동");
                        currentLine++;        // 바로 다음 줄로 이동
                        StartTyping();
                        yield break;          // 흐름 종료
                    }

                    // 조건 충족 → 같은 줄에 있는 GOTO 실행
                    if (raw.Contains("GOTO"))
                    {
                        int idx = raw.IndexOf("GOTO:");
                        if (idx >= 0)
                        {
                            string gotoNum = raw.Substring(idx + 5).Trim();
                            int nextLine;

                            if (int.TryParse(gotoNum, out nextLine))
                            {
                                Debug.Log($"[조건 충족] MAX={targetName} → GOTO {nextLine}");
                                currentLine = nextLine;
                                StartTyping();
                                yield break;
                            }
                        }
                    }
                    else
                    {
                        Debug.Log($"[CONDITION] {targetName} 은 최고 호감도가 아님 → 무시");
                    }
                }


            }
        }

        // 타이핑이 끝나면 사운드 정지
        if (typeSound != null)
        {
            typeSound.Stop();
        }

    }

    private string GetMaxAffectionCharacter()
    {
        Dictionary<string, int> data = AffectionManager.Instance.GetAllAffection();

        string maxName = "";
        int maxValue = -999;

        foreach (var pair in data)
        {
            if (pair.Value > maxValue)
            {
                maxValue = pair.Value;
                maxName = pair.Key;
            }
        }

        return maxName;
    }


    void LockInvestigationButtons()
    {
        investigationButtonsLocked = true;

        foreach (var btn in investigateButtons)
        {
            if (btn != null && btn.GetComponent<Button>() != null)
            {
                btn.GetComponent<Button>().interactable = false;
            }
        }
    }

    void UnlockInvestigationButtons()
    {
        // END나 CHOICE 같은 상황에서는 풀면 안됨
        if (isWaitingForEndClick || isChoiceActive || isWaitingForGoto) return;

        investigationButtonsLocked = false;

        foreach (var btn in investigateButtons)
        {
            if (btn != null && btn.GetComponent<Button>() != null)
            {
                btn.GetComponent<Button>().interactable = true;
            }
        }
    }

    private InvestigateButton lastClickedInvestigateButton = null;
    public void OnInvestigationButtonPressed(InvestigateButton btn)
    {
        lastClickedInvestigateButton = btn;
        isInvestigationActive = true;
    }

    void CloseDialogue()
    {
        isTyping = false;
        lineFinished = false;
        isChoiceActive = false;
        isWaitingForGoto = false;
        pendingGotoLine = -1;
        isWaitingForEndClick = false;

        dialogPanel.SetActive(false);

        // 조사 버튼 느낌표 제거
        if (lastClickedInvestigateButton != null)
        {
            lastClickedInvestigateButton.HideExclamation();
            lastClickedInvestigateButton = null;
        }

        UpdateButtonsByBackground(lastValidBackground);
        Debug.Log("대화 종료 (END)");
    }

    void NextLine()
    {
        if (currentLine + 1 >= dialogLoader.lines.Count)
        {
            dialogPanel.SetActive(false);
            return;
        }

        // 현재 코루틴 정리하고 다음 줄 실행
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        currentLine++;
        StartTyping();
    }

    // 2025-11-23일 11:30 (수정)
    void ProcessCommand(string command)
    {
        if (string.IsNullOrEmpty(command))
            return;

        command = command.Trim().Replace("\r", "").Replace("\n", "");
        Debug.Log($"[COMMAND RAW] '{command}'");

        //// BGM:OFF 기능
        //if (command.Equals("BGM:OFF", System.StringComparison.OrdinalIgnoreCase))
        //{
        //    Debug.Log("[BGM 명령 발생] OFF");
        //    if (AudioManager.Instance != null)
        //        AudioManager.Instance.StopBGM();
        //    else
        //        Debug.LogError("AudioManager.Instance = NULL");

        //    return;
        //}

        // BGM 변경 기능
        if (command.StartsWith("BGM:", System.StringComparison.OrdinalIgnoreCase))
        {
            string bgmName = command.Substring(4).Trim();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayBGM(bgmName);
                Debug.Log($"BGM 변경 → {bgmName}");
            }
            else
            {
                Debug.LogError("AudioManager.Instance = NULL");
            }

            return;
        }

        command = command.Trim().Replace("\r", "").Replace("\n", "");
        Debug.Log($"[COMMAND RAW] '{command}'");

        // SPLINTER
        if (command.StartsWith("SPLINTER:"))
        {
            string id = command.Replace("SPLINTER:", "").Trim().ToLower();
            Debug.Log("획득 명령 발견 → SPLINTER : " + id);

            splinterManager.AddSplinter(id);
            return;
        }

        // ITEM
        if (command.StartsWith("ITEM:", System.StringComparison.OrdinalIgnoreCase))
        {
            string id = command.Replace("ITEM:", "").Trim().ToLower();
            Debug.Log("획득 명령 발견 → ITEM : " + id);

            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager.Instance = NULL");
                return;
            }

            InventoryManager.Instance.AddItem(id);
            return;
        }
        Debug.Log($"Unknown command");

        // 엔딩 후 StartScene으로 이동
        if (command.StartsWith("GOTO_SCENE:", System.StringComparison.OrdinalIgnoreCase))
        {
            string sceneName = command.Substring("GOTO_SCENE:".Length).Trim();

            Debug.Log($"[SCENE 이동] {sceneName} 로드");

            SceneManager.LoadScene(sceneName);
            return;
        }
    }


    public void StartInvestigationByTag(string tagName)
    {
        isInvestigationActive = true;
        foreach (var tag in dialogLoader.surveyTags)
        {
            if (tag.tagName.Equals(tagName, System.StringComparison.OrdinalIgnoreCase))
            {
                StartInvestigation(tag.startId);
                return;
            }
        }

        Debug.LogError($"조사 태그 '{tagName}'를 찾을 수 없습니다.");
    }

    public void StartInvestigation(int startLine)
    {
        // 조사 모드 시작
        dialogPanel.SetActive(true);
        //clickButton.SetActive(false);

        currentLine = startLine;
        StartTyping();
    }

    void ShowChoices(int choiceId)
    {
        ChoiceData choiceData = choiceLoader.GetChoiceById(choiceId);
        if (choiceData == null)
        {
            Debug.LogError($"선택지 {choiceId}를 찾을 수 없습니다.");
            return;
        }

        isChoiceActive = true;
        choicePanel.SetActive(true);

        SetupChoiceButton(choiceButton1, choiceData.choice1, choiceData.next1);
        SetupChoiceButton(choiceButton2, choiceData.choice2, choiceData.next2);
        SetupChoiceButton(choiceButton3, choiceData.choice3, choiceData.next3);
    }

    void SetupChoiceButton(Button button, string text, int nextId)
    {
        text = text.Trim();

        button.gameObject.SetActive(!string.IsNullOrEmpty(text));
        button.GetComponentInChildren<Text>().text = text;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            choicePanel.SetActive(false);
            isChoiceActive = false;
            currentLine = nextId;
            StartTyping();
        });
    }

    void UpdateCharacterImage(string characterName)
    {
        if (characterImage == null) return;

        if (string.IsNullOrEmpty(characterName))
        {
            characterImage.gameObject.SetActive(false);
            return;
        }

        foreach (var portrait in portraits)
        {
            if (portrait.characterName == characterName)
            {
                characterImage.sprite = portrait.characterSprite;
                characterImage.gameObject.SetActive(true);
                return;
            }
        }

        characterImage.gameObject.SetActive(false);
    }

    void UpdateBackground(string backgroundName)
    {
        if (!string.IsNullOrEmpty(backgroundName))
        {
            lastValidBackground = backgroundName;
        }

        if (backgroundImage == null || string.IsNullOrEmpty(backgroundName))
            return;

        Sprite newBg = Resources.Load<Sprite>($"{backgroundFolder}/{backgroundName}");
        if (newBg != null)
        {
            backgroundImage.sprite = newBg;
            backgroundImage.gameObject.SetActive(true);
        }

        UpdateButtonsByBackground(backgroundName);
    }


    void UpdateButtonsByBackground(string bgName)
    {
        foreach (var btn in investigateButtons)
        {
            bool shouldShow = false;

            foreach (var bg in btn.appearOnBackgrounds)
            {
                if (bg.Equals(bgName, System.StringComparison.OrdinalIgnoreCase))
                {
                    shouldShow = true;
                    break;
                }
            }

            btn.gameObject.SetActive(shouldShow);
        }
    }

    // 숫자 파싱
    private bool TryParseAfterColon(string command, out int result)
    {
        result = -1;
        int idx = command.IndexOf(':');
        if (idx < 0 || idx + 1 >= command.Length) return false;
        string after = command.Substring(idx + 1).Trim();
        return int.TryParse(after, out result);
    }

    public void OnDialogueAreaClicked()
    {
        // 조사 UI가 아닐 때는 클릭 return 하지 않음
        if (isInvestigationActive && EventSystem.current.IsPointerOverGameObject())
            return;

        // 타이핑 중일 때 클릭 무시
        if (isTyping) return;

        // END 처리
        if (isWaitingForEndClick)
        {
            isWaitingForEndClick = false;
            CloseDialogue();   // END에서 대사창 닫기 정상 작동
            return;
        }

        // GOTO 처리
        if (isWaitingForGoto)
        {
            isWaitingForGoto = false;
            currentLine = pendingGotoLine;
            pendingGotoLine = -1;
            StartTyping();
            return;
        }

        // 선택지 모드면 UI로 선택만 가능하게
        if (isChoiceActive)
            return;

        // 줄 진행
        if (lineFinished)
        {
            lineFinished = false;
            NextLine();
        }
    }

    // 현재 줄 번호 반환
    public int GetCurrentLine()
    {
        return currentLine;
    }

    // 현재 배경 이름 반환
    public string GetCurrentBackground()
    {
        return lastValidBackground;
    }

    // 현재 챕터 이름 반환
    public string GetCurrentChapter()
    {
        return currentChapterName;
    }

    // 저장된 상태를 불러올 때 호출
    public void LoadDialogueState(string chapter, int line, string bgName)
    {
        currentChapterName = chapter;
        currentLine = line;
        lastValidBackground = bgName;

        if (!string.IsNullOrEmpty(bgName))
            UpdateBackground(bgName);

        dialogPanel.SetActive(true);
        StartTyping();
    }

    // SaveLoadManager에서 호출할 수 있는 래퍼
    public void ChangeBackground(string bgName)
    {
        UpdateBackground(bgName);
    }

    public void LoadChapter(string chapterName, int line)
    {
        currentChapterName = chapterName;
        currentLine = line;

        dialogPanel.SetActive(true);
        StartTyping();
    }
    public void LoadChapter(string chapterName)
    {
        currentChapterName = chapterName;
        currentLine = 0;

        dialogPanel.SetActive(true);
        StartTyping();
    }

    public void ApplyBgmFromHistory(int lineIndex)
    {
        if (dialogLoader == null || dialogLoader.lines == null || dialogLoader.lines.Count == 0)
            return;

        if (AudioManager.Instance == null)
            return;

        int i = Mathf.Clamp(lineIndex, 0, dialogLoader.lines.Count - 1);

        for (; i >= 0; i--)
        {
            string cmdRaw = dialogLoader.lines[i].command;
            if (string.IsNullOrEmpty(cmdRaw)) continue;

            // 커맨드가 여러 개일 수 있으니 분리
            string[] parts = cmdRaw.Split('|');
            foreach (var part in parts)
            {
                string token = part.Trim();

                // BGM:xxx 찾기 (대소문자 무시)
                if (token.StartsWith("BGM:", System.StringComparison.OrdinalIgnoreCase))
                {
                    string bgmValue = token.Substring(4).Trim();

                    // OFF 처리
                    if (string.Equals(bgmValue, "OFF", System.StringComparison.OrdinalIgnoreCase) ||
                        string.IsNullOrEmpty(bgmValue))
                    {
                        AudioManager.Instance.StopBGM();
                    }
                    else
                    {
                        AudioManager.Instance.PlayBGM(bgmValue);
                    }
                    return; // 찾았으면 종료
                }
            }
        }

        // 챕터 시작까지 BGM이 없으면 정지
        AudioManager.Instance.StopBGM();
    }

}

[System.Serializable]
public class CharacterPortrait
{
    public string characterName;
    public Sprite characterSprite;
}
