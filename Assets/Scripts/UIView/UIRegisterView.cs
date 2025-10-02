using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRegisterView : UIBaseView
{
   private InputField inputFieldID;
   private InputField inputFieldName;
   private InputField inputFieldPassword;
   private InputField inputFieldConfirmPassword;
   private Button buttonRegister;
   private Button buttonLogin;

   protected override void OnFind()
   {
    base.OnFind();
    inputFieldID = transform.Find("inputAccount").GetComponent<InputField>();
   
    inputFieldName = transform.Find("inputName").GetComponent<InputField>();
    if (inputFieldName == null)
        {
            Debug.LogError("inputName GameObject not found!");
        }
        
   
   
   
   
    inputFieldPassword = transform.Find("inputPassword").GetComponent<InputField>();

    inputFieldConfirmPassword = transform.Find("inputConfirmPassword").GetComponent<InputField>();
   
    buttonRegister = transform.Find("btnRegister").GetComponent<Button>();
    buttonLogin = transform.Find("btnLogin").GetComponent<Button>();
    
   }
 protected override void OnOpen()
 {
    base.OnOpen();
    buttonRegister.onClick.RemoveAllListeners();
    buttonLogin.onClick.RemoveAllListeners();
    buttonRegister.onClick.AddListener(OnClickRegister);
    buttonLogin.onClick.AddListener(OnClickLogin);
 }
private void OnClickRegister()
{
    Debug.Log("button clicked");
    if(string.IsNullOrEmpty(inputFieldID.text)|| string.IsNullOrEmpty(inputFieldName.text)||string.IsNullOrEmpty(inputFieldPassword.text)|| string.IsNullOrEmpty(inputFieldConfirmPassword.text))
    {
       
       Debug.Log("Please fill in all the fields");
      UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter("Please fill in all the fields"));

return;
    }
 if(inputFieldPassword.text!=inputFieldConfirmPassword.text)
 {
            UIManager.Instance.OpenView<UITipsView>(
                "UITipsView",
                ViewLevel.Three,
                new Parameter(
                    "Password and confirmation password do not match",
                    () =>
                    {
                        UIManager.Instance.CloseView("UITipsView");
                    }
                )
            );
    return;
 }
AccountData  registerdata=new AccountData();
registerdata.SetID(int.Parse(inputFieldID.text));
registerdata.SetName(inputFieldName.text);
registerdata.SetPassword(inputFieldPassword.text);

MessageData messageData=new MessageData();
messageData.msg=LitJson.JsonMapper.ToJson(registerdata);
messageData.msgType=MessageType.Register;
GlobalManager.Instance.clientSocket.SendMessageToServer(messageData,(msgData)=>
{
    if(msgData.msgType==MessageType.Register)
    {
        Debug.Log("收到服务器回复注册消息");
        UIManager.Instance.OpenView<UITipsView>("UITipsView", ViewLevel.Three, new Parameter(msgData.msg));
        UIManager.Instance.CloseView("UIRegisterView");
        UIManager.Instance.OpenView<UILoginView>("UILoginView", ViewLevel.Two);
    }
});
}
private void OnClickLogin()
{
    UIManager.Instance.CloseView("UIRegisterView");
    UIManager.Instance.OpenView<UILoginView>("UILoginView", ViewLevel.Two);
}

}
