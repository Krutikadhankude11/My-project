using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [Header("References")]
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public Button option1Button;
    public Button option2Button;
    public Button option3Button;
    public Button proceedButton;

    private bool answeredCorrectly = false;

    void Start()
    {
        feedbackText.text = "";
        proceedButton.gameObject.SetActive(false);

        // Assign question
        questionText.text = "What is the unit of Potential Difference?";

        // Set up button listeners
        option1Button.onClick.AddListener(() => Answer(false));
        option2Button.onClick.AddListener(() => Answer(true));  // Correct
        option3Button.onClick.AddListener(() => Answer(false));
    }

    void Answer(bool correct)
    {
        if (correct)
        {
            feedbackText.color = Color.green;
            feedbackText.text = "Congratulations! You understood the concept.\nGet ready to visualize it in the game!";
            proceedButton.gameObject.SetActive(true);
        }
        else
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Please think again and try once more!";
        }
    }
}