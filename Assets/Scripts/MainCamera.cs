using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    private Player player;
    public float mouseSensitivity = 2f;
    private Vector3 cameraOffset = new Vector3(0, 2.5f, -1f); // 摄像机高度（眼睛位置）
    private float pitch = 0f;

    void Start()
    {
        player=GameObject.FindAnyObjectByType<Player>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        FollowPlayer();
        HandleMouseLook();
    }

    void FollowPlayer()
    {
        if(player==null)
        {
            return;
        }
       Vector3 worldOffset = player.transform.TransformDirection(cameraOffset);
        transform.position = player.transform.position + worldOffset;
    }
    void HandleMouseLook()
    {
// 鼠标上下控制视角俯仰（上下转动）
        if (Input.GetMouseButton(1)) // 0 = 左键
        {
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -60f, 80f);

        transform.localEulerAngles = new Vector3(pitch, player.transform.eulerAngles.y, 0f);
        }
        else
        {
              // 如果不旋转，也保持摄像机朝向人物
            //transform.LookAt(player.transform.position + Vector3.up * 1.5f);
        }
        }
    }

