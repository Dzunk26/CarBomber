using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [SerializeField] private GameObject btnGameOver;

    private void Awake()
    {
        Instance = this;
    }

    public void OnGameOver()
    {
        btnGameOver.SetActive(true);
    }
}
