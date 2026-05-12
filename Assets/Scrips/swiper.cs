using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class swiper : MonoBehaviour
{
    public Transform cameraTransform;

    public float cameraSensitivity;

    int leftFingerId, rightFingerId;
    float halfScreenWidth;

    Vector2 lookInput;
    float cameraPitch;

    void Start()
    {
        leftFingerId = -1;
        rightFingerId = -1;

        halfScreenWidth = Screen.width / 2;

    }

    void Update()
    {
        GetTouchInput();


        if (rightFingerId != -1)
        {      
            Debug.Log("Rotating");
            LookAround();
        }
    }

    void GetTouchInput()
    {
      
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            switch (t.phase)
            {
                case TouchPhase.Began:

                    if (t.position.x < halfScreenWidth && leftFingerId == -1)
                    {                    
                        leftFingerId = t.fingerId;                     
                    }
                    else if (t.position.x > halfScreenWidth && rightFingerId == -1)
                    {
                        
                        rightFingerId = t.fingerId;
                    }

                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:

                    if (t.fingerId == leftFingerId)
                    {
                       
                        leftFingerId = -1;
                        Debug.Log("Stopped tracking left finger");
                    }
                    else if (t.fingerId == rightFingerId)
                    {
                        
                        rightFingerId = -1;
                        Debug.Log("Stopped tracking right finger");
                    }

                    break;
                case TouchPhase.Moved:

                    
                    if (t.fingerId == rightFingerId)
                    {
                        lookInput = t.deltaPosition * cameraSensitivity * Time.deltaTime;
                    }

                    break;
                case TouchPhase.Stationary:
                    
                    if (t.fingerId == rightFingerId)
                    {
                        lookInput = Vector2.zero;
                    }
                    break;
            }
        }
    }

    void LookAround()
    {      
        cameraPitch = Mathf.Clamp(cameraPitch - lookInput.y, -90f, 60f);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
       
        transform.Rotate(transform.up, lookInput.x);
    }

}