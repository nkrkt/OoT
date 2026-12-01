using CharacterControl;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class InputDisplay : MonoBehaviour
{
    [HideInInspector] public PlayerCharacterContext context;
    [SerializeField] private TextMeshProUGUI dodgeText;

    private InteractionSet DodgeInteractions => context.interactions;
    
    // Update is called once per frame
    void Update()
    {
        //TODO: think of some way to get around polling this...
        UpdateDodgeText();
    }

    void UpdateDodgeText()
    {
        if (DodgeInteractions.TryGetBest(out var interaction))
            dodgeText.text = interaction.description;
        else
            dodgeText.text = "";
    }
}
