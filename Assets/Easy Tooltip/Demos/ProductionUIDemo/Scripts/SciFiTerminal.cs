using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace PixeLadder.EasyTooltip.Demo
{
    public class SciFiTerminal : MonoBehaviour
    {
        [Header("Terminal Output Settings")]
        [Tooltip("The TextMeshPro UI element to display the code. If unassigned, tries to get the attached component.")]
        [SerializeField] private TextMeshProUGUI terminalText;
        [Tooltip("Maximum number of visual lines visible on screen at once.")]
        [SerializeField] private int maxLines = 15;
        [Tooltip("Start with the screen fully populated with code.")]
        [SerializeField] private bool prewarm = true;
        [Tooltip("Minimum wait time before generating a new line.")]
        [SerializeField] private float lineDelayMin = 0.1f;
        [Tooltip("Maximum wait time before generating a new line.")]
        [SerializeField] private float lineDelayMax = 0.5f;

        [Header("Typewriter Effect")]
        [Tooltip("Enable the typewriter effect. If false, lines appear instantly.")]
        [SerializeField] private bool useTypewriter = true;
        [Tooltip("Typing delay for regular text.")]
        [SerializeField] private float fastTypeDelay = 0.01f;
        [Tooltip("Typing delay for dramatic slowdowns.")]
        [SerializeField] private float slowTypeDelay = 0.1f;
        [Tooltip("Chance that a line will be typed dramatically slow.")]
        [Range(0f, 1f)]
        [SerializeField] private float dramaticPauseChance = 0.1f;

        [Header("Cursor Settings")]
        [Tooltip("Enable the blinking cursor.")]
        [SerializeField] private bool useCursor = true;
        [Tooltip("The character used for the blinking cursor.")]
        [SerializeField] private string cursorChar = "█";
        [Tooltip("How fast the cursor blinks.")]
        [SerializeField] private float cursorBlinkRate = 0.4f;

        [Header("Jargon Generator")]
        [Tooltip("Prefixes for generated code lines.")]
        [SerializeField] private string[] jargonPrefixes = { "[CRITICAL SUBROUTINE]", "[BYPASSING FIREWALL]", "[UPLINK ESTABLISHED]", "[REROUTING POWER]", "[DECRYPTING]" };
        [Tooltip("Main buzzwords for generated code lines.")]
        [SerializeField] private string[] jargonBuzzwords = { "MAINFRAME", "PROXY_SERVER", "SECTOR_4", "NEURAL_NET", "OVERRIDE_PROTOCOL" };
        [Tooltip("Suffixes for generated code lines.")]
        [SerializeField] private string[] jargonSuffixes = { ":: SUCCESS", ":: FAILED", ":: IN_PROGRESS", ":: OVERRIDE", ":: ACTIVE" };
        [Tooltip("Chance to generate a pure hex code dump instead of jargon.")]
        [Range(0f, 1f)]
        [SerializeField] private float hexDumpChance = 0.3f;
        [Tooltip("Minimum length of a hex dump line.")]
        [SerializeField] private int hexMinLength = 10;
        [Tooltip("Maximum length of a hex dump line.")]
        [SerializeField] private int hexMaxLength = 40;

        [Header("Decryption/Cipher Effect")]
        [Tooltip("Enable the cipher reveal effect.")]
        [SerializeField] private bool useCipher = true;
        [Tooltip("Chance that a line will use the cipher effect instead of typing.")]
        [Range(0f, 1f)]
        [SerializeField] private float cipherChance = 0.2f;
        [Tooltip("Characters used as garbage text during cipher effect.")]
        [SerializeField] private string cipherCharacters = "%&$*#@!<>?{}[]01";
        [Tooltip("Delay between each character locking into place.")]
        [SerializeField] private float cipherLockDelay = 0.02f;

        [Header("Progress Bar Effect")]
        [Tooltip("Enable inline ASCII progress bars.")]
        [SerializeField] private bool useProgressBar = true;
        [Tooltip("Chance to trigger a progress bar line.")]
        [Range(0f, 1f)]
        [SerializeField] private float progressBarChance = 0.1f;
        [Tooltip("Visual length of the ASCII progress bar.")]
        [SerializeField] private int progressBarLength = 20;
        [Tooltip("Update speed of the progress bar.")]
        [SerializeField] private float progressSpeed = 0.05f;

        [Header("Glitch & Formatting")]
        [Tooltip("Enable random massive indentations.")]
        [SerializeField] private bool useIndentations = true;
        [Tooltip("Chance a line will be heavily indented.")]
        [Range(0f, 1f)]
        [SerializeField] private float indentChance = 0.15f;
        [Tooltip("Enable mid-typing character glitches.")]
        [SerializeField] private bool useGlitch = true;
        [Tooltip("Chance a character glitches during typing.")]
        [Range(0f, 1f)]
        [SerializeField] private float glitchChance = 0.05f;

        [Header("Periodic Screen Clear")]
        [Tooltip("Enable occasional dramatic screen clears.")]
        [SerializeField] private bool usePeriodicClear = true;
        [Tooltip("Minimum time between screen clears.")]
        [SerializeField] private float clearIntervalMin = 15f;
        [Tooltip("Maximum time between screen clears.")]
        [SerializeField] private float clearIntervalMax = 30f;
        [Tooltip("Text displayed during the clear pause.")]
        [SerializeField] private string clearMessage = "\n\n\n\n[ REBOOTING SYSTEM... ]";
        [Tooltip("How long the screen pauses after clearing.")]
        [SerializeField] private float clearPauseDuration = 2f;

        private List<string> lines = new List<string>();
        private string currentTypingLine = "";
        private bool isCursorVisible = false;
        private float nextClearTime;

        private void Awake()
        {
            if (terminalText == null)
            {
                terminalText = GetComponent<TextMeshProUGUI>();
            }

            if (terminalText != null)
            {
#if UNITY_2023_2_OR_NEWER
                terminalText.textWrappingMode = TextWrappingModes.Normal;
#else
                terminalText.enableWordWrapping = true;
#endif
                terminalText.text = "";
            }
        }

        private void OnEnable()
        {
            currentTypingLine = "";
            isCursorVisible = false;

            if (prewarm && lines.Count == 0)
            {
                for (int i = 0; i < maxLines; i++)
                {
                    lines.Add(GenerateContent());
                }
                RefreshDisplay();
            }

            nextClearTime = Time.time + Random.Range(clearIntervalMin, clearIntervalMax);

            StartCoroutine(CursorRoutine());
            StartCoroutine(MainTerminalLoop());
        }

        private IEnumerator CursorRoutine()
        {
            while (true)
            {
                if (!useCursor || string.IsNullOrEmpty(cursorChar))
                {
                    isCursorVisible = false;
                    RefreshDisplay();
                    yield return null;
                    continue;
                }

                isCursorVisible = !isCursorVisible;
                RefreshDisplay();
                yield return new WaitForSeconds(cursorBlinkRate);
            }
        }

        private void RefreshDisplay()
        {
            if (terminalText == null) return;

            string GetDisplayText()
            {
                string output = string.Join("\n", lines);
                if (lines.Count > 0 && !string.IsNullOrEmpty(currentTypingLine))
                {
                    output += "\n";
                }
                output += currentTypingLine;
                if (useCursor && isCursorVisible)
                {
                    output += cursorChar;
                }
                return output;
            }

            terminalText.text = GetDisplayText();

            if (!gameObject.activeInHierarchy) return;

            terminalText.ForceMeshUpdate();

            int safety = 0;
            while (terminalText.textInfo.lineCount > maxLines && lines.Count > 0 && safety < 100)
            {
                lines.RemoveAt(0);
                terminalText.text = GetDisplayText();
                terminalText.ForceMeshUpdate();
                safety++;
            }
        }

        private IEnumerator MainTerminalLoop()
        {
            while (true)
            {
                if (usePeriodicClear && Time.time >= nextClearTime)
                {
                    yield return ClearScreenSequence();
                    nextClearTime = Time.time + Random.Range(clearIntervalMin, clearIntervalMax);
                }

                string targetLine = GenerateContent();

                if (useProgressBar && Random.value < progressBarChance)
                {
                    yield return ProgressBarRoutine();
                }
                else if (useCipher && Random.value < cipherChance)
                {
                    yield return CipherRoutine(targetLine);
                }
                else
                {
                    yield return TypewriterRoutine(targetLine);
                }

                lines.Add(currentTypingLine);
                currentTypingLine = "";
                RefreshDisplay();

                yield return new WaitForSeconds(Random.Range(lineDelayMin, lineDelayMax));
            }
        }

        private string GenerateContent()
        {
            string content = "";

            if (useIndentations && Random.value < indentChance)
            {
                content += new string(' ', Random.Range(4, 15));
            }

            if (Random.value < hexDumpChance)
            {
                content += "0x";
                int length = Random.Range(hexMinLength, hexMaxLength);
                for (int i = 0; i < length; i++)
                {
                    content += Random.Range(0, 16).ToString("X");
                }
            }
            else
            {
                string prefix = jargonPrefixes[Random.Range(0, jargonPrefixes.Length)];
                string buzzword = jargonBuzzwords[Random.Range(0, jargonBuzzwords.Length)];
                string suffix = jargonSuffixes[Random.Range(0, jargonSuffixes.Length)];
                content += $"{prefix} {buzzword} {suffix}";
            }

            return content;
        }

        private IEnumerator TypewriterRoutine(string text)
        {
            if (!useTypewriter)
            {
                currentTypingLine = text;
                RefreshDisplay();
                yield break;
            }

            currentTypingLine = "";
            bool isSlow = Random.value < dramaticPauseChance;
            float delay = isSlow ? slowTypeDelay : fastTypeDelay;

            foreach (char c in text)
            {
                currentTypingLine += c;

                if (useGlitch && Random.value < glitchChance && !string.IsNullOrEmpty(cipherCharacters))
                {
                    char glitchChar = cipherCharacters[Random.Range(0, cipherCharacters.Length)];
                    string glitchedText = currentTypingLine.Substring(0, currentTypingLine.Length - 1) + glitchChar;

                    string actualTypingLine = currentTypingLine;
                    currentTypingLine = glitchedText;
                    RefreshDisplay();

                    yield return new WaitForSeconds(delay);

                    currentTypingLine = actualTypingLine;
                }

                RefreshDisplay();
                yield return new WaitForSeconds(delay);
            }
        }

        private IEnumerator CipherRoutine(string text)
        {
            if (string.IsNullOrEmpty(cipherCharacters))
            {
                yield return TypewriterRoutine(text);
                yield break;
            }

            int len = text.Length;
            char[] displayChars = new char[len];

            for (int i = 0; i < len; i++)
            {
                displayChars[i] = cipherCharacters[Random.Range(0, cipherCharacters.Length)];
            }

            for (int i = 0; i < len; i++)
            {
                displayChars[i] = text[i];

                for (int j = i + 1; j < len; j++)
                {
                    if (displayChars[j] != ' ')
                    {
                        displayChars[j] = cipherCharacters[Random.Range(0, cipherCharacters.Length)];
                    }
                }

                currentTypingLine = new string(displayChars);
                RefreshDisplay();
                yield return new WaitForSeconds(cipherLockDelay);
            }
        }

        private IEnumerator ProgressBarRoutine()
        {
            string prefix = jargonPrefixes[Random.Range(0, jargonPrefixes.Length)];

            for (int i = 0; i <= 100; i += Random.Range(2, 12))
            {
                if (i > 100) i = 100;

                int bars = Mathf.RoundToInt((i / 100f) * progressBarLength);
                string barString = new string('|', bars).PadRight(progressBarLength, '.');
                currentTypingLine = $"{prefix} [{barString}] {i}%";

                RefreshDisplay();
                yield return new WaitForSeconds(progressSpeed);
            }
        }

        private IEnumerator ClearScreenSequence()
        {
            lines.Clear();
            currentTypingLine = "";
            RefreshDisplay();
            yield return new WaitForSeconds(0.2f);

            currentTypingLine = clearMessage;
            RefreshDisplay();
            yield return new WaitForSeconds(clearPauseDuration);

            currentTypingLine = "";
            lines.Clear();
            RefreshDisplay();
        }
    }
}