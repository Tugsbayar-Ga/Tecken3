using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;
using TMPro;

public class SpellManager : MonoBehaviour
{
    [Header("Spells")]
    public List<SpellData> spells;

    [Header("Cast Point")]
    public Transform castPoint; // Assign your Camera or hand transform

    [Header("UI (optional)")]
    public TextMeshProUGUI spellFeedbackText; // shows which spell was cast

    private KeywordRecognizer recognizer;
    private Dictionary<string, SpellData> spellLookup = new();

    void Start()
    {
        if (spells == null || spells.Count == 0)
        {
            Debug.LogWarning("SpellManager: No spells assigned!");
            return;
        }

        var keywords = new string[spells.Count];
        for (int i = 0; i < spells.Count; i++)
        {
            spellLookup[spells[i].spellName.ToLower()] = spells[i];
            keywords[i] = spells[i].spellName;
        }

        recognizer = new KeywordRecognizer(keywords, ConfidenceLevel.Low);
        recognizer.OnPhraseRecognized += OnPhraseRecognized;
        recognizer.Start();

        Debug.Log("Voice spell system ready! Say: " + string.Join(", ", keywords));
    }

    void OnDestroy()
    {
        if (recognizer != null && recognizer.IsRunning)
        {
            recognizer.OnPhraseRecognized -= OnPhraseRecognized;
            recognizer.Stop();
            recognizer.Dispose();
        }
    }

    void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        string keyword = args.text.ToLower();

        if (!spellLookup.TryGetValue(keyword, out SpellData spell))
            return;

        CastSpell(spell);
    }

    void CastSpell(SpellData spell)
    {
        if (spell.isSelfCast)
            CastSelfSpell(spell);
        else
            CastProjectile(spell);

        ShowFeedback($"✦ {spell.spellName}!");
        Debug.Log($"Cast: {spell.spellName}");
    }

    void CastProjectile(SpellData spell)
    {
        if (spell.prefab == null)
        {
            Debug.LogWarning($"{spell.spellName}: prefab not assigned!");
            return;
        }

        GameObject projectile = Instantiate(
            spell.prefab,
            castPoint.position,
            castPoint.rotation
        );

        if (projectile.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = castPoint.forward * spell.castSpeed;
        }
        else
        {
            var mover = projectile.AddComponent<SpellProjectileMover>();
            mover.direction = castPoint.forward;
            mover.speed = spell.castSpeed;
        }

        Destroy(projectile, 5f);
    }

    void CastSelfSpell(SpellData spell)
    {
        if (spell.prefab == null)
        {
            Debug.LogWarning($"{spell.spellName}: prefab not assigned!");
            return;
        }

        GameObject effect = Instantiate(
            spell.prefab,
            transform.position,
            Quaternion.identity
        );

        effect.transform.SetParent(transform);
        Destroy(effect, spell.selfCastDuration);
    }

    Coroutine feedbackCoroutine;

    void ShowFeedback(string message)
    {
        if (spellFeedbackText == null) return;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(FeedbackRoutine(message));
    }

    IEnumerator FeedbackRoutine(string message)
    {
        spellFeedbackText.text = message;
        spellFeedbackText.color = Color.white;
        spellFeedbackText.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 2f;
            spellFeedbackText.color = new Color(1f, 1f, 1f, 1f - t);
            yield return null;
        }

        spellFeedbackText.gameObject.SetActive(false);
    }
}