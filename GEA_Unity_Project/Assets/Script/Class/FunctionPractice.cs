using UnityEngine;

public class FunctionPractice : MonoBehaviour
{


    string GetGrade(int score)
    {
        if (score >= 90) return "A";
        if (score >= 70) return "B";
        return "C";
    }

    [ContextMenu("함수 실습")]
    void ShowGrades()
    {
        Debug.Log("95 점: " + GetGrade(95));
        Debug.Log("70 점: " + GetGrade(70));
        Debug.Log("10 점: " + GetGrade(10));
    }
    //void ShowGrades()
    //{
    //    int[] score = { 95, 70, 10 };
    //    Debug.Log(GetGrade(score));
    //}
    //string GetGrade(int score)
    //{
    //    if(score.Length==)

    //}
}
