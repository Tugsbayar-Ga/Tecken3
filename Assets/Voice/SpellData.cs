using UnityEngine;

[CreateAssetMenu(fileName = "NewSpell", menuName = "Spells/SpellData")]
public class SpellData : ScriptableObject
{
    public string spellName;
    public GameObject prefab;
    public float castSpeed = 15f;
    public bool isSelfCast = false;
    public float selfCastDuration = 3f;
}