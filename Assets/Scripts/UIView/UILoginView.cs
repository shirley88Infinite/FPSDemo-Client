using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UILoginView : UIBaseView
{
   private InputField inputID;
   private InputField inputPassword;
   private Button buttonLogin;

   protected override void OnFind()
   {
    base.OnFind();
    inputID = transform.Find("inputAccount").GetComponent<InputField>();
    inputPassword = transform.Find("inputPassword").GetComponent<InputField>();
    buttonLogin = transform.Find("btnLogin").GetComponent<Button>();
    if(buttonLogin==null)
    {
      Debug.LogError("buttonLogin is null");
    }
   
    buttonLogin.onClick.AddListener(OnClickLogin);
   }
   
   private void OnClickLogin()
   {
    
    if(string.IsNullOrEmpty(inputID.text)||string.IsNullOrEmpty(inputPassword.text))
    {
      UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("Please fill in all the fields"));
      return;
    }
    else
    {
      //登录信息发送给服务器

      AccountData accountData = new AccountData();
      accountData.SetID(int.Parse(inputID.text));
      accountData.SetPassword(inputPassword.text);

      MessageData messageData=new MessageData();
      messageData.msg=LitJson.JsonMapper.ToJson(accountData);
      messageData.msgType=MessageType.Login;
      GlobalManager.Instance.clientSocket.SendMessageToServer(messageData,(msgData)=>
      {
       
        switch(msgData.msg)
        {
          case "1":
        //用户名不存在
            UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("Account does not exist", () => {
              UIManager.Instance.CloseView("UITipsView");
            }));  
            break;
          case "2":
          //密码错误
            UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("Wrong password", () => {
              UIManager.Instance.CloseView("UITipsView");
            }));
            break;

          case "3":
          //登陆成功
            UIManager.Instance.CloseView("UILoginView");
            UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("Login successful"));
            AsyncOperation async=SceneManager.LoadSceneAsync("Main");
            async.allowSceneActivation = false;
            Parameter parameter=new Parameter(async,SceneType.Main);
            UIManager.Instance.OpenView<UILoadingView>("UILoadingView",ViewLevel.Two,parameter);
            break;
          
        }
      });


    }
        
    
    }
  }
  

