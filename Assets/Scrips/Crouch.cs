using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crouch : MonoBehaviour
{
    private CharacterController m_CharacterController;
    public GameObject otur;
    public GameObject otur2;
    private bool m_Crouch = false;
    private float m_OriginalHeight;

    [SerializeField] private float m_CrouchHeight = 0.5f;

    void Start()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_OriginalHeight = m_CharacterController.height;
    }
    void CheckCrouch()
    {
        if (m_Crouch == true)
        {
            m_CharacterController.height = m_CrouchHeight;
            otur.SetActive(true);
            otur2.SetActive(false);
        }
        else
        {
            m_CharacterController.height = m_OriginalHeight;
            otur2.SetActive(true);
            otur.SetActive(false);
        }
    }
    public void oturmaq()
    {
        m_Crouch = !m_Crouch;
        CheckCrouch();
    }
}

