using UnityEngine;
using TMPro;

public class CharacterInfo : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField birthYearInput;
    public TMP_Text resultText;

    public TMP_Dropdown characterDropdown;
    public TMP_Text characterDescription;

    public GameObject hats;
    public GameObject clothes;
    public GameObject accessories;

    public void CalculateAge()
    {
        string name = nameInput.text;
        int age = 2026 - int.Parse(birthYearInput.text);
        resultText.text = "Superhero " + name + " is " + age + " years old!";
    }

    public void ChangeCharacter()
    {
        if (characterDropdown.value == 0)
            characterDescription.text = "Oskars is brave superhero!";
        else
            characterDescription.text = "Anna is smart superhero!";
    }

    public void ShowHats(bool show)
    {
        hats.SetActive(show);
    }

    public void ShowClothes(bool show)
    {
        clothes.SetActive(show);
    }

    public void ShowAccessories(bool show)
    {
        accessories.SetActive(show);
    }

    public Transform character;

    public void ChangeHeight(float value)
    {
        character.localScale = new Vector3(1, value, 1);
    }

    public void ChangeWidth(float value)
    {
        character.localScale = new Vector3(value, 1, 1);
    }
}
