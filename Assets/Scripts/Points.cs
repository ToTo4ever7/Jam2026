using UnityEngine;
using TMPro;

public class Points : MonoBehaviour
{
    public int points;
    public TextMeshProUGUI textPoints;
    public Movement pointsPlus;
    public Movement pointsMinus;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textPoints.enabled = true;
        points = 0;
        pointsPlus = FindAnyObjectByType<Movement>();
        pointsMinus = FindAnyObjectByType<Movement>();
    }

    // Update is called once per frame
    void Update()
    {
        textPoints.text = points.ToString();
        if (pointsPlus != null && pointsPlus.collisionPointsUp)
        {
            pointsPlus.collisionPointsUp = false;
            PlusPoits(100);
        }
        if (pointsMinus != null && pointsMinus.collisionPointsDown)
        {
            pointsMinus.collisionPointsDown = false;
            MinusPoits(100);
        }
    }
    public void PlusPoits(int quantity)
    {
        points += quantity;
    }
    public void MinusPoits(int quantity)
    {
        points -= quantity;
        if (points < 0)
        {
            points = 0;
        }
    }

}
